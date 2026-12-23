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
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels.Mixers
{
	/// <summary>
	/// This mixer is used when player use Paula simulation
	/// </summary>
	internal class PaulaMixer : ChannelMixerBase
	{
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public PaulaMixer(IVisualizerFactory visualizerFactory) : base(visualizerFactory)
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
			IPaulaChannel[] channels = new IPaulaChannel[channelCount];
			for (int i = 0; i < channelCount; i++)
				channels[i] = new PaulaChannel();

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
				PaulaChannel channel = (PaulaChannel)virtualChannelInfo.PaulaChannels[i];
				MixerChannelInfo mixerChannel = mixerChannels[i];

				changedChannels[i] = channel.SetMixerChannel(mixerChannel);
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

				if ((channelInfo.Frequency == 0) || (channelSampleInfo.Sample.Length < 4))
					channelInfo.Active = false;

				if (channelInfo.Active)
				{
					channelInfo.Increment = ((long)channelInfo.Frequency << Mixer.FracBits) / mixerFrequency;

					int vol = channelInfo.Enabled ? channelInfo.Volume : 0;

					Array.Copy(channelInfo.PanningVolume, channelInfo.OldPanningVolume, channelInfo.PanningVolume.Length);

					int frontLeftSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontLeft];
					int frontRightSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontRight];

					int pan = (((channelInfo.Panning - 128) * stereoSeparation) / 128) + 128;

					channelInfo.PanningVolume[frontLeftSpeaker] = (vol * ((int)ChannelPanningType.Right - pan)) >> 8;
					channelInfo.PanningVolume[frontRightSpeaker] = (vol * pan) >> 8;

					AddChannel(mixer, currentMixerInfo, channelInfo, virtualChannelInfo.PaulaChannels[i], channelMap[i], offsetInFrames, todoInFrames);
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
		private void AddChannel(Mixer mixer, MixerInfo currentMixerInfo, MixerChannelInfo channelInfo, IPaulaChannel paulaChannel, int[][] mixingBuffers, int offsetInFrames, int todoInFrames)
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
				bool HandleInterrupt()
				{
					if (paulaChannel.Interrupt == null)
						return false;

					InterruptResult result = paulaChannel.Interrupt();
					if (result == null)
						return false;

					channelSampleInfo.Sample.SampleData = result.NewSampleAddress;
					channelSampleInfo.Sample.Start = result.StartOffset;
					channelSampleInfo.Sample.Length = result.Length;

					sampleData = result.NewSampleAddress;
					channelInfo.Current = (long)result.StartOffset << Mixer.FracBits;
					idxEnd = result.Length != 0 ? ((long)(result.StartOffset + result.Length) << Mixer.FracBits) - 1 : 0;

					long maxIdx = ((long)sampleData.Length << Mixer.FracBits) - 1;
					if (idxEnd > maxIdx)
						idxEnd = maxIdx;

					return true;
				}

				// Check if the sample has reached the last position
				if (channelInfo.Current >= idxEnd)
				{
					if (!HandleInterrupt())
					{
						// Stop playing this sample
						channelInfo.Current = 0;
						channelInfo.Active = false;
						break;
					}
				}

				// If the sample is not blocked
				int done;

				if (((channelInfo.Increment > 0) && (channelInfo.Current >= idxEnd)) || (channelInfo.Increment == 0))
					done = 0;
				else
				{
					done = Math.Min((int)(((idxEnd - channelInfo.Current) / channelInfo.Increment) + 1), todoInFrames);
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

					for (int i = 0; i < mixingBuffers.Length; i++)
					{
						if (channelInfo.PanningVolume[i] != 0)
						{
							rampVolume = channelInfo.RampVolume;
							newCurrent = mixer.MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done, ref levelSum);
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
