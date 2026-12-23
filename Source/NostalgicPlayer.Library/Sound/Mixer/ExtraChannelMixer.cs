/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Kit.Utility;
using Polycode.NostalgicPlayer.Library.Interfaces;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer
{
	/// <summary>
	/// Implement extra channels that can be added into the mixed output
	/// </summary>
	internal class ExtraChannelMixer : ChannelMixer
	{
		private int mixerFrequency;

		private IExtraChannels extraChannelsInstance;
		private int extraChannelsNumber;
		private IModuleChannel[] extraChannelsChannels;
		private MixerChannelInfo[] extraMixerChannels;

		private int[][] extraChannelsMixingBuffer;
		private int[][][] extraChannelsMixerBufferMap;
		private int[] extraChannelsTempBuffer;

		/********************************************************************/
		/// <summary>
		/// Initialize extra channels
		/// </summary>
		/********************************************************************/
		public void Initialize(IExtraChannels extraChannels, int mixerChannelCount)
		{
			if (extraChannels != null)
			{
				extraChannelsInstance = extraChannels;
				extraChannels.Initialize();

				extraChannelsNumber = extraChannels.ExtraChannels;

				if (extraChannelsNumber != 0)
				{
					extraMixerChannels = new MixerChannelInfo[extraChannelsNumber];

					// Clear the channels
					ClearChannels(extraMixerChannels, mixerChannelCount);

					// Allocate channel objects
					extraChannelsChannels = new IModuleChannel[extraChannelsNumber];
					for (int i = 0; i < extraChannelsNumber; i++)
						extraChannelsChannels[i] = new ModuleChannel();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Cleanup extra channels
		/// </summary>
		/********************************************************************/
		public void Cleanup()
		{
			if (extraChannelsInstance != null)
			{
				extraChannelsInstance.Cleanup();
				extraChannelsInstance = null;

				extraChannelsChannels = null;
				extraChannelsMixingBuffer = null;
				extraChannelsMixerBufferMap = null;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Set the output format
		/// </summary>
		/********************************************************************/
		public void SetOutputFormat(OutputInfo outputInformation, int mixerChannelCount)
		{
			mixerFrequency = outputInformation.Frequency;

			if (extraChannelsNumber != 0)
			{
				extraChannelsMixingBuffer = CreateMixerBuffers(mixerChannelCount, outputInformation.BufferSizeInFrames);

				// Create channel mapping
				extraChannelsMixerBufferMap = new int[extraChannelsNumber][][];

				for (int i = 0; i < extraChannelsNumber; i++)
				{
					extraChannelsMixerBufferMap[i] = new int[mixerChannelCount][];

					for (int j = 0; j < mixerChannelCount; j++)
						extraChannelsMixerBufferMap[i][j] = extraChannelsMixingBuffer[j];
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// This will mix any extra samples playing
		/// </summary>
		/********************************************************************/
		public int MixExtraChannels(MixerInfo currentMixerInfo, int stereoSeparation, int todoInFrames, DownMixer downMixer)
		{
			int totalFrames = 0;

			// Add extra channels if needed
			if ((extraChannelsInstance != null) && (extraChannelsNumber > 0))
			{
				if (extraChannelsInstance.PlayChannels(extraChannelsChannels))
				{
					foreach (int[] buffer in extraChannelsMixingBuffer)
						Array.Clear(buffer, 0, buffer.Length);

					// Parse the channels
					for (int i = 0; i < extraChannelsNumber; i++)
						((ModuleChannel)extraChannelsChannels[i]).SetMixerChannel(extraMixerChannels[i], ClickBuffer);

					// Mix the data
					Mixing(currentMixerInfo, mixerFrequency, stereoSeparation, extraChannelsMixerBufferMap, extraMixerChannels, 0, todoInFrames, downMixer.PlayerSpeakerToChannelMap);

					// Check all the channels to see if they are still active
					for (int i = 0; i < extraChannelsNumber; i++)
						((ModuleChannel)extraChannelsChannels[i]).Active(extraMixerChannels[i].Active);

					totalFrames = todoInFrames;
				}
			}

			return totalFrames;
		}



		/********************************************************************/
		/// <summary>
		/// Will mix the channel mixer and extra channel mixer data together
		/// </summary>
		/********************************************************************/
		public void AddExtraChannelsIntoOutput(MixerInfo currentMixerInfo, Span<int> outputBuffer, int outputChannelCount, int todoInFrames, DownMixer downMixer)
		{
			if ((extraChannelsTempBuffer == null) || (extraChannelsTempBuffer.Length < outputBuffer.Length))
				extraChannelsTempBuffer = new int[outputBuffer.Length];

			// Now convert the mixed data to real 32 bit samples
			foreach (int[] buffer in extraChannelsMixingBuffer)
				ConvertMixedData(buffer, todoInFrames);

			// Convert to output format
			downMixer.ConvertToOutputFormat(currentMixerInfo, extraChannelsMixingBuffer, extraChannelsTempBuffer, todoInFrames);

			// Mix extra output format into the main output format
			int todoInSamples = todoInFrames * outputChannelCount;

			for (int i = 0; i < todoInSamples; i++)
			{
				long val = (long)extraChannelsTempBuffer[i] + outputBuffer[i];
				val = (val >= int.MaxValue) ? int.MaxValue - 1 : (val < int.MinValue) ? int.MinValue : val;
				outputBuffer[i] = (int)val;
			}
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Initialize mixer buffer info array
		/// </summary>
		/********************************************************************/
		private int[][] CreateMixerBuffers(int mixerChannelCount, int bufferSizeInFrames)
		{
			return ArrayHelper.Initialize2Arrays<int>(mixerChannelCount, bufferSizeInFrames);
		}
		#endregion
	}
}
