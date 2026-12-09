/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Runtime.CompilerServices;
using Polycode.NostalgicPlayer.Kit.C;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Libs.Emu8950
{
	/// <summary>
	/// Rate converter
	/// </summary>
	internal class Opl_RateConv
	{
		/// <summary>
		/// LW is truncate length of sinc(x) calculation.
		/// Lower LW is faster, higher LW results better quality.
		/// LW must be a non-zero positive even number, no upper limit.
		/// LW=16 or greater is recommended when upsampling.
		/// LW=8 is practically okay for downsampling.
		/// </summary>
		private const c_int LW = 16;

		/// <summary>
		/// Number of phases between two input samples. must be a power of 2
		/// </summary>
		private const c_int SINC_RESO_BITS = 8;
		private const c_int SINC_RESO = 1 << SINC_RESO_BITS;
		private const c_int SINC_AMP_BITS = 12;

		private c_int ch;

		/// <summary>
		/// Fractional phase of the output in 0.32 fixed point
		/// </summary>
#pragma warning disable CS0414 // Field is assigned but its value is never used
		private uint32_t timer;
#pragma warning restore CS0414 // Field is assigned but its value is never used

		/// <summary>
		/// Fractional part of f_ratio in 0.32 fixed point
		/// </summary>
		private uint32_t timer_Step;

		private c_double f_Ratio;
		private int16_t[] sinc_Table;

		/// <summary>
		/// Ring buffer of LW samples per channel, stored twice so that the latest LW samples are contiguous
		/// </summary>
		private int16_t[][] buf;
		private c_int[] pos;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public Opl_RateConv(c_double f_Inp, c_double f_Out, c_int ch)
		{
			this.ch = ch;
			f_Ratio = f_Inp / f_Out;
			timer_Step = (uint32_t)((f_Ratio - CMath.floor(f_Ratio)) * 4294967296.0);

			buf = new int16_t[ch][];
			pos = new c_int[ch];

			for (c_int i = 0; i < ch; i++)
				buf[i] = new int16_t[LW * 2];

			// sinc_table[p * LW + k] is the coefficient for buf[k] at phase dn = p / SINC_RESO (0 <= p <= SINC_RESO).
			// The coefficients for p and SINC_RESO - p are the same in reverse order, but both are kept to avoid a branch
			sinc_Table = new int16_t[(SINC_RESO + 1) * LW];

			for (c_int i = 0; i < ((SINC_RESO + 1) * LW); i++)
			{
				c_double x = CMath.fabs((i % LW) - ((LW / 2) - 1) - ((c_double)(i / LW) / SINC_RESO));

				if (f_Out < f_Inp)
				{
					// For downsampling
					sinc_Table[i] = (int16_t)((1 << SINC_AMP_BITS) * Windowed_Sinc(x / f_Ratio) / f_Ratio);
				}
				else
				{
					// For upsampling
					sinc_Table[i] = (int16_t)((1 << SINC_AMP_BITS) * Windowed_Sinc(x));
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// p is the output phase in SINC_RESO units (0 ‹= p ‹= SINC_RESO)
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int16_t RateConv_Get(c_int ch, uint32_t p)
		{
			CPointer<int16_t> buf = new CPointer<int16_t>(this.buf[ch], pos[ch]);
			CPointer<int16_t> coef = new CPointer<int16_t>(sinc_Table, (int)(p * LW));
			int32_t sum = 0;

			for (c_int k = 0; k < LW; k++)
				sum += buf[k] * coef[k];

			return (int16_t)(sum >> SINC_AMP_BITS);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_RateConv_Reset()
		{
			timer = 0;

			for (c_int i = 0; i < ch; i++)
			{
				pos[i] = 0;
				CMemory.memset<int16_t>(buf[i], 0, LW * 2);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Put original data to this converter at f_inp
		/// </summary>
		/********************************************************************/
		public void Opl_RateConv_PutData(c_int ch, int16_t data)
		{
			int16_t[] buf = this.buf[ch];
			c_int pos = this.pos[ch];
			buf[pos] = buf[pos + LW] = data;
			this.pos[ch] = (pos + 1 == LW) ? 0 : pos + 1;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_RateConv_Delete()
		{
			buf = null;
			pos = null;
			sinc_Table = null;
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private c_double Blackman(c_double x)
		{
			return 0.42 - (0.5 * CMath.cos(2 * Math.PI * x)) + (0.08 * CMath.cos(4 * Math.PI * x));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private c_double Sinc(c_double x)
		{
			return x == 0.0 ? 1.0 : CMath.sin(Math.PI * x) / (Math.PI * x);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private c_double Windowed_Sinc(c_double x)
		{
			return Blackman(0.5 + (0.5 * x / (LW / 2))) * Sinc(x);
		}
		#endregion
	}
}
