/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Linq;
using System.Threading;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Kit.Utility;
using Polycode.NostalgicPlayer.Library.Containers;
using Polycode.NostalgicPlayer.Library.Sound.Equalizer;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;
using Polycode.NostalgicPlayer.Library.Sound.Timer.Events;
using Polycode.NostalgicPlayer.Library.Utility;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels.Mixers
{
	/// <summary>
	/// This mixer is used when player use mixed buffer mode
	/// </summary>
	internal class MixedBufferMixer : SoundBase, IMixer
	{
		private readonly IVisualizerFactory visualizerFactory;

		private IMixedBufferPlayer currentPlayer;

		private bool playing;

		private DownMixer downMixer;
		private Visualizer currentVisualizer;
		private EqualizerFilter equalizer;
		private double[] pendingEqualizerBands;		// Equalizer bands to be applied when equalizer is created
		private double pendingEqualizerPreAmp;		// Equalizer pre-amp to be applied when equalizer is created

		private readonly Lock mixerInfoLock = new Lock();
		private MixerInfo mixerInfo;				// The current mixer information

		private int mixerChannelCount;				// The number of channels to mix in
		private int outputChannelCount;				// The number of channels the output want

		private int[][] mixingBuffers;				// A buffer for each mixer channel to hold the mixed data
		private int bufferSizeInFrames;				// The maximum number of frames a buffer can be
		private int framesLeft;						// Number of frames left to call the player
		private int eventFramesLeft;				// Number of frames left to call the next event
		private int currentChannelOffset;			// Offset to channel buffer

		private int framesTakenSinceLastCall;		// Holds number of frames taken since the last call to Play(). Used by channel visualizers

		private int stereoSeparation;				// This is the stereo separation (0-128)

		private ExtraChannelMixer extraChannelMixer;

		private const int MasterVolume = 256;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public MixedBufferMixer(IVisualizerFactory visualizerFactory)
		{
			this.visualizerFactory = visualizerFactory;

			// Initialize member variables
			playing = false;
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
				currentPlayer = (IMixedBufferPlayer)playerConfiguration.LoaderInfo.WorkerAgent;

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

				// Allocate channel objects
				currentPlayer.VirtualChannels = CreateVirtualChannels(mixerChannelCount);

				// Initialize extra channels
				extraChannelMixer = new ExtraChannelMixer();
				extraChannelMixer.Initialize(playerConfiguration.MixerConfiguration.ExtraChannels, mixerChannelCount);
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
			extraChannelMixer?.Cleanup();
			extraChannelMixer = null;

			// Deallocate mixer
			downMixer = null;

			// Deallocate the visualizer
			currentVisualizer?.Cleanup();
			currentVisualizer = null;

			// Deallocate mixer buffer
			mixingBuffers = null;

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

			// Initialize ticks left to call the player
			framesLeft = 0;
			framesTakenSinceLastCall = 0;

			eventFramesLeft = 0;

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

			outputChannelCount = outputInformation.Channels;

			// Get the maximum number of frames the given destination
			// buffer from the output agent can be
			bufferSizeInFrames = outputInformation.BufferSizeInFrames;

			// Allocate mixer buffer. This buffer is used by the mixer
			// routines to store the mixed data
			mixingBuffers = CreateMixerBuffers();

			currentVisualizer.SetOutputFormat(outputInformation);

			// Save current equalizer bands and pre-amp before creating new equalizer
			double[] currentEqualizerBands = null;
			double currentPreAmpGain = 0.0;
			if (equalizer != null)
			{
				currentEqualizerBands = equalizer.GetGains();
				currentPreAmpGain = equalizer.GetPreAmpGain();
			}

			equalizer = new EqualizerFilter(outputInformation.Frequency, outputChannelCount);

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
				currentPlayer.SetOutputFormat((uint)outputInformation.Frequency, outputInformation.Channels);

				downMixer = new DownMixer(currentPlayer.SpeakerFlags, outputInformation.AvailableSpeakers, disableCenterSpeaker);
			}

			// Initialize extra channels
			extraChannelMixer.SetOutputFormat(outputInformation, mixerChannelCount);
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

			lock (currentPlayer)
			{
				currentPlayer.ChangeMixerConfiguration(mixerInfo);
			}
		}



		/********************************************************************/
		/// <summary>
		/// This is the main mixer method. It's the method that is called
		/// from the MixerStream to read the next bunch of data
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
			int extraFramesProcessed = extraChannelMixer.MixExtraChannels(currentMixerInfo, stereoSeparation, framesToProcess, downMixer);
			if (extraFramesProcessed > 0)
				extraChannelMixer.AddExtraChannelsIntoOutput(currentMixerInfo, outputBuffer, outputChannelCount, extraFramesProcessed, downMixer);

			// Calculate total frames really written
			int totalFrames = Math.Max(totalFramesProcessed, extraFramesProcessed);

			// Tell visual agents about the mixed data
			currentVisualizer.TellAgentsAboutMixedData(outputBuffer, Math.Max(totalFrames, framesToProcess), downMixer.GetVisualizersChannelMapping(currentMixerInfo), outputChannelCount);

			return totalFrames;
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Allocate the virtual channels
		/// </summary>
		/********************************************************************/
		private VirtualChannelInfo CreateVirtualChannels(int channelCount)
		{
			IMixedBufferChannel[] channels = new IMixedBufferChannel[channelCount];
			for (int i = 0; i < channelCount; i++)
				channels[i] = new MixedBufferChannel();

			return new VirtualChannelInfo(channels);
		}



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
				int todoInFrames = framesToProcess;
				while (todoInFrames > 0)
				{
					if (eventFramesLeft == 0)
					{
						DoTimedEvents();

						eventFramesLeft = GetWaitTimeUntilNextEvent();
					}

					if (framesLeft == 0)
					{
						// Call the player to play the next frame
						lock (currentPlayer)
						{
							currentPlayer.Play();

							// Get the visualizer channels
							ChannelChanged[] channelChanges = currentPlayer.SupportVisualChannels ? currentPlayer.VisualChannels : null;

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

							eventFramesLeft = GetWaitTimeUntilNextEvent();

							framesTakenSinceLastCall = 0;
							framesLeft = (int)currentPlayer.VirtualChannels.MixedBufferChannels[0].GetBufferLength();

							currentChannelOffset = 0;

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
					int leftInFrames = Math.Min(Math.Min(framesLeft, todoInFrames), eventFramesLeft);

					// Call visualizers
					currentVisualizer.TellAgentsAboutChannelChange(leftInFrames);

					// Prepare the mixing buffers
					ClearMixingBuffers(leftInFrames);

					// Copy player buffers
					uint bufLen = 0;
					PlayBufferFlag playFlag = PlayBufferFlag.None;

					for (int i = 0; i < mixerChannelCount; i++)
					{
						MixedBufferChannel channel = (MixedBufferChannel)currentPlayer.VirtualChannels.MixedBufferChannels[i];

						if (i == 0)
						{
							bufLen = channel.GetBufferLength();
							playFlag = channel.GetPlayBufferFlag();
						}
						else
						{
							if (channel.GetBufferLength() != bufLen)
								throw new InvalidOperationException($"All channels must use the same buffer length {bufLen}, but buffer {i} has set {channel.GetBufferLength()}");

							if (channel.GetPlayBufferFlag() != playFlag)
								throw new InvalidOperationException($"All channels must use the same play buffer flag {playFlag}, but buffer {i} has set {channel.GetPlayBufferFlag()}");
						}

						AddPlayerSamples(channel, currentChannelOffset, mixingBuffers[i], 0, leftInFrames);
					}

					// Add the effects and convert the mixed data into
					// the output buffer. This is done for each chunk
					// mixed, so e.g. the Amiga filter is applied with
					// the state the player had, when the chunk played
					ProcessMixedData(currentMixerInfo, outputBuffer.Slice(totalFrames * outputChannelCount, leftInFrames * outputChannelCount), leftInFrames);

					// Calculate new values for the counter variables
					framesTakenSinceLastCall += leftInFrames;
					framesLeft -= leftInFrames;
					eventFramesLeft -= leftInFrames;
					todoInFrames -= leftInFrames;
					totalFrames += leftInFrames;
					currentChannelOffset += leftInFrames;

					IncreaseCurrentTime(leftInFrames);
				}
			}

			return totalFrames;
		}



		/********************************************************************/
		/// <summary>
		/// Convert the output from the player to 32-bit samples
		/// </summary>
		/********************************************************************/
		private void AddPlayerSamples(MixedBufferChannel channel, int channelOffset, int[] mixingBuffer, int offsetInFrames, int todoInFrames)
		{
			int countInFrames = Math.Min(todoInFrames, (int)channel.GetBufferLength() - offsetInFrames);
			if (countInFrames > 0)
			{
				int vol = MasterVolume * 128;

				if (channel.GetPlayBufferFlag().HasFlag(PlayBufferFlag._16Bit))
				{
					// 16-bit
					Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(channel.GetBuffer(), channel.GetStartOffset());

					for (int i = 0; i < countInFrames; i++)
						mixingBuffer[offsetInFrames++] = (int)((((long)source[channelOffset + i] << 16) * vol) / 32768);
				}
				else
				{
					// 8-bit
					Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(channel.GetBuffer(), channel.GetStartOffset());

					for (int i = 0; i < countInFrames; i++)
						mixingBuffer[offsetInFrames++] = (int)((((long)source[channelOffset + i] << 32) * vol) / 32768);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will add the effects to the mixed data and convert it into the
		/// given output buffer
		/// </summary>
		/********************************************************************/
		private void ProcessMixedData(MixerInfo currentMixerInfo, Span<int> outputBuffer, int todoInFrames)
		{
			// Convert to output format
			downMixer.ConvertToOutputFormat(currentMixerInfo, mixingBuffers, outputBuffer, todoInFrames);

			// Add equalizer if enabled
			if (currentMixerInfo.EnableEqualizer)
				equalizer.Apply(outputBuffer, todoInFrames);
		}
		#endregion
	}
}
