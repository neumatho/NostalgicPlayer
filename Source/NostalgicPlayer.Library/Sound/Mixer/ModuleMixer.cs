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
using Polycode.NostalgicPlayer.Kit.Interfaces;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer
{
	/// <summary>
	/// This mixer is used for most players
	/// </summary>
	internal class ModuleMixer : ChannelMixerBase
	{
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ModuleMixer(IVisualizerFactory visualizerFactory) : base(visualizerFactory)
		{
		}

		#region ChannelMixerBase implementation
		/********************************************************************/
		/// <summary>
		/// Allocate the virtual channels
		/// </summary>
		/********************************************************************/
		protected override VirtualChannelInfo CreateVirtualChannels(int channelCount)
		{
			IModuleChannel[] channels = new IModuleChannel[channelCount];
			for (int i = 0; i < channelCount; i++)
				channels[i] = new ModuleChannel();

			return new VirtualChannelInfo(channels);
		}



		/********************************************************************/
		/// <summary>
		/// Will parse the channel information and fill in the given mixer
		/// channels. Will then return visualizer changed information
		/// </summary>
		/********************************************************************/
		protected override ChannelChanged[] ParseChannel(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels)
		{
			ChannelChanged[] changedChannels = new ChannelChanged[mixerChannels.Length];

			for (int i = 0; i < mixerChannels.Length; i++)
			{
				ModuleChannel channel = (ModuleChannel)virtualChannelInfo.ModuleChannels[i];
				MixerChannelInfo mixerChannel = mixerChannels[i];

				changedChannels[i] = channel.SetMixerChannel(mixerChannel, ClickBuffer);
			}

			return changedChannels;
		}



		/********************************************************************/
		/// <summary>
		/// Set channels as active/non-active
		/// </summary>
		/********************************************************************/
		protected override void SetChannelAsActive(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels)
		{
			// Check all the channels to see if they are still active
			for (int i = 0; i < mixerChannels.Length; i++)
				((ModuleChannel)virtualChannelInfo.ModuleChannels[i]).Active(mixerChannels[i].Active);
		}



		/********************************************************************/
		/// <summary>
		/// Mix all the channels together
		/// </summary>
		/********************************************************************/
		protected override void ChannelMixing(MixerInfo currentMixerInfo, int mixerFrequency, int stereoSeparation, int[][][] channelMap, MixerChannelInfo[] mixerChannels, VirtualChannelInfo virtualChannelInfo, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
		{
			// Loop through all the channels and mix the samples into the buffer
			for (int i = 0; i < mixerChannels.Length; i++)
			{
				MixerChannelInfo channelInfo = mixerChannels[i];
				MixerChannelSampleInfo channelSampleInfo = channelInfo.SampleInfo;

				if (channelInfo.Kick)
				{
					channelInfo.Current = ((long)channelSampleInfo.Sample.Start) << FracBits;
					channelInfo.Kick = false;
					channelInfo.Active = true;
				}

				if (channelInfo.Frequency == 0)
					channelInfo.Active = false;

				if (channelInfo.Active)
				{
					channelInfo.Increment = ((long)channelInfo.Frequency << FracBits) / mixerFrequency;

					if ((channelSampleInfo.Flags & SampleFlag.Reverse) != 0)
						channelInfo.Increment = -channelInfo.Increment;

					if ((channelInfo.Flags & MixerChannelFlag.ChangePosition) != 0)
					{
						long newPosition;

						if (channelInfo.RelativePosition)
							newPosition = (channelInfo.Current >> FracBits) + channelInfo.NewPosition;
						else
							newPosition = channelInfo.NewPosition;

						if ((newPosition >= 0) && (newPosition < (channelSampleInfo.Loop != null ? (channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) : (channelSampleInfo.Sample.Start + channelSampleInfo.Sample.Length))))
							channelInfo.Current = newPosition << FracBits;

						channelInfo.Flags &= ~MixerChannelFlag.ChangePosition;
					}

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

					AddChannel(currentMixerInfo, channelInfo, channelMap[i], offsetInFrames, todoInFrames, playerSpeakerToChannelMap);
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
		private void AddChannel(MixerInfo currentMixerInfo, MixerChannelInfo channelInfo, int[][] mixingBuffers, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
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
			long idxEnd = channelSampleInfo.Sample.Length != 0 ? ((long)(channelSampleInfo.Sample.Start + channelSampleInfo.Sample.Length) << FracBits) - 1 : 0;

			long idxLoopStart = 0, idxLoopEnd = 0;

			if (channelSampleInfo.Loop != null)
			{
				// The loop start position in fixed point
				idxLoopStart = (long)channelSampleInfo.Loop.Start << FracBits;

				// The loop end position in fixed point
				idxLoopEnd = channelSampleInfo.Loop.Length != 0 ? ((long)(channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) << FracBits) - 1 : 0;
			}

			while (todoInFrames > 0)
			{
				// Update the 'current' index so the sample loops, or
				// stops playing if it reached the end of the sample
				if ((channelSampleInfo.Flags & SampleFlag.Reverse) != 0)
				{
					// The sampling is playing in reverse
					if ((channelSampleInfo.Loop != null) && (channelInfo.Current < idxLoopStart))
					{
						// The sample is looping, and has reached the loop start index
						if ((channelSampleInfo.Flags & SampleFlag.Bidi) != 0)
						{
							// Sample is doing bidirectional loops, so 'bounce'
							// the current index against the idxLoopStart
							channelInfo.Current = idxLoopStart + (idxLoopStart - channelInfo.Current);
							channelInfo.Increment = -channelInfo.Increment;
							channelSampleInfo.Flags &= ~SampleFlag.Reverse;
						}
						else
						{
							// Normal backwards looping, so set the
							// current position to loopEnd index
							channelInfo.Current = idxLoopEnd - (idxLoopStart - channelInfo.Current);
						}
					}
					else
					{
						// The sample is not looping, so check if it reached index 0
						if (channelInfo.Current < 0)
						{
							// Playing index reached 0, so stop playing this sample
							channelInfo.Current = 0;
							channelInfo.Active = false;
							break;
						}
					}
				}
				else
				{
					void SetNewSample()
					{
						channelInfo.SampleInfo = channelInfo.NewSampleInfo;
						channelInfo.NewSampleInfo = null;

						channelSampleInfo = channelInfo.SampleInfo;
						channelInfo.Current = (long)channelSampleInfo.Sample.Start << FracBits;
						idxEnd = channelSampleInfo.Sample.Length != 0 ? ((long)(channelSampleInfo.Sample.Start + channelSampleInfo.Sample.Length) << FracBits) - 1 : 0;

						if (channelSampleInfo.Loop != null)
						{
							idxLoopStart = (long)channelSampleInfo.Loop.Start << FracBits;
							idxLoopEnd = channelSampleInfo.Loop.Length != 0 ? ((long)(channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) << FracBits) - 1 : 0;
						}
						else
						{
							idxLoopStart = 0;
							idxLoopEnd = 0;
						}

						sampleData = channelSampleInfo.Sample.SampleData;
					}

					// The sample is playing forward
					if (channelSampleInfo.Loop != null)
					{
						if (channelInfo.Current >= idxLoopEnd)
						{
							if (channelInfo.NewSampleInfo != null)
								SetNewSample();
							else
							{
								// Loop sample
								//
								// Copy the loop address
								sampleData = channelSampleInfo.Loop.SampleData;

								// Recalculate loop indexes
								long idxNewLoopStart = (long)channelSampleInfo.Loop.Start << FracBits;
								long idxNewLoopEnd = channelSampleInfo.Loop.Length != 0 ? ((long)(channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) << FracBits) - 1 : 0;

								// The sample is looping, so check if it reached the loopEnd index
								if ((channelInfo.SampleInfo.Flags & SampleFlag.Bidi) != 0)
								{
									// Sample is doing bidirectional loops, so 'bounce'
									// the current index against the idxLoopEnd
									channelInfo.Current = idxNewLoopEnd - (channelInfo.Current - idxLoopEnd);
									channelInfo.Increment = -channelInfo.Increment;
									channelSampleInfo.Flags |= SampleFlag.Reverse;
								}
								else
								{
									// Normal looping, so set the
									// current position to loopEnd index
									channelInfo.Current = idxNewLoopStart + (channelInfo.Current - idxLoopEnd);
								}

								idxLoopStart = idxNewLoopStart;
								idxLoopEnd = idxNewLoopEnd;
							}
						}
					}
					else
					{
						// Sample is not looping, so check if it reached the last position
						if (channelInfo.Current >= idxEnd)
						{
							if (channelInfo.NewSampleInfo != null)
								SetNewSample();
							else
							{
								// Stop playing this sample
								channelInfo.Current = 0;
								channelInfo.Active = false;
								break;
							}
						}
					}
				}

				long end = (channelSampleInfo.Flags & SampleFlag.Reverse) != 0 ? channelSampleInfo.Loop != null ? idxLoopStart : 0 :
							channelSampleInfo.Loop != null ? idxLoopEnd : idxEnd;

				// If the sample is not blocked
				int done;

				if (((channelInfo.Increment > 0) && (channelInfo.Current >= end)) || ((channelInfo.Increment < 0) && (channelInfo.Current <= end)) || (channelInfo.Increment == 0))
					done = 0;
				else
				{
					done = Math.Min((int)(((end - channelInfo.Current) / channelInfo.Increment) + 1), todoInFrames);
					if (done < 0)
						done = 0;
				}

				if (done == 0)
				{
					channelInfo.Active = false;
					break;
				}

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
							newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 2, channelInfo.PanningVolume[frontLeftSpeaker], channelInfo.OldPanningVolume[frontLeftSpeaker], ref rampVolume, mixingBuffers[frontLeftSpeaker], offsetInFrames, done, ref levelSum);

						// Right channel
						if (channelInfo.PanningVolume[frontRightSpeaker] != 0)
						{
							rampVolume = channelInfo.RampVolume;
							newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 1, 2, channelInfo.PanningVolume[frontRightSpeaker], channelInfo.OldPanningVolume[frontRightSpeaker], ref rampVolume, mixingBuffers[frontRightSpeaker], offsetInFrames, done, ref levelSum);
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
										newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, -channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done, ref levelSum);
									else
										newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done, ref levelSum);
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
									newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done, ref levelSum);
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
