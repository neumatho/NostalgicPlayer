/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Kit.C.Std;
using Polycode.NostalgicPlayer.Kit.C.Std.Iterators;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.SidPlayFp;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp
{
	/// <summary>
	/// 
	/// </summary>
	internal class SimpleMixer
	{
		private const int_least32_t Scale_Factor = 1 << 16;

		private const double Sqrt_2 = 1.41421356237;
		private const double Sqrt_3 = 1.73205080757;

		private static readonly int_least32_t[] scale =
		[
			Scale_Factor,									// 1 chip, no scale
			(int_least32_t)((1.0 / Sqrt_2) * Scale_Factor),	// 2 chips, scale by sqrt(2)
			(int_least32_t)((1.0 / Sqrt_3) * Scale_Factor),	// 3 chips, scale by sqrt(3)
		];

		private delegate int_least32_t MixerFunc();

		private readonly List<short[]> buffers = new List<short[]>();

		private readonly vector<int_least32_t> iSamples = new vector<int_least32_t>();

		private readonly List<MixerFunc> mix = new List<MixerFunc>();

		// Gains of the generic mixers, fixed point with SCALE_FACTOR as unity
		private readonly vector<int_least32_t> gainL = new vector<int_least32_t>();
		private readonly vector<int_least32_t> gainR = new vector<int_least32_t>();

		private int_least32_t monoScale = Scale_Factor;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SimpleMixer(bool stereo, CPointer<short[]> buffers, int chips, bool opl, CPointer<SidTuneInfo.pan_t> pans)
		{
			if ((stereo & pans.IsNotNull) || (chips > 3) || opl)
				SetupGeneric(stereo, opl, pans, chips);
			else
			{
				switch (chips)
				{
					case 1:
					{
						mix.Add(stereo ? Stereo_OneChip : () => Mono(1));

						if (stereo)
							mix.Add(Stereo_OneChip);

						break;
					}

					case 2:
					{
						mix.Add(stereo ? Stereo_Ch1_TwoChips : () => Mono(2));

						if (stereo)
							mix.Add(Stereo_Ch2_TwoChips);

						break;
					}

					case 3:
					{
						mix.Add(stereo ? Stereo_Ch1_ThreeChips : () => Mono(3));

						if (stereo)
							mix.Add(Stereo_Ch2_ThreeChips);

						break;
					}
				}
			}

			if (opl)
				chips++;

			iSamples.resize((size_t)chips);

			for (int i = 0; i < chips; i++)
				this.buffers.Add(buffers[i]);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public uint DoMix(short[] buffer, uint samples)
		{
			uint j = 0;

			for (uint i = 0; i < samples; i++)
			{
				for (size_t k = 0; k < (size_t)buffers.Count; k++)
				{
					short[] buf = buffers[(int)k];
					iSamples[(int)k] = buf[i];
				}

				foreach (MixerFunc mix in mix)
				{
					int_least32_t tmp = mix();
					buffer[j++] = Clip(tmp);
				}
			}

			return j;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public uint Channels()
		{
			return (uint)mix.Count;
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private c_short Clip(int_least32_t x)
		{
			if (x < c_short.MinValue)
				x = c_short.MinValue;

			if (x > c_short.MaxValue)
				x = c_short.MaxValue;

			return (c_short)x;
		}



		/********************************************************************/
		/// <summary>
		/// Fixed point gain 1/sqrt(n)
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int_least32_t InvSqrt(c_uint n)
		{
			return (int_least32_t)((1.0 / CMath.sqrt(n)) * Scale_Factor);
		}



		/********************************************************************/
		/// <summary>
		/// Setup the mixers for more than 3 chips or for per chip panning
		/// </summary>
		/********************************************************************/
		private void SetupGeneric(bool stereo, bool opl, CPointer<SidTuneInfo.pan_t> pans, c_int chips)
		{
			if (!stereo)
			{
				if (opl)
					chips++;

				monoScale = InvSqrt((c_uint)chips);
				mix.Add(MonoGeneric);
				return;
			}

			// Chips feeding each channel, a centered chip feeds both
			c_uint countL = 0;
			c_uint countR = 0;

			for (c_int i = 0; i < chips; i++)
			{
				SidTuneInfo.pan_t pan = pans.IsNotNull ? pans[i] : SidTuneInfo.pan_t.PAN_CENTER;

				if (pan != SidTuneInfo.pan_t.PAN_RIGHT)
					countL++;

				if (pan != SidTuneInfo.pan_t.PAN_LEFT)
					countR++;
			}

			if (opl)
			{
				countL++;
				countR++;
			}

			//  Scale by chips in channel, empty channel stays silent
			int_least32_t scaleL = countL != 0 ? InvSqrt(countL) : 0;
			int_least32_t scaleR = countR != 0 ? InvSqrt(countR) : 0;

			for (c_int i = 0; i < chips; i++)
			{
				SidTuneInfo.pan_t pan = pans.IsNotNull ? pans[i] : SidTuneInfo.pan_t.PAN_CENTER;

				gainL.push_back(pan != SidTuneInfo.pan_t.PAN_RIGHT ? scaleL : 0);
				gainR.push_back(pan != SidTuneInfo.pan_t.PAN_LEFT ? scaleR : 0);
			}

			if (opl)
			{
				gainL.push_back(scaleL);
				gainR.push_back(scaleR);
			}

			mix.Add(Stereo_Ch1_Generic);
			mix.Add(Stereo_Ch2_Generic);
		}

		//
		// Channel matrix
		//
		//   C1
		// L 1.0
		// R 1.0
		//
		//   C1    C2
		// L 1.0   0.5
		// R 0.5   1.0
		//
		//   C1    C2    C3
		// L 1.0   1.0   0.5
		// R 0.5   1.0   1.0
		//

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private int_least32_t Mono(int chips)
		{
			int_least32_t res = Numeric.accumulate(iSamples.begin(), iSamples.end(), 0);

			return res * scale[chips - 1] / Scale_Factor;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private int_least32_t Stereo_OneChip()
		{
			return iSamples[0];
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private int_least32_t Stereo_Ch1_TwoChips()
		{
			return (int_least32_t)((iSamples[0] + (0.5 * iSamples[1])) * scale[1] / Scale_Factor);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private int_least32_t Stereo_Ch2_TwoChips()
		{
			return (int_least32_t)(((0.5 * iSamples[0]) + iSamples[1]) * scale[1] / Scale_Factor);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private int_least32_t Stereo_Ch1_ThreeChips()
		{
			return (int_least32_t)((iSamples[0] + iSamples[1] + (0.5 * iSamples[2])) * scale[2] / Scale_Factor);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private int_least32_t Stereo_Ch2_ThreeChips()
		{
			return (int_least32_t)(((0.5 * iSamples[0]) + iSamples[1] + iSamples[2]) * scale[2] / Scale_Factor);
		}



		/********************************************************************/
		/// <summary>
		/// Generic mixing, any number of chips
		/// </summary>
		/********************************************************************/
		private int_least32_t MonoGeneric()
		{
			int_least64_t res = Numeric.accumulate(iSamples.begin(), iSamples.end(), (int_least64_t)0);

			return (int_least32_t)(res * monoScale / Scale_Factor);
		}



		/********************************************************************/
		/// <summary>
		/// Generic mixing, any number of chips
		/// </summary>
		/********************************************************************/
		private int_least32_t StereoGeneric(vector<int_least32_t> gain)
		{
			int_least64_t res = Numeric.inner_product(iSamples.begin(), iSamples.end(), gain.begin(), (int_least64_t)0);

			return (int_least32_t)(res / Scale_Factor);
		}



		/********************************************************************/
		/// <summary>
		/// Generic mixing, any number of chips
		/// </summary>
		/********************************************************************/
		private int_least32_t Stereo_Ch1_Generic()
		{
			return StereoGeneric(gainL);
		}



		/********************************************************************/
		/// <summary>
		/// Generic mixing, any number of chips
		/// </summary>
		/********************************************************************/
		private int_least32_t Stereo_Ch2_Generic()
		{
			return StereoGeneric(gainR);
		}
		#endregion
	}
}
