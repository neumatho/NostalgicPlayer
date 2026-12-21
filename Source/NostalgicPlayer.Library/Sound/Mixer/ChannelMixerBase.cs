/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces;
using Polycode.NostalgicPlayer.Kit.Utility;
using Polycode.NostalgicPlayer.Library.Containers;
using Polycode.NostalgicPlayer.Library.Sound.Equalizer;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;
using Polycode.NostalgicPlayer.Library.Sound.Timer.Events;
using Polycode.NostalgicPlayer.Library.Utility;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer
{
	/// <summary>
	/// This is the base class used by all mixer types that need to mix
	/// a number of channels to the output format
	/// </summary>
	internal abstract class ChannelMixerBase : SoundBase, IMixer
	{
		private readonly IVisualizerFactory visualizerFactory;

		private IModulePlayerAgent currentPlayer;

		private bool playing;

		private DownMixer downMixer;
		private Visualizer currentVisualizer;
		private AmigaFilter amigaFilter;
		private EqualizerFilter equalizer;
		private double[] pendingEqualizerBands;		// Equalizer bands to be applied when equalizer is created
		private double pendingEqualizerPreAmp;		// Equalizer pre-amp to be applied when equalizer is created

		private readonly Lock mixerInfoLock = new Lock();
		private MixerInfo mixerInfo;				// The current mixer information

		private int mixerFrequency;					// The mixer frequency

		private int virtualChannelCount;			// The number of channels the module use
		private int mixerChannelCount;				// The number of channels to mix in
		private int outputChannelCount;				// The number of channels the output want

		private int[][] mixingBuffers;				// A buffer for each mixer channel to hold the mixed data
		private int bufferSizeInFrames;				// The maximum number of frames a buffer can be
		private int framesLeft;						// Number of frames left to call the player

		private int framesTakenSinceLastCall;		// Holds number of frames taken since the last call to Play(). Used by channel visualizers

		private Dictionary<int, int[][]> groupBuffers;
		private int[][][] mixerBufferMap;			// Maps each virtual channel to mixer buffers

		private int stereoSeparation;				// This is the stereo separation (0-128)

		private MixerChannelInfo[] mixerChannelInfo;

		protected const int FracBits = 11;
		private const int FracMask = ((1 << FracBits) - 1);

		private const int ClickShift = 6;
		private const int ClickBuffer = 1 << ClickShift;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		protected ChannelMixerBase(IVisualizerFactory visualizerFactory)
		{
			this.visualizerFactory = visualizerFactory;

			// Initialize member variables
			playing = false;

			// Initialize mixer variables
			mixerChannelInfo = null;
			stereoSeparation = 128;
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the mixing routines
		/// </summary>
		/********************************************************************/
		public override bool Initialize(PlayerConfiguration playerConfiguration, out string errorMessage)
		{
			bool retVal = true;

			try
			{
				if (!base.Initialize(playerConfiguration, out errorMessage))
					return false;

				// Clear the playing flag
				playing = false;

				// Get the player instance
				currentPlayer = (IModulePlayerAgent)playerConfiguration.LoaderInfo.WorkerAgent;

				// Allocate and initialize he visual component
				currentVisualizer = visualizerFactory.GetVisualizer();
				currentVisualizer.Initialize();

				// Initialize the mixers
				lock (mixerInfoLock)
				{
					mixerInfo = new MixerInfo
					{
						SurroundMode = playerConfiguration.SurroundMode,
						DisableCenterSpeaker = playerConfiguration.DisableCenterSpeaker
					};

					ChangeConfiguration(playerConfiguration.MixerConfiguration);
				}

				// Get player information
				SpeakerFlag speakerFlags = currentPlayer.SpeakerFlags;
				mixerChannelCount = Enum.GetValues<SpeakerFlag>().Count(flag => (speakerFlags & flag) != 0);	// Count number of bits set
				virtualChannelCount = currentPlayer.VirtualChannelCount;

				// Allocate and initialize the channel structures
				mixerChannelInfo = new MixerChannelInfo[virtualChannelCount];

				// Clear the channels
				ClearChannels();

				// Allocate channel objects
				currentPlayer.VirtualChannels = CreateVirtualChannels(virtualChannelCount);

				// Initialize extra channels
//XX				InitializeExtraChannels(playerConfiguration.MixerConfiguration.ExtraChannels);
			}
			catch (Exception ex)
			{
				Cleanup();

				errorMessage = string.Format(Resources.IDS_ERR_MIXER_INIT, ex.HResult.ToString("X8"), ex.Message);
				retVal = false;
			}

			return retVal;
		}



		/********************************************************************/
		/// <summary>
		/// Cleanup mixer
		/// </summary>
		/********************************************************************/
		public override void Cleanup()
		{
			// Cleanup extra channels
//XX			CleanupExtraChannels();

			// Deallocate mixer
			mixerChannelInfo = null;
			downMixer = null;

			// Deallocate the visualizer
			currentVisualizer?.Cleanup();
			currentVisualizer = null;

			// Deallocate mixer buffer
			mixingBuffers = null;
			groupBuffers = null;
			mixerBufferMap = null;

			// Deallocate Amiga filter
			amigaFilter = null;

			// Deallocate equalizer
			equalizer = null;

			// Deallocate channel objects
			if (currentPlayer != null)
			{
				currentPlayer.VirtualChannels = null;
				currentPlayer = null;
			}

			lock (mixerInfoLock)
			{
				mixerInfo = null;
			}

			base.Cleanup();
		}



		/********************************************************************/
		/// <summary>
		/// Starts the mixing routines
		/// </summary>
		/********************************************************************/
		public override void Start()
		{
			base.Start();

			// Clear all the channels
			ClearChannels();

			// Initialize ticks left to call the player
			framesLeft = 0;
			framesTakenSinceLastCall = 0;

			// Ok to play
			playing = true;
		}



		/********************************************************************/
		/// <summary>
		/// Stops the mixing routines
		/// </summary>
		/********************************************************************/
		public override void Stop()
		{
			base.Stop();

			playing = false;
		}



		/********************************************************************/
		/// <summary>
		/// Pause the mixing routines
		/// </summary>
		/********************************************************************/
		public override void Pause()
		{
			base.Pause();

			playing = false;
			currentVisualizer.TellAgentsAboutPauseState(true);
		}



		/********************************************************************/
		/// <summary>
		/// Resume the mixing routines
		/// </summary>
		/********************************************************************/
		public override void Resume()
		{
			base.Resume();

			currentVisualizer.TellAgentsAboutPauseState(false);
			playing = true;
		}



		/********************************************************************/
		/// <summary>
		/// Set the output format
		/// </summary>
		/********************************************************************/
		public override void SetOutputFormat(OutputInfo outputInformation)
		{
			base.SetOutputFormat(outputInformation);

			mixerFrequency = outputInformation.Frequency;
			outputChannelCount = outputInformation.Channels;

			// Get the maximum number of frames the given destination
			// buffer from the output agent can be
			bufferSizeInFrames = outputInformation.BufferSizeInFrames;

			// Allocate mixer buffer. This buffer is used by the mixer
			// routines to store the mixed data
			mixingBuffers = CreateMixerBuffers();

			currentVisualizer.SetOutputFormat(outputInformation);
			amigaFilter = new AmigaFilter(mixerFrequency, outputChannelCount);

			// Save current equalizer bands and pre-amp before creating new equalizer
			double[] currentEqualizerBands = null;
			double currentPreAmpGain = 0.0;
			if (equalizer != null)
			{
				currentEqualizerBands = equalizer.GetGains();
				currentPreAmpGain = equalizer.GetPreAmpGain();
			}

			equalizer = new EqualizerFilter(mixerFrequency, outputChannelCount);

			bool disableCenterSpeaker;

			lock (mixerInfoLock)
			{
				disableCenterSpeaker = mixerInfo.DisableCenterSpeaker;
			}

			// Apply equalizer settings after creation
			if (pendingEqualizerBands != null)
			{
				equalizer.SetAllGains(pendingEqualizerBands);
				pendingEqualizerBands = null;

				// Apply pending pre-amp as well
				equalizer.SetPreAmpGain(pendingEqualizerPreAmp);
				pendingEqualizerPreAmp = 0.0;
			}
			else if (currentEqualizerBands != null)
			{
				// Re-apply current equalizer settings after output format change
				equalizer.SetAllGains(currentEqualizerBands);

				// Re-apply pre-amp gain
				if (Math.Abs(currentPreAmpGain) > 0.01)
					equalizer.SetPreAmpGain(currentPreAmpGain);
			}

			lock (currentPlayer)
			{
				downMixer = new DownMixer(currentPlayer.SpeakerFlags, outputInformation.AvailableSpeakers, disableCenterSpeaker);
			}

			// Create pool of buffers needed for extra effects
			groupBuffers = new Dictionary<int, int[][]>();
			mixerBufferMap = new int[virtualChannelCount][][];

			// As default, map all channels to use the same output buffer
			for (int i = 0; i < virtualChannelCount; i++)
			{
				mixerBufferMap[i] = new int[mixerChannelCount][];

				for (int j = 0; j < mixerChannelCount; j++)
					mixerBufferMap[i][j] = mixingBuffers[j];
			}

			// Initialize extra channels
/*			if (extraChannelsMixer != null)
			{
				extraChannelsMixingBuffer = CreateMixerBuffers();
				extraChannelsMixer.SetOutputFormat(outputInformation);

				extraChannelsMixerBufferMap = new int[extraChannelsNumber][][];

				for (int i = 0; i < extraChannelsNumber; i++)
				{
					extraChannelsMixerBufferMap[i] = new int[mixerChannelCount][];

					for (int j = 0; j < mixerChannelCount; j++)
						extraChannelsMixerBufferMap[i][j] = extraChannelsMixingBuffer[j];
				}
			}*///XX
		}



		/********************************************************************/
		/// <summary>
		/// Return which speakers that are used to play the sound
		/// </summary>
		/********************************************************************/
		public SpeakerFlag VisualizerSpeakers => downMixer?.VisualizerSpeakers ?? 0;



		/********************************************************************/
		/// <summary>
		/// Will change the configuration
		/// </summary>
		/********************************************************************/
		public override void ChangeConfiguration(MixerConfiguration mixerConfiguration)
		{
			base.ChangeConfiguration(mixerConfiguration);

			SetStereoSeparation(mixerConfiguration.StereoSeparator);
			currentVisualizer?.SetVisualsLatency(mixerConfiguration.VisualsLatency);

			lock (mixerInfoLock)
			{
				mixerInfo.StereoSeparator = mixerConfiguration.StereoSeparator;
				mixerInfo.InterpolationMode = mixerConfiguration.InterpolationMode;
				mixerInfo.SwapSpeakers = mixerConfiguration.SwapSpeakers;
				mixerInfo.EmulateFilter = mixerConfiguration.EnableAmigaFilter;
				mixerInfo.EnableEqualizer = mixerConfiguration.EnableEqualizer;

				Array.Copy(mixerConfiguration.ChannelsEnabled, mixerInfo.ChannelsEnabled, mixerConfiguration.ChannelsEnabled.Length);

				// Update equalizer settings
				if (equalizer != null && mixerConfiguration.EqualizerBands != null)
				{
					equalizer.SetAllGains(mixerConfiguration.EqualizerBands);
					equalizer.SetPreAmpGain(mixerConfiguration.EqualizerPreAmp);
				}
				else if (mixerConfiguration.EqualizerBands != null)
				{
					pendingEqualizerBands = mixerConfiguration.EqualizerBands;
					pendingEqualizerPreAmp = mixerConfiguration.EqualizerPreAmp;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// This is the main mixer method. It's the method that is called
		/// from the MixerStream to read the next bunch of data.
		///
		/// The mixer can take any number of mixing channels and mix them to
		/// any number of output channels. This is done to support more
		/// channels than stereo.
		///
		/// A mixing channel indicates a virtual speaker channel that a
		/// player will use. Most module players will use 2 channels for
		/// stereo, but sample players can e.g. return 5 channels (2 front,
		/// 2 back and subwoofer).
		///
		/// The mixer will then mix these channels to the number of output
		/// channels you have setup in Windows. That way you can play a 5.1
		/// sample on a stereo setup (and hear all channels) or in a real
		/// surround setup.
		///
		/// Here is a diagram showing how it works. Everything from the
		/// player call and down is repeated for each chunk of frames
		/// mixed, so e.g. the Amiga filter is applied with the state
		/// the player had, while that chunk was played:
		///
		/// Player is called which uses the virtual module channels
		///                         |
		/// Mix those channels into number of player channels
		///                         |
		/// Add DSP effects, such as echo
		///                         |
		/// Downmix/upmix to the number of output channels including swapping
		/// left and right channel if configured
		///                         |
		/// Add Amiga filter if enabled
		///                         |
		/// Equalizer is applied if enabled
		///                         |
		/// Return mixed data to output agent
		/// </summary>
		/********************************************************************/
		public int Mixing(Span<int> outputBuffer, int frameCount, out bool hasEndReached)
		{
			MixerInfo currentMixerInfo;

			lock (mixerInfoLock)
			{
				if (mixerInfo == null)
				{
					hasEndReached = true;
					return 0;
				}

				// Remember the mixer information in a local variable.
				// The reason to hold this in another variable, it when the
				// user change the mixing mode, it won't be changed in the
				// middle of a mixing, but used the next time this method is called
				currentMixerInfo = new MixerInfo(mixerInfo);
			}

			// Find out how many frames to process
			int framesToProcess = Math.Min(frameCount, bufferSizeInFrames);

			int totalFramesProcessed = DoMixing(currentMixerInfo, outputBuffer, framesToProcess, out hasEndReached);
			if (totalFramesProcessed == 0)
				outputBuffer.Slice(0, frameCount * outputChannelCount).Clear();

			// Mix extra channels into the output buffer
/*			int extraFramesProcessed = MixExtraChannels(currentMixerInfo, framesToProcess);
			if (extraFramesProcessed > 0)
				AddExtraChannelsIntoOutput(currentMixerInfo, outputBuffer, extraFramesProcessed);
*///XX
			// Calculate total frames really written
			int totalFrames = totalFramesProcessed;//XXMath.Max(totalFramesProcessed, extraFramesProcessed);

			// Tell visual agents about the mixed data
			currentVisualizer.TellAgentsAboutMixedData(outputBuffer, Math.Max(totalFrames, framesToProcess), downMixer.GetVisualizersChannelMapping(currentMixerInfo), outputChannelCount);

			return totalFrames;
		}

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Allocate the virtual channels
		/// </summary>
		/********************************************************************/
		protected abstract VirtualChannelInfo CreateVirtualChannels(int channelCount);



		/********************************************************************/
		/// <summary>
		/// Calculate the number of frames to mix before the player need to
		/// be called again
		/// </summary>
		/********************************************************************/
		protected virtual int CalculateFramesUntilNextPlayCall(int mixerFrequency)
		{
			return (int)(mixerFrequency / currentPlayer.PlayingFrequency);
		}



		/********************************************************************/
		/// <summary>
		/// Will parse the channel information and fill in the given mixer
		/// channels. Will then return visualizer changed information
		/// </summary>
		/********************************************************************/
		protected abstract ChannelChanged[] ParseChannel(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels);



		/********************************************************************/
		/// <summary>
		/// Set channels as active/non-active
		/// </summary>
		/********************************************************************/
		protected abstract void SetChannelAsActive(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels);



		/********************************************************************/
		/// <summary>
		/// Mix all the channels together
		/// </summary>
		/********************************************************************/
		protected abstract void ChannelMixing(MixerInfo currentMixerInfo, int mixerFrequency, int stereoSeparation, int[][][] channelMap, MixerChannelInfo[] mixerChannels, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap);
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Initialize mixer buffer info array
		/// </summary>
		/********************************************************************/
		private int[][] CreateMixerBuffers()
		{
			return ArrayHelper.Initialize2Arrays<int>(mixerChannelCount, bufferSizeInFrames);
		}



		/********************************************************************/
		/// <summary>
		/// Clear the part of the mixing buffers that are going to be used
		/// </summary>
		/********************************************************************/
		private void ClearMixingBuffers(int todoInFrames)
		{
			foreach (int[] buffer in mixingBuffers)
				Array.Clear(buffer, 0, todoInFrames);

			foreach (int[][] buffers in groupBuffers.Values)
			{
				foreach (int[] buffer in buffers)
					Array.Clear(buffer, 0, todoInFrames);
			}
		}



		/********************************************************************/
		/// <summary>
		/// This is the main mixer method. It will call the right mixer and
		/// mix the main module samples. Each chunk of frames mixed is
		/// converted and stored in the output buffer right away, so any
		/// filter changes made by the player, are applied to the exact
		/// part of the sound they belong to
		/// </summary>
		/********************************************************************/
		private int DoMixing(MixerInfo currentMixerInfo, Span<int> outputBuffer, int framesToProcess, out bool hasEndReached)
		{
			hasEndReached = false;

			int totalFrames = 0;

			if (playing)
			{
				// This method is called right after the previous buffer has been played,
				// so at this point, add the number of samples played since last call
				DoTimedEvents();
				IncreaseCurrentTime(framesToProcess);

				// Set all the mixer channels to enabled/disabled depending on the user state
				for (int i = 0; i < virtualChannelCount; i++)
				{
					// virtualChannelNumber can be higher than ChannelsEnabled.Length for e.g. Impulse Tracker modules
					bool channelEnabled = i >= currentMixerInfo.ChannelsEnabled.Length || currentMixerInfo.ChannelsEnabled[i];
					mixerChannelInfo[i].Enabled = channelEnabled;
				}

				int todoInFrames = framesToProcess;
				while (todoInFrames > 0)
				{
					if (framesLeft == 0)
					{
						// Call the player to play the next frame
						lock (currentPlayer)
						{
							currentPlayer.Play();

							// Parse the channels and initialize mixer and visualizer channels
							ChannelChanged[] channelChanges = ParseChannel(currentPlayer.VirtualChannels, mixerChannelInfo);

							// Set the enable/disable flag in the visualizer channels
							if (channelChanges != null)
							{
								for (int i = 0; i < virtualChannelCount; i++)
									channelChanges[i].Enabled = mixerChannelInfo[i].Enabled;
							}

							// If at least one channel has changed its information,
							// tell visual agents about it
							if ((channelChanges != null) && channelChanges.Any(x => x != null))
								currentVisualizer.QueueChannelChange(channelChanges, framesTakenSinceLastCall);

							// If any module information has been updated, queue those
							ModuleInfoChanged[] moduleInfoChanges = currentPlayer.GetChangedInformation();
							if (moduleInfoChanges != null)
							{
								foreach (ModuleInfoChanged moduleInfoChanged in moduleInfoChanges)
									timedEventHandler.AddEvent(new ModuleInfoChangedEvent(this, moduleInfoChanged), framesTakenSinceLastCall);
							}

							// Check for other player events
							foreach (EventArgs e in currentPlayer.GetTriggeredEvents())
								timedEventHandler.AddEvent(new PlayerEvent(this, e), framesTakenSinceLastCall);

							framesTakenSinceLastCall = 0;
							framesLeft = CalculateFramesUntilNextPlayCall(mixerFrequency);

							BuildChannelMap();

							if (currentPlayer.HasEndReached)
							{
								currentPlayer.HasEndReached = false;
								hasEndReached = true;

								if (currentPlayer is IDuration durationPlayer)
								{
									double restartTime = durationPlayer.GetRestartTime().TotalMilliseconds;
									RestartPosition(restartTime);
								}
								else
									RestartPosition(0);

								// Break out of the loop
								break;
							}
						}

						// If framesLeft is still 0, the player doesn't play
						// anything at all, so jump out of the loop
						if (framesLeft == 0)
							break;
					}

					// Find the number of frames to mix
					int leftInFrames = Math.Min(framesLeft, todoInFrames);

					// Call visualizers
					currentVisualizer.TellAgentsAboutChannelChange(leftInFrames);

					// Prepare the mixing buffers
					ClearMixingBuffers(leftInFrames);

					// And mix it
					ChannelMixing(currentMixerInfo, mixerFrequency, stereoSeparation, mixerBufferMap, mixerChannelInfo, 0, leftInFrames, downMixer.PlayerSpeakerToChannelMap);

					// Add the effects and convert the mixed data into
					// the output buffer. This is done for each chunk
					// mixed, so e.g. the Amiga filter is applied with
					// the state the player had, when the chunk played
					ProcessMixedData(currentMixerInfo, outputBuffer.Slice(totalFrames * outputChannelCount, leftInFrames * outputChannelCount), leftInFrames);

					// Calculate new values for the counter variables
					framesTakenSinceLastCall += leftInFrames;
					framesLeft -= leftInFrames;
					todoInFrames -= leftInFrames;
					totalFrames += leftInFrames;

					// Check all the channels to see if they are still active
					SetChannelAsActive(currentPlayer.VirtualChannels, mixerChannelInfo);
				}
			}

			return totalFrames;
		}



		/********************************************************************/
		/// <summary>
		/// Will stop any playing samples in the channels
		/// </summary>
		/********************************************************************/
		private void ClearChannels()
		{
			for (int i = 0; i < virtualChannelCount; i++)
			{
				mixerChannelInfo[i] = new MixerChannelInfo
				{
					Enabled = true,
					Kick = false,
					Active = false,
					Flags = MixerChannelFlag.None,
					SampleInfo = new MixerChannelSampleInfo(),
					Frequency = 10000,
					Volume = 0,
					Panning = (int)((((i & 3) == 0) || ((i & 3) == 3)) ? ChannelPanningType.Left : ChannelPanningType.Right),
					RampVolume = 0,
					PanningVolume = new int[mixerChannelCount],
					OldPanningVolume = new int[mixerChannelCount],
					Current = 0,
					Increment = 0
				};
			}
		}



		/********************************************************************/
		/// <summary>
		/// Sets a new stereo separation value in percent
		/// </summary>
		/********************************************************************/
		private void SetStereoSeparation(int separation)
		{
			if (separation > 100)
				separation = 100;

			stereoSeparation = (separation * 128) / 100;
		}



		/********************************************************************/
		/// <summary>
		/// Will add the effects to the mixed data and convert it into the
		/// given output buffer
		/// </summary>
		/********************************************************************/
		private void ProcessMixedData(MixerInfo currentMixerInfo, Span<int> outputBuffer, int todoInFrames)
		{
			// Now convert the mixed data to real 32 bit samples
			foreach (int[] buffer in mixingBuffers)
				ConvertMixedData(buffer, todoInFrames);

			foreach (int[][] buffers in groupBuffers.Values)
			{
				foreach (int[] buffer in buffers)
					ConvertMixedData(buffer, todoInFrames);
			}

			// Add extra effects if enabled and mix all buffers into mixingBuffers
			AddEffects(todoInFrames);

			// Convert to output format
			downMixer.ConvertToOutputFormat(currentMixerInfo, mixingBuffers, outputBuffer, todoInFrames);

			lock (currentPlayer)
			{
				// Add Amiga low-pass filter if enabled
				if (currentMixerInfo.EmulateFilter && currentPlayer.AmigaFilter)
					amigaFilter.Apply(outputBuffer, todoInFrames);
			}

			// Add equalizer if enabled
			if (currentMixerInfo.EnableEqualizer)
				equalizer.Apply(outputBuffer, todoInFrames);
		}



		/********************************************************************/
		/// <summary>
		/// Build a map of output buffers for each channel
		/// </summary>
		/********************************************************************/
		private void BuildChannelMap()
		{
			IEffectMaster effectMaster = currentPlayer.EffectMaster;
			if (effectMaster != null)
			{
				IReadOnlyDictionary<int, int> groupMap = effectMaster.GetChannelGroups();

				for (int i = 0; i < virtualChannelCount; i++)
				{
					if ((groupMap != null) && groupMap.TryGetValue(i, out int group))
					{
						if (!groupBuffers.TryGetValue(group, out int[][] buffer))
						{
							// No buffer found, allocate a new one
							buffer = CreateMixerBuffers();
							groupBuffers[group] = buffer;
						}

						for (int j = 0; j < mixerChannelCount; j++)
							mixerBufferMap[i][j] = buffer[j];
					}
					else
					{
						// If channel is not mapped, use global buffer
						for (int j = 0; j < mixerChannelCount; j++)
							mixerBufferMap[i][j] = mixingBuffers[j];
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Adds extra DSP effects from e.g. the current player
		/// </summary>
		/********************************************************************/
		private void AddEffects(int todoInFrames)
		{
			// Add effect on each group and mix them together
			lock (currentPlayer)
			{
				IEffectMaster effectMaster = currentPlayer.EffectMaster;
				if (effectMaster != null)
				{
					foreach (KeyValuePair<int, int[][]> pair in groupBuffers)
					{
						effectMaster.AddChannelGroupEffects(pair.Key, pair.Value, todoInFrames, (uint)mixerFrequency);

						for (int i = 0; i < mixerChannelCount; i++)
						{
							int[] effectBuffer = pair.Value[i];
							int[] destBuffer = mixingBuffers[i];

							for (int j = 0; j < todoInFrames; j++)
							{
								long val = (long)destBuffer[j] + effectBuffer[j];
								val = (val >= int.MaxValue) ? int.MaxValue - 1 : (val < int.MinValue) ? int.MinValue : val;
								destBuffer[j] = (int)val;
							}
						}
					}

					effectMaster.AddGlobalEffects(mixingBuffers, todoInFrames, (uint)mixerFrequency);
				}
			}
		}
		#endregion

		#region Real mixing methods
		/********************************************************************/
		/// <summary>
		/// Mix the given sample into the output buffers
		/// </summary>
		/********************************************************************/
		protected long MixSample(MixerInfo currentMixerInfo, MixerChannelInfo channelInfo, Array sampleData, uint sampleStartOffset, int sampleStep, int volume, int oldVolume, ref int rampVolume, int[] mixingBuffer, int offsetInFrames, int todoInFrames, out long levelSum)
		{
			channelInfo.LevelFrames += todoInFrames;

			// Check to see if we need to make interpolation on the mixing
			if (currentMixerInfo.InterpolationMode == InterpolationMode.Always)
			{
				if ((channelInfo.SampleInfo.Flags & SampleFlag._16Bits) != 0)
				{
					Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(sampleData, sampleStartOffset);

					return Mix16Interpolation(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, oldVolume, ref rampVolume, out levelSum);
				}
				else
				{
					// 8 bit input sample to be mixed
					Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(sampleData, sampleStartOffset);

					return Mix8Interpolation(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, oldVolume, ref rampVolume, out levelSum);
				}
			}

			// No interpolation
			if ((channelInfo.SampleInfo.Flags & SampleFlag._16Bits) != 0)
			{
				// 16 bit input sample to be mixed
				Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(sampleData, sampleStartOffset);

				return Mix16Normal(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, out levelSum);
			}
			else
			{
				// 8 bit input sample to be mixed
				Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(sampleData, sampleStartOffset);

				return Mix8Normal(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, out levelSum);
			}
		}

		#region 8 bit sample
		/********************************************************************/
		/// <summary>
		/// Mixes an 8 bit sample into the output buffer
		/// </summary>
		/********************************************************************/
		private long Mix8Normal(Span<sbyte> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume, out long levelSum)
		{
			levelSum = 0;

			int len = source.Length;

			while (todoInFrames-- != 0)
			{
				long idx = (index >> FracBits) * sampleStep;
				if (idx >= len)
					break;

				int sample = source[(int)idx] << 8;
				index += increment;

				dest[offsetInFrames++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}



		/********************************************************************/
		/// <summary>
		/// Mixes an 8 bit sample into the output buffer with interpolation
		/// </summary>
		/********************************************************************/
		private long Mix8Interpolation(Span<sbyte> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume, int oldVolume, ref int rampVolume, out long levelSum)
		{
			levelSum = 0;

			int len = source.Length;

			if (rampVolume != 0)
			{
				oldVolume -= volume;

				while (todoInFrames-- != 0)
				{
					int idx = (int)((index >> FracBits) * sampleStep);
					if (idx >= len)
						break;

					long a = (long)source[idx] << 8;
					long b = idx + sampleStep >= source.Length ? a : (long)source[idx + sampleStep] << 8;

					int sample = (int)(a + (((b - a) * (index & FracMask)) >> FracBits));
					index += increment;

					dest[offsetInFrames++] += (((volume << ClickShift) + (oldVolume * rampVolume)) * sample) >> ClickShift;
					levelSum += sample * sample;

					if (--rampVolume == 0)
						break;
				}

				if (todoInFrames < 0)
					return index;
			}

			while (todoInFrames-- != 0)
			{
				int idx = (int)((index >> FracBits) * sampleStep);
				if (idx >= len)
					break;

				long a = (long)source[idx] << 8;
				long b = idx + sampleStep >= source.Length ? a : (long)source[idx + sampleStep] << 8;

				int sample = (int)(a + (((b - a) * (index & FracMask)) >> FracBits));
				index += increment;

				dest[offsetInFrames++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}
		#endregion

		#region 16 bit sample
		/********************************************************************/
		/// <summary>
		/// Mixes a 16 bit sample into the output buffer
		/// </summary>
		/********************************************************************/
		private long Mix16Normal(Span<short> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume, out long levelSum)
		{
			levelSum = 0;

			int len = source.Length;

			while (todoInFrames-- != 0)
			{
				long idx = (index >> FracBits) * sampleStep;
				if (idx >= len)
					break;

				int sample = source[(int)idx];
				index += increment;

				dest[offsetInFrames++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}



		/********************************************************************/
		/// <summary>
		/// Mixes a 16 bit sample into the output buffer with interpolation
		/// </summary>
		/********************************************************************/
		private long Mix16Interpolation(Span<short> source, int sampleStep, int[] dest, int offsetInSamples, long index, long increment, int todoInFrames, int volume, int oldVolume, ref int rampVolume, out long levelSum)
		{
			levelSum = 0;

			int len = source.Length;

			if (rampVolume != 0)
			{
				oldVolume -= volume;

				while (todoInFrames-- != 0)
				{
					int idx = (int)((index >> FracBits) * sampleStep);
					if (idx >= len)
						break;

					long a = source[idx];
					long b = idx + sampleStep >= len ? a : source[idx + sampleStep];

					int sample = (int)(a + (((b - a) * (index & FracMask)) >> FracBits));
					index += increment;

					dest[offsetInSamples++] += (((volume << ClickShift) + (oldVolume * rampVolume)) * sample) >> ClickShift;
					levelSum += sample * sample;

					if (--rampVolume == 0)
						break;
				}

				if (todoInFrames < 0)
					return index;
			}

			while (todoInFrames-- != 0)
			{
				int idx = (int)((index >> FracBits) * sampleStep);
				if (idx >= len)
					break;

				long a = source[idx];
				long b = idx + sampleStep >= len ? a : source[idx + sampleStep];

				int sample = (int)(a + (((b - a) * (index & FracMask)) >> FracBits));
				index += increment;

				dest[offsetInSamples++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}
		#endregion

		#endregion

		#region Conversion methods
		private const int MixBitShift = 7;

		/********************************************************************/
		/// <summary>
		/// Converts the mixed data to 32 bit in same buffer
		/// </summary>
		/********************************************************************/
		private void ConvertMixedData(int[] buffer, int todoInFrames)
		{
			long x1, x2, x3, x4;

			int offset = 0;
			int remain = todoInFrames & 3;

			for (todoInFrames >>= 2; todoInFrames != 0; todoInFrames--)
			{
				x1 = (long)buffer[offset] << MixBitShift;
				x2 = (long)buffer[offset + 1] << MixBitShift;
				x3 = (long)buffer[offset + 2] << MixBitShift;
				x4 = (long)buffer[offset + 3] << MixBitShift;

				x1 = (x1 >= 2147483647) ? 2147483647 - 1 : (x1 < -2147483647) ? -2147483647 : x1;
				x2 = (x2 >= 2147483647) ? 2147483647 - 1 : (x2 < -2147483647) ? -2147483647 : x2;
				x3 = (x3 >= 2147483647) ? 2147483647 - 1 : (x3 < -2147483647) ? -2147483647 : x3;
				x4 = (x4 >= 2147483647) ? 2147483647 - 1 : (x4 < -2147483647) ? -2147483647 : x4;

				buffer[offset] = (int)x1;
				buffer[offset + 1] = (int)x2;
				buffer[offset + 2] = (int)x3;
				buffer[offset + 3] = (int)x4;

				offset += 4;
			}

			while (remain-- != 0)
			{
				x1 = (long)buffer[offset] << MixBitShift;
				x1 = (x1 >= 2147483647) ? 2147483647 - 1 : (x1 < -2147483647) ? -2147483647 : x1;
				buffer[offset++] = (int)x1;
			}
		}
		#endregion
	}
}
