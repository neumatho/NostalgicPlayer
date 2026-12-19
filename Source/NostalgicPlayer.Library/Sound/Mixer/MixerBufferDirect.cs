/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.ObjectModel;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;
using Polycode.NostalgicPlayer.Library.Utility;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer
{
	/// <summary>
	/// Used when a player using buffer direct mode
	/// </summary>
	internal class MixerBufferDirect : MixerBase
	{
		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Will initialize mixer stuff
		/// </summary>
		/********************************************************************/
		protected override void InitMixer()
		{
			if (virtualChannelCount != mixerChannelCount)
				throw new ArgumentException("Both virtual and mixer channel counts need to be the same");
		}



		/********************************************************************/
		/// <summary>
		/// Will cleanup mixer stuff
		/// </summary>
		/********************************************************************/
		protected override void CleanupMixer()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Returns the click constant value
		/// </summary>
		/********************************************************************/
		public override int GetClickConstant()
		{
			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// This is the main mixer method
		/// </summary>
		/********************************************************************/
		public override void Mixing(MixerInfo currentMixerInfo, int[][][] channelMap, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
		{
			for (int i = 0; i < virtualChannelCount; i++)
				AddPlayerSamples(mixerChannelInfo[i], channelMap[i][i], offsetInFrames, todoInFrames);
		}



		/********************************************************************/
		/// <summary>
		/// Convert the mixing buffer to 32 bit
		/// </summary>
		/********************************************************************/
		public override void ConvertMixedData(int[] buffer, int todoInFrames)
		{
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Convert the output from the player to 32-bit samples
		/// </summary>
		/********************************************************************/
		private void AddPlayerSamples(MixerChannelInfo channelInfo, int[] mixingBuffer, int offsetInFrames, int todoInFrames)
		{
			MixerChannelSampleInfo channelSampleInfo = channelInfo.SampleInfo;

			if (channelInfo.Kick)
			{
				channelInfo.Current = channelSampleInfo.Sample.Start;
				channelInfo.Kick = false;
				channelInfo.Active = true;
			}

			int countInFrames = Math.Min(todoInFrames, (int)channelSampleInfo.Sample.Length - (int)channelInfo.Current);
			if (countInFrames > 0)
			{
				int vol = channelInfo.Enabled ? MasterVolume : 0;
				vol *= 128;

				if ((channelSampleInfo.Flags & SampleFlag._16Bits) != 0)
				{
					// 16-bit
					Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(channelSampleInfo.Sample.SampleData, 0);

					for (int i = (int)channelInfo.Current; i < (channelInfo.Current + countInFrames); i++)
						mixingBuffer[offsetInFrames++] = (int)((((long)source[i] << 16) * vol) / 32768);

					channelInfo.Current += countInFrames;
				}
				else
				{
					// 8-bit
					Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(channelSampleInfo.Sample.SampleData, 0);

					for (int i = (int)channelInfo.Current; i < (channelInfo.Current + countInFrames); i++)
						mixingBuffer[offsetInFrames++] = (int)((((long)source[i] << 32) * vol) / 32768);

					channelInfo.Current += countInFrames;
				}
			}
		}
		#endregion
	}
}
