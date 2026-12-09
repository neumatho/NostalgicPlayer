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
	/// ADPCM for Y8950
	/// </summary>
	internal class Opl_Adpcm
	{
		private const uint32_t DMAX = 0x5fff;
		private const uint32_t DMIN = 0x7f;
		private const uint32_t DDEF = 0x7f;

		private const c_int DECODE_MAX = 32767;
		private const c_int DECODE_MIN = -32768;

		// Bitmask for register $07
		private const uint8_t R07_RESET = 1;
		private const uint8_t R07_SP_OFF = 8;
		private const uint8_t R07_REPEAT = 16;
		private const uint8_t R07_MEMORY_DATA = 32;
		private const uint8_t R07_REC = 64;
		private const uint8_t R07_START = 128;

		// Bitmask for register $08
		private const uint8_t R08_ROM = 1;
		private const uint8_t R08_64K = 2;
		private const uint8_t R08_DA_AD = 4;
		private const uint8_t R08_SAMPL = 8;
		private const uint8_t R08_NOTE_SET = 64;
		private const uint8_t R08_CSM = 128;

		private const c_int RAM_SIZE = 256 * 1024;
		private const c_int ROM_SIZE = 256 * 1024;

		private const c_int DELTA_ADDR_MAX = 1 << 16;
		private const c_int DELTA_ADDR_MASK = DELTA_ADDR_MAX - 1;

		[Flags]
		private enum Status : uint8_t
		{
			None = 0,
			Pcm_Bsy = 1,
			Buf_Rdy = 8,
			Eos = 16
		}

		/// <summary>
		/// This table values are from ymdelta.c by Tatsuyuki Satoh
		/// </summary>
		private static readonly uint32_t[] F =
		[
			57, 57, 57, 57, 77, 102, 128, 153
		];

		private uint32_t clk;

		private readonly uint8_t[] reg = new uint8_t[0x20];

		/// <summary>
		/// ADPCM data
		/// </summary>
		private uint8_t[] wave;

		/// <summary>
		/// [0] RAM, [1] ROM
		/// </summary>
		private readonly uint8_t[][] memory = new uint8_t[2][];

		private Status status;

		private uint32_t start_Addr;
		private uint32_t stop_Addr;

		/// <summary>
		/// Current play address * 2
		/// </summary>
		private uint32_t play_Addr;

		/// <summary>
		/// 16 bit address
		/// </summary>
		private uint32_t delta_Addr;
		private uint32_t delta_N;
		private uint32_t play_Addr_Mask;

		private uint8_t play_Start;

		private readonly int32_t[] output = new int32_t[2];
		private uint32_t diff;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public Opl_Adpcm(uint32_t clk)
		{
			this.clk = clk;

			// 256 Kbytes RAM
			memory[0] = new uint8_t[RAM_SIZE];
			CMemory.memset<uint8_t>(memory[0], 0, RAM_SIZE);

			// 256 Kbytes ROM
			memory[1] = new uint8_t[ROM_SIZE];
			CMemory.memset<uint8_t>(memory[1], 0, ROM_SIZE);

			Opl_Adpcm_Reset();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_Adpcm_Delete()
		{
			memory[0] = null;
			memory[1] = null;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_Adpcm_Reset()
		{
			for (c_int i = 0; i < 0x20; i++)
				reg[i] = 0;

			play_Start = 0;
			status = Status.None;
			play_Addr = 0;
			start_Addr = 0;
			stop_Addr = 0;
			delta_Addr = 0;
			delta_N = 0;
			wave = memory[0];
			play_Addr_Mask = (reg[0x08] & R08_64K) != 0 ? (1U << 17) - 1 : (1U << 19) - 1;
			output[0] = output[1] = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public int16_t Opl_Adpcm_Calc()
		{
			if ((reg[0x07] & R07_SP_OFF) != 0)
				return 0;

			if (play_Start == 0)
				return 0;

			return (int16_t)Calc();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_Adpcm_WriteReg(uint32_t adr, uint32_t data)
		{
			adr &= 0x1f;
			data &= 0xff;

			switch (adr)
			{
				// START/REC/MEM DATA/REPEAT/SP-OFF/RESET
				case 0x07:
				{
					// On a real Y8950, PCM BSY follows the START bit as written, also with
					// RESET and after the end of a sample (same as openMSX)
					if ((data & R07_START) != 0)
						status |= Status.Pcm_Bsy;
					else
						status &= ~Status.Pcm_Bsy;

					if ((data & R07_RESET) != 0)
					{
						play_Start = 0;
						break;
					}

					if ((data & R07_START) != 0)
					{
						play_Start = 1;
						play_Addr = start_Addr & play_Addr_Mask;
						delta_Addr = 0;
						output[0] = 0;
						output[1] = 0;
						diff = DDEF;
					}
					else
						play_Start = 0;

					reg[0x07] = (uint8_t)data;
					break;
				}

				// CSM/KEY BOARD SPLIT/SAMPLE/DA AD/64K/ROM
				case 0x08:
				{
					reg[0x08] = (uint8_t)data;
					wave = (reg[0x08] & R08_ROM) != 0 ? memory[1] : memory[0];
					play_Addr_Mask = (reg[0x08] & R08_64K) != 0 ? (1U << 17) - 1 : (1U << 19) - 1;
					break;
				}

				// START ADDRESS (L)
				// START ADDRESS (H)
				case 0x09:
				case 0x0a:
				{
					reg[adr] = (uint8_t)data;
					start_Addr = Decode_Start_Address((uint8_t)(reg[0x08] & 3), reg[0x09], reg[0x0a]) << 1;
					break;
				}

				// STOP ADDRESS (L)
				// STOP ADDRESS (H)
				case 0x0b:
				case 0x0c:
				{
					reg[adr] = (uint8_t)data;
					stop_Addr = Decode_Stop_Address((uint8_t)(reg[0x08] & 3), reg[0x0b], reg[0x0c]) << 1;
					break;
				}

				// PRESCALE (L)
				case 0x0d:
				{
					reg[0x0d] = (uint8_t)data;
					break;
				}

				// PRESCALE (H)
				case 0x0e:
				{
					reg[0x0e] = (uint8_t)data;
					break;
				}

				// OPL_ADPCM-DATA
				case 0x0f:
				{
					reg[0x0f] = (uint8_t)data;

					if (((reg[0x07] & R07_REC) != 0) && ((reg[0x07] & R07_MEMORY_DATA) != 0))
					{
						wave[play_Addr >> 1] = (uint8_t)data;
						play_Addr = (play_Addr + 2) & play_Addr_Mask;

						if (play_Addr >= (stop_Addr & play_Addr_Mask))
						{
							;
						}
					}

					break;
				}

				// DELTA-N (L)
				// DELTA-N (H)
				case 0x10:
				case 0x11:
				{
					reg[adr] = (uint8_t)data;
					delta_N = (uint32_t)((reg[0x11] << 8) | reg[0x10]);
					break;
				}

				// ENVELOP CONTROL
				case 0x12:
				{
					reg[0x12] = (uint8_t)data;
					break;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_Adpcm_ResetStatus()
		{
			status = 0;
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Update OPL_ADPCM data stage (Register $0F)
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private c_int Update_Stage()
		{
			delta_Addr += delta_N;

			if ((delta_Addr & DELTA_ADDR_MAX) != 0)
			{
				delta_Addr &= DELTA_ADDR_MASK;
				play_Addr = (play_Addr + 1) & play_Addr_Mask;

				if (play_Addr == (stop_Addr & play_Addr_Mask))
				{
					if ((reg[0x07] & R07_REPEAT) != 0)
						play_Addr = start_Addr & play_Addr_Mask;
					else
					{
						play_Start = 0;
						status |= Status.Eos;
					}
				}
				else
					reg[0x0f] = wave[play_Addr >> 1];

				return 1;
			}

			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Update_Output(uint32_t val)
		{
			output[1] = output[0];

			if ((val & 8) != 0)
				output[0] -= (int32_t)((diff * (((val & 7) * 2) + 1)) >> 3);
			else
				output[0] += (int32_t)((diff * (((val & 7) * 2) + 1)) >> 3);

			output[0] = Math.Clamp(output[0], DECODE_MIN, DECODE_MAX);
			diff = Math.Clamp((diff * F[val & 7]) >> 6, DMIN, DMAX);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private uint32_t Calc()
		{
			uint32_t val;

			if ((play_Start != 0) && (Update_Stage() != 0))
			{
				if ((play_Addr & 1) != 0)
					val = (uint32_t)(reg[0x0f] & 0x0f);
				else
					val = (uint32_t)(reg[0x0f] >> 4);

				Update_Output(val);
			}

			return (uint32_t)(((output[0] + output[1]) * (reg[0x012] & 0xff)) >> 13);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private uint32_t Decode_Start_Address(uint8_t mode, uint8_t l, uint8_t h)
		{
			switch (mode)
			{
				case 0:
					return (uint32_t)(((h << 8) | l) << 2);

				default:
					return (uint32_t)(((h << 8) | l) << 5);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private uint32_t Decode_Stop_Address(uint8_t mode, uint8_t l, uint8_t h)
		{
			switch (mode)
			{
				case 0:
					return (uint32_t)((((h << 8) | l) << 2) | 3);

				default:
					return (uint32_t)((((h << 8) | l) << 5) | 31);
			}
		}
		#endregion
	}
}
