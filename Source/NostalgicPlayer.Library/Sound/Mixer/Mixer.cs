/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;
using Polycode.NostalgicPlayer.Library.Utility;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer
{
	/// <summary>
	/// Contains the real mixer functions
	///
	/// Here is a short description of how I see samples/frames etc.
	///
	/// You have a buffer which is 2000 bytes in size, which contains
	/// 16-bit samples in stereo
	///
	/// buffer have 2000 number of bytes
	/// buffer have 1000 number of samples
	/// buffer have 500 number of frames
	/// </summary>
	internal class Mixer
	{
		public const int FracBits = 11;
		private const int FracMask = ((1 << FracBits) - 1);

		private const int ClickShift = 6;
		public const int ClickBuffer = 1 << ClickShift;

		private const int MixBitShift = 7;

		/********************************************************************/
		/// <summary>
		/// Will stop any playing samples in the channels
		/// </summary>
		/********************************************************************/
		public void ClearChannels(MixerChannelInfo[] mixerChannels, int mixerChannelCount)
		{
			for (int i = 0; i < mixerChannels.Length; i++)
			{
				mixerChannels[i] = new MixerChannelInfo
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
		/// Mix the given sample into the output buffers
		/// </summary>
		/********************************************************************/
		public long MixSample(MixerInfo currentMixerInfo, MixerChannelInfo channelInfo, Array sampleData, uint sampleStartOffset, int sampleStep, int volume, int oldVolume, ref int rampVolume, int[] mixingBuffer, int offsetInFrames, int todoInFrames, ref long levelSum)
		{
			channelInfo.LevelFrames += todoInFrames;

			// Check to see if we need to make interpolation on the mixing
			if (currentMixerInfo.InterpolationMode == InterpolationMode.Always)
			{
				if ((channelInfo.SampleInfo.Flags & SampleFlag._16Bits) != 0)
				{
					Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(sampleData, sampleStartOffset);

					return Mix16Interpolation(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, oldVolume, ref rampVolume, ref levelSum);
				}
				else
				{
					// 8 bit input sample to be mixed
					Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(sampleData, sampleStartOffset);

					return Mix8Interpolation(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, oldVolume, ref rampVolume, ref levelSum);
				}
			}

			// No interpolation
			if ((channelInfo.SampleInfo.Flags & SampleFlag._16Bits) != 0)
			{
				// 16 bit input sample to be mixed
				Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(sampleData, sampleStartOffset);

				return Mix16Normal(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, ref levelSum);
			}
			else
			{
				// 8 bit input sample to be mixed
				Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(sampleData, sampleStartOffset);

				return Mix8Normal(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, ref levelSum);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Converts the mixed data to 32 bit in same buffer
		/// </summary>
		/********************************************************************/
		public void ConvertMixedData(int[] buffer, int todoInFrames)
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

		#region 8 bit sample
		/********************************************************************/
		/// <summary>
		/// Mixes an 8 bit sample into the output buffer
		/// </summary>
		/********************************************************************/
		private long Mix8Normal(Span<sbyte> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume, ref long levelSum)
		{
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
		private long Mix8Interpolation(Span<sbyte> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume, int oldVolume, ref int rampVolume, ref long levelSum)
		{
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
		private long Mix16Normal(Span<short> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume, ref long levelSum)
		{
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
		private long Mix16Interpolation(Span<short> source, int sampleStep, int[] dest, int offsetInSamples, long index, long increment, int todoInFrames, int volume, int oldVolume, ref int rampVolume, ref long levelSum)
		{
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
	}
}
