/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.ObjectModel;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Library.Containers;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels.Mixers
{
	/// <summary>
	/// This mixer is used when player use buffer mode
	/// </summary>
	internal class BufferMixer : ChannelMixerBase
	{
		private IBufferPlayer currentPlayer;

		private uint bufferLength;
		private uint playingFrequency;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public BufferMixer(IVisualizerFactory visualizerFactory) : base(visualizerFactory)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the mixing routines
		/// </summary>
		/********************************************************************/
		public override bool Initialize(PlayerConfiguration playerConfiguration, out string errorMessage)
		{
			// Get the player instance
			currentPlayer = (IBufferPlayer)playerConfiguration.LoaderInfo.WorkerAgent;

			return base.Initialize(playerConfiguration, out errorMessage);
		}

		#region ChannelMixerBase implementation
		/********************************************************************/
		/// <summary>
		/// Allocate the virtual channels
		/// </summary>
		/********************************************************************/
		protected override VirtualChannelInfo CreateVirtualChannels(int channelCount)
		{
			IBufferChannel[] channels = new IBufferChannel[channelCount];
			for (int i = 0; i < channelCount; i++)
				channels[i] = new BufferChannel();

			return new VirtualChannelInfo(channels);
		}



		/********************************************************************/
		/// <summary>
		/// Calculate the number of frames to mix before the player need to
		/// be called again
		/// </summary>
		/********************************************************************/
		protected override int CalculateFramesUntilNextPlayCall(int mixerFreq)
		{
			return (int)(mixerFreq * bufferLength / playingFrequency);
		}



		/********************************************************************/
		/// <summary>
		/// Will parse the channel information and fill in the given mixer
		/// channels. Will then return visualizer changed information
		/// </summary>
		/********************************************************************/
		protected override ChannelChanged[] ParseChannel(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels)
		{
			for (int i = 0; i < mixerChannels.Length; i++)
			{
				BufferChannel channel = (BufferChannel)virtualChannelInfo.BufferChannels[i];
				MixerChannelInfo mixerChannel = mixerChannels[i];

				channel.SetMixerChannel(mixerChannel);

				if (i == 0)
				{
					bufferLength = mixerChannel.SampleInfo.Sample.Length;
					playingFrequency = mixerChannel.Frequency;
				}
				else
				{
					if (mixerChannel.SampleInfo.Sample.Length != bufferLength)
						throw new InvalidOperationException($"All channels must use the same buffer length {bufferLength}, but buffer {i} has set {mixerChannel.SampleInfo.Sample.Length}");

					if (mixerChannel.Frequency != playingFrequency)
						throw new InvalidOperationException($"All channels must use the same frequency {playingFrequency}, but buffer {i} has set {mixerChannel.Frequency}");
				}
			}

			return currentPlayer.SupportVisualChannels ? currentPlayer.VisualChannels : null;
		}



		/********************************************************************/
		/// <summary>
		/// Set channels as active/non-active
		/// </summary>
		/********************************************************************/
		protected override void SetChannelAsActive(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Mix all the channels together
		/// </summary>
		/********************************************************************/
		protected override void ChannelMixing(Mixer mixer, MixerInfo currentMixerInfo, int mixerFrequency, int stereoSeparation, int[][][] channelMap, MixerChannelInfo[] mixerChannels, VirtualChannelInfo virtualChannelInfo, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
		{
			// Loop through all the channels and mix the samples into the buffer
			for (int i = 0; i < mixerChannels.Length; i++)
			{
				MixerChannelInfo channelInfo = mixerChannels[i];
				MixerChannelSampleInfo channelSampleInfo = channelInfo.SampleInfo;

				if (channelInfo.Kick)
				{
					channelInfo.Current = ((long)channelSampleInfo.Sample.Start) << Mixer.FracBits;
					channelInfo.Kick = false;
					channelInfo.Active = true;
				}

				if (channelInfo.Frequency == 0)
					channelInfo.Active = false;

				if (channelInfo.Active)
				{
					channelInfo.Increment = ((long)channelInfo.Frequency << Mixer.FracBits) / mixerFrequency;

					int vol = channelInfo.Enabled ? channelInfo.Volume : 0;

					Array.Copy(channelInfo.PanningVolume, channelInfo.OldPanningVolume, channelInfo.PanningVolume.Length);

					int frontLeftSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontLeft];
					int frontRightSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontRight];

					if (channelInfo.Panning != (int)ChannelPanningType.Surround)
					{
						// Stereo, calculate the volume with panning
						int pan = (((channelInfo.Panning - 128) * stereoSeparation) / 128) + 128;

						channelInfo.PanningVolume[frontLeftSpeaker] = (vol * ((int)ChannelPanningType.Right - pan)) >> 8;
						channelInfo.PanningVolume[frontRightSpeaker] = (vol * pan) >> 8;
					}
					else
					{
						// Surround
						vol /= 2;

						if (currentMixerInfo.SurroundMode == SurroundMode.DolbyProLogic)
							channelInfo.PanningVolume[frontLeftSpeaker] = channelInfo.PanningVolume[frontRightSpeaker] = vol;
						else
						{
							channelInfo.PanningVolume[frontLeftSpeaker] = 0;
							channelInfo.PanningVolume[frontRightSpeaker] = 0;

							if (playerSpeakerToChannelMap.TryGetValue(SpeakerFlag.BackCenter, out int backCenterSpeaker))
							{
								channelInfo.PanningVolume[backCenterSpeaker] = vol;
							}
							else if (playerSpeakerToChannelMap.TryGetValue(SpeakerFlag.BackLeft, out int backLeftSpeaker) && playerSpeakerToChannelMap.TryGetValue(SpeakerFlag.BackRight, out int backRightSpeaker))
							{
								channelInfo.PanningVolume[backLeftSpeaker] = vol;
								channelInfo.PanningVolume[backRightSpeaker] = vol;
							}
							else
							{
								channelInfo.PanningVolume[frontLeftSpeaker] = vol;
								channelInfo.PanningVolume[frontRightSpeaker] = vol;
							}
						}
					}

					AddChannel(mixer, currentMixerInfo, channelInfo, channelMap[i], offsetInFrames, todoInFrames, playerSpeakerToChannelMap);
				}
			}
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Mix a channel into the buffer
		/// </summary>
		/********************************************************************/
		private void AddChannel(Mixer mixer, MixerInfo currentMixerInfo, MixerChannelInfo channelInfo, int[][] mixingBuffers, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
		{
			// todoInFrames at this point is actually the same as todoInSamples, since it works on the
			// sample to be mixed into the buf[] and the sample is in mono

			MixerChannelSampleInfo channelSampleInfo = channelInfo.SampleInfo;

			Array sampleData = channelSampleInfo.Sample.SampleData;

			if (sampleData == null)
			{
				channelInfo.Current = 0;
				channelInfo.Active = false;
				return;
			}

			// The current size of the playing sample in fixed point
			long idxEnd = channelSampleInfo.Sample.Length != 0 ? ((long)(channelSampleInfo.Sample.Start + channelSampleInfo.Sample.Length) << Mixer.FracBits) - 1 : 0;

			while (todoInFrames > 0)
			{
				int done = Math.Min((int)(((idxEnd - channelInfo.Current) / channelInfo.Increment) + 1), todoInFrames);
				long endPos = channelInfo.Current + (done * channelInfo.Increment);

				if (channelInfo.Volume != 0)
				{
					long newCurrent = endPos;
					int rampVolume = channelInfo.RampVolume;

					long levelSum = 0;

					int frontLeftSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontLeft];
					int frontRightSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontRight];

					if ((channelSampleInfo.Flags & SampleFlag.Stereo) != 0)
					{
						// Left channel
						if (channelInfo.PanningVolume[frontLeftSpeaker] != 0)
							newCurrent = mixer.MixSample(currentMixerInfo, channelInfo, sampleData, 0, 2, channelInfo.PanningVolume[frontLeftSpeaker], channelInfo.OldPanningVolume[frontLeftSpeaker], ref rampVolume, mixingBuffers[frontLeftSpeaker], offsetInFrames, done, ref levelSum);

						// Right channel
						if (channelInfo.PanningVolume[frontRightSpeaker] != 0)
						{
							rampVolume = channelInfo.RampVolume;
							newCurrent = mixer.MixSample(currentMixerInfo, channelInfo, sampleData, 1, 2, channelInfo.PanningVolume[frontRightSpeaker], channelInfo.OldPanningVolume[frontRightSpeaker], ref rampVolume, mixingBuffers[frontRightSpeaker], offsetInFrames, done, ref levelSum);
						}
					}
					else
					{
						if ((channelInfo.Panning == (int)ChannelPanningType.Surround) && (currentMixerInfo.SurroundMode == SurroundMode.DolbyProLogic))
						{
							// Mix the same sample into both front channels, but with negative volume on right channel
							// to encode it as Dolby Pro Logic surround
							for (int i = 0; i < mixingBuffers.Length; i++)
							{
								if (channelInfo.PanningVolume[i] != 0)
								{
									rampVolume = channelInfo.RampVolume;

									if (i == frontRightSpeaker)
										newCurrent = mixer.MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, -channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done, ref levelSum);
									else
										newCurrent = mixer.MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done, ref levelSum);
								}
							}
						}
						else
						{
							for (int i = 0; i < mixingBuffers.Length; i++)
							{
								if (channelInfo.PanningVolume[i] != 0)
								{
									rampVolume = channelInfo.RampVolume;
									newCurrent = mixer.MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done, ref levelSum);
								}
							}
						}
					}

					channelInfo.RampVolume = rampVolume;
					channelInfo.Current = newCurrent;
					channelInfo.LevelSum += levelSum;
				}
				else
				{
					// Update the sample position
					channelInfo.Current = endPos;
				}

				todoInFrames -= done;
				offsetInFrames += done;
			}
		}
		#endregion
	}
}
