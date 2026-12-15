/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Kit.Utility;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Libs.Emu8950.Containers;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Libs.Emu8950
{
	/// <summary>
	/// 
	/// </summary>
	internal class Opl
	{
		// Phase increment counter
		private const c_int DP_BITS = 20;
		private const c_int DP_WIDTH = 1 << DP_BITS;
		private const c_int DP_BASE_BITS = DP_BITS - PG_BITS;

		// Dynamic range of envelope output
		private const c_float EG_STEP = 0.1875f;
		private const c_int EG_BITS = 9;
		private const c_int EG_MUTE = (1 << EG_BITS) - 1;
		private const c_int EG_MAX = 0x1f0;		// 93dB

		// Sine table
		private const c_int PG_BITS = 10;		// 2^10 = 1024 length sine table
		private const c_int PG_WIDTH = 1 << PG_BITS;

		// Pitch modulator
		private const c_int PM_PG_BITS = 3;
		private const c_int PM_PG_WIDTH = 1 << PM_PG_BITS;
		private const c_int PM_DP_BITS = 22;
		private const c_int PM_DP_WIDTH = 1 << PM_DP_BITS;

		// Mask
		private const c_int OPL_MASK_HH = 1 << 9;
		private const c_int OPL_MASK_CYM = 1 << 10;
		private const c_int OPL_MASK_TOM = 1 << 11;
		private const c_int OPL_MASK_SD = 1 << 12;
		private const c_int OPL_MASK_BD = 1 << 13;
		private const c_int OPL_MASK_ADPCM = 1 << 14;
		private const c_int OPL_MASK_RHYTHM = OPL_MASK_HH | OPL_MASK_CYM | OPL_MASK_TOM | OPL_MASK_SD | OPL_MASK_BD;

		private const c_int SLOT_BD1 = 12;
		private const c_int SLOT_BD2 = 13;
		private const c_int SLOT_HH = 14;
		private const c_int SLOT_SD = 15;
		private const c_int SLOT_TOM = 16;
		private const c_int SLOT_CYM = 17;

		// Number of phases between two input samples. must be a power of 2
		private const c_int Sinc_Reso_Bits = 8;

		private delegate void Timer_Func(object user);

		private Opl_Adpcm adpcm;
		private uint32_t clk;
		private uint32_t rate;

		private Opl_Type chip_Type;

		private uint32_t adr;

		private uint8_t csm_Mode;
		private uint8_t csm_Key_Count;
		private uint8_t noteSel;

		// In units of 1/(clk * rate) sec, so that all steps are integers
		private uint32_t inp_Step;
		private uint32_t out_Step;
		private uint32_t out_Time;

		// inp_recip = ceil(2^inp_shift / inp_step), to get the rate converter phase without division
		private uint32_t inp_Recip;
		private uint32_t inp_Shift;

		private readonly uint8_t[] reg = new uint8_t[0x100];
		private uint8_t test_Flag;
		private uint32_t slot_Key_Status;
		private uint8_t rhythm_Mode;

		private uint32_t eg_Counter;

		private uint32_t pm_Phase;
		private uint32_t pm_DPhase;

		private int32_t am_Phase;
		private uint8_t lfo_Am;

		private uint32_t noise;
		private uint8_t short_Noise;

		private readonly Opl_Slot[] slot = ArrayHelper.InitializeArray<Opl_Slot>(18);
		private readonly uint8_t[] ch_Alg = new uint8_t[9];		// Alg for each channels

		private readonly uint8_t[] pan = new uint8_t[16];
		private readonly int32_t[][] pan_Fine = ArrayHelper.Initialize2Arrays<int32_t>(16, 2);	// 4.12 fixed point

		private uint32_t mask;
		private uint8_t am_Mode;
		private uint8_t pm_Mode;

		// Channel output
		// 0..8:tone 9:bd 10:hh 11:sd 12:tom 13:cym 14:adpcm
		private readonly int16_t[] ch_Out = new int16_t[15];
		private readonly int16_t[] mix_Out = new int16_t[2];

		private Opl_RateConv conv;

		private uint32_t timer1_Counter;	// 80us counter
		private uint32_t timer2_Counter;	// 320us counter
		private object timer1_User_Data;
		private object timer2_User_Data;
		private Timer_Func timer1_Func;
		private Timer_Func timer2_Func;
		private uint8_t status;

		private static uint8_t table_Initialized = 0;

		private static uint16_t[][] wave_Table_Map;
		private static uint16_t[][] tll_Table;
		private static int32_t[][][] rks_Table;

		private static readonly int32_t[] stbl =
		[
			0,  2,  4,  1,  3,  5,  -1, -1, 6,  8,  10, 7,  9,  11, -1, -1,
			12, 14, 16, 13, 15, 17, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1
		];

		#region External interfaces
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public Opl(uint32_t clk, uint32_t rate)
		{
			if (table_Initialized == 0)
				InitializeTables();

			adpcm = null;
			this.clk = clk;
			this.rate = rate;
			mask = 0;
			conv = null;
			mix_Out[0] = 0;
			mix_Out[1] = 0;
			timer1_Func = null;
			timer1_User_Data = null;
			timer2_Func = null;
			timer2_User_Data = null;

			Opl_Reset();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_Delete()
		{
			if (conv != null)
			{
				conv.Opl_RateConv_Delete();
				conv = null;
			}

			if (adpcm != null)
			{
				adpcm.Opl_Adpcm_Delete();
				adpcm = null;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_Reset()
		{
			adr = 0;

			csm_Mode = 0;
			csm_Key_Count = 0;
			noteSel = 0;

			status = 0;
			timer1_Counter = 0;
			timer2_Counter = 0;

			pm_Phase = 0;
			am_Phase = 0;

			noise = 1;
			short_Noise = 0;
			mask = 0;

			test_Flag = 0;
			lfo_Am = 0;

			rhythm_Mode = 0;
			slot_Key_Status = 0;
			eg_Counter = 0;

			mix_Out[0] = 0;
			mix_Out[1] = 0;

			Reset_Rate_Conversion_Params();

			for (c_int i = 0; i < 18; i++)
				Reset_Slot(slot[i], i);

			for (c_int i = 0; i < 9; i++)
				ch_Alg[i] = 0;

			for (c_int i = 0; i < 0x100; i++)
				reg[i] = 0;

			reg[0x04] = 0x18;	// MASK_EOS | MASK_BUF_RDY

			pm_DPhase = PM_DP_WIDTH / (1024 * 8);

			for (c_int i = 0; i < 15; i++)
			{
				pan[i] = 3;
				pan_Fine[i][1] = pan_Fine[i][0] = 4096;
			}

			for (c_int i = 0; i < 15; i++)
				ch_Out[i] = 0;

			Refresh_Adpcm_Object();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_SetChipType(uint8_t type)
		{
			if (type < (uint8_t)Opl_Type.Max)
			{
				chip_Type = (Opl_Type)type;
				Refresh_Adpcm_Object();
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_WriteIO(uint32_t adr, uint8_t val)
		{
			if ((adr & 1) != 0)
				Opl_WriteReg(this.adr, val);
			else
				this.adr = val;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public int16_t Opl_Calc()
		{
			while (out_Step > out_Time)
			{
				out_Time += inp_Step;

				Update_Output();
				Mix_Output();
			}

			out_Time -= out_Step;

			if (conv != null)
				mix_Out[0] = conv.RateConv_Get(0, Get_Conv_Phase());

			return mix_Out[0];
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Opl_WriteReg(uint32_t reg, uint8_t data)
		{
			reg = reg & 0xff;

			if ((reg == 0x04) && ((data & 0x80) != 0))
			{
				// IRQ RESET
				status = 0;
				this.reg[0x04] &= 0x7f;

				if (adpcm != null)
					adpcm.Opl_Adpcm_ResetStatus();

				return;
			}

			this.reg[reg] = data;

			if (reg == 0x01)
				test_Flag = data;
			else if (reg == 0x04)
			{
				if ((data & 0x01) != 0)
					Latch_Timer1();

				if ((data & 0x02) != 0)
					Latch_Timer2();
			}
			else if ((0x07 <= reg) && (reg <= 0x12))
			{
				if (reg == 0x08)
				{
					csm_Mode = (uint8_t)((data >> 7) & 1);
					noteSel = (uint8_t)((data >> 6) & 1);
				}

				if ((adpcm != null) && (chip_Type == Opl_Type.Y8950))
					adpcm.Opl_Adpcm_WriteReg(reg, data);
			}
			else if ((0x20 <= reg) && (reg < 0x40))
			{
				int32_t s = stbl[reg - 0x20];

				if (s >= 0)
				{
					slot[s].Patch.Am = (uint8_t)((data >> 7) & 1);
					slot[s].Patch.Pm = (uint8_t)((data >> 6) & 1);
					slot[s].Patch.Eg = (uint8_t)((data >> 5) & 1);
					slot[s].Patch.Kr = (uint8_t)((data >> 4) & 1);
					slot[s].Patch.Ml = (uint8_t)(data & 15);

					Request_Update(slot[s], Slot_Update_Flag.Update_All);
				}
			}
			else if ((0x40 <= reg) && (reg < 0x60))
			{
				int32_t s = stbl[reg - 0x40];

				if (s >= 0)
				{
					slot[s].Patch.Kl = (uint8_t)((data >> 6) & 3);
					slot[s].Patch.Tl = (uint8_t)(data & 63);

					Request_Update(slot[s], Slot_Update_Flag.Update_All);
				}
			}
			else if ((0x60 <= reg) && (reg < 0x80))
			{
				int32_t s = stbl[reg - 0x60];

				if (s >= 0)
				{
					slot[s].Patch.Ar = (uint8_t)((data >> 4) & 15);
					slot[s].Patch.Dr = (uint8_t)(data & 15);

					Request_Update(slot[s], Slot_Update_Flag.Update_EG);
				}
			}
			else if ((0x80 <= reg) && (reg < 0xa0))
			{
				int32_t s = stbl[reg - 0x80];

				if (s >= 0)
				{
					slot[s].Patch.Sl = (uint8_t)((data >> 4) & 15);
					slot[s].Patch.Rr = (uint8_t)(data & 15);

					Request_Update(slot[s], Slot_Update_Flag.Update_EG);
				}
			}
			else if ((0xa0 <= reg) && (reg < 0xa9))
			{
				int32_t c = (int32_t)(reg - 0xa0);
				Set_FNumber(c, data + ((this.reg[reg + 0x10] & 3) << 8));
			}
			else if ((0xb0 <= reg) && (reg < 0xb9))
			{
				int32_t c = (int32_t)(reg - 0xb0);
				Set_FNumber(c, ((data & 3) << 8) + this.reg[reg - 0x10]);
				Set_Block(c, (data >> 2) & 7);
				Update_Key_Status();
			}
			else if ((0xc0 <= reg) && (reg < 0xc9))
			{
				int32_t c = (int32_t)(reg - 0xc0);
				slot[c * 2].Patch.Fb = (uint8_t)((data >> 1) & 7);
				ch_Alg[c] = (uint8_t)(data & 1);
			}
			else if (reg == 0xbd)
			{
				Update_Rhythm_Mode();
				Update_Key_Status();

				am_Mode = (uint8_t)((data >> 7) & 1);
				pm_Mode = (uint8_t)((data >> 6) & 1);
			}
			else if ((0xe0 <= reg) && (reg < 0x100))
			{
				if ((chip_Type == Opl_Type.YM3812) && ((this.reg[0x01] & 0x20) != 0))
				{
					int32_t s = stbl[reg - 0xe0];

					if (s >= 0)
					{
						slot[s].Patch.Ws = (uint8_t)(data & 3);
						Request_Update(slot[s], Slot_Update_Flag.Update_WS);
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public uint8_t Opl_ReadIO()
		{
			return reg[adr];
		}
		#endregion

		#region Create tables
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private static void MakeSinTable()
		{
			wave_Table_Map = ArrayHelper.Initialize2Arrays<uint16_t>(4, PG_WIDTH);

			for (c_int x = 0; x < PG_WIDTH; x++)
			{
				if (x < (PG_WIDTH / 4))
					wave_Table_Map[0][x] = Tables.LogSin_Table[x];
				else if (x < (PG_WIDTH / 2))
					wave_Table_Map[0][x] = Tables.LogSin_Table[(PG_WIDTH / 2) - x - 1];
				else
					wave_Table_Map[0][x] = (uint16_t)(0x8000 | wave_Table_Map[0][PG_WIDTH - x - 1]);
			}

			for (c_int x = 0; x < PG_WIDTH; x++)
			{
				if (x < (PG_WIDTH / 2))
					wave_Table_Map[1][x] = wave_Table_Map[0][x];
				else
					wave_Table_Map[1][x] = 0xfff;
			}

			for (c_int x = 0; x < PG_WIDTH; x++)
			{
				if (x < (PG_WIDTH / 2))
					wave_Table_Map[2][x] = wave_Table_Map[0][x];
				else
					wave_Table_Map[2][x] = wave_Table_Map[0][x - (PG_WIDTH / 2)];
			}

			for (c_int x = 0; x < PG_WIDTH; x++)
			{
				if (x < (PG_WIDTH / 4))
					wave_Table_Map[3][x] = wave_Table_Map[0][x];
				else if (x < (PG_WIDTH / 2))
					wave_Table_Map[3][x] = 0xfff;
				else if (x < (PG_WIDTH * 3 / 4))
					wave_Table_Map[3][x] = wave_Table_Map[0][x - (PG_WIDTH / 2)];
				else
					wave_Table_Map[3][x] = 0xfff;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private static void MakeTllTable()
		{
			tll_Table = ArrayHelper.Initialize2Arrays<uint16_t>(8 * 16, 4);

			for (int32_t fnum = 0; fnum < 16; fnum++)
			{
				for (int32_t block = 0; block < 8; block++)
				{
					for (int32_t kl = 0; kl < 4; kl++)
					{
						int32_t kx = ((kl & 1) << 1) | ((kl >> 1) & 1);

						if (kl == 0)
							tll_Table[(block << 4) | fnum][kl] = 0;
						else
						{
							int32_t tmp = (int32_t)(Tables.kl_Table[fnum] - (Tables.dB2(3.000) * (7 - block)));

							if (tmp <= 0)
								tll_Table[(block << 4) | fnum][kl] = 0;
							else
								tll_Table[(block << 4) | fnum][kl] = (uint16_t)((tmp >> (3 - kx)) / EG_STEP);
						}
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private static void MakeRksTable()
		{
			rks_Table = ArrayHelper.Initialize3Arrays<int32_t>(2, 32, 2);

			for (c_int fnum8 = 0; fnum8 < 2; fnum8++)
			{
				for (c_int fnum9 = 0; fnum9 < 2; fnum9++)
				{
					for (c_int blk = 0; blk < 8; blk++)
					{
						c_int blk_fnum98 = (blk << 2) | (fnum9 << 1) | fnum8;

						rks_Table[0][blk_fnum98][1] = (blk << 1) + fnum9;
						rks_Table[0][blk_fnum98][0] = blk >> 1;
						rks_Table[1][blk_fnum98][1] = (blk << 1) + (fnum9 & fnum8);
						rks_Table[1][blk_fnum98][0] = blk >> 1;
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private static void InitializeTables()
		{
			MakeTllTable();
			MakeRksTable();
			MakeSinTable();

			table_Initialized = 1;
		}
		#endregion

		#region Synthesizing
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Opl_Slot Car(c_int x)
		{
			return slot[(x << 1) | 1];
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Opl_Slot Mod(c_int x)
		{
			return slot[x << 1];
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private uint8_t Bit<T>(T s, c_int b) where T : INumber<T>, IShiftOperators<T, c_int, T>, IBitwiseOperators<T, T, T>
		{
			return uint8_t.CreateTruncating((s >> b) & T.One);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private c_int Get_Parameter_Rate(Opl_Slot slot)
		{
			switch (slot.Eg_State)
			{
				case Eg_State.Attack:
					return slot.Patch.Ar;

				case Eg_State.Decay:
					return slot.Patch.Dr;

				case Eg_State.Sustain:
					return slot.Patch.Eg != 0 ? 0 : slot.Patch.Rr;

				case Eg_State.Release:
					return slot.Patch.Rr;

				default:
					return 0;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Request_Update(Opl_Slot slot, Slot_Update_Flag flag)
		{
			slot.Update_Requests |= flag;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Commit_Slot_Update(Opl_Slot slot, uint8_t noteSel)
		{
			if ((slot.Update_Requests & Slot_Update_Flag.Update_WS) != 0)
				slot.Wave_Table = wave_Table_Map[slot.Patch.Ws & 3];

			if ((slot.Update_Requests & Slot_Update_Flag.Update_TLL) != 0)
				slot.Tll = (uint16_t)(tll_Table[slot.Blk_FNum >> 6][slot.Patch.Kl] + TL2EG(slot.Patch.Tl));

			if ((slot.Update_Requests & Slot_Update_Flag.Update_RKS) != 0)
				slot.Rks = (uint8_t)rks_Table[noteSel][slot.Blk_FNum >> 8][slot.Patch.Kr];

			if ((slot.Update_Requests & (Slot_Update_Flag.Update_RKS | Slot_Update_Flag.Update_EG)) != 0)
			{
				c_int p_Rate = Get_Parameter_Rate(slot);

				if (p_Rate == 0)
				{
					slot.Eg_Shift = 0;
					slot.Eg_Rate_H = 0;
					slot.Eg_Rate_L = 0;
				}
				else
				{
					slot.Eg_Rate_H = (uint8_t)Math.Min(15, p_Rate + (slot.Rks >> 2));
					slot.Eg_Rate_L = (uint8_t)(slot.Rks & 3);

					if (slot.Eg_State == Eg_State.Attack)
						slot.Eg_Shift = (0 < slot.Eg_Rate_H) && (slot.Eg_Rate_H < 12) ? (12U - slot.Eg_Rate_H) : 0U;
					else
						slot.Eg_Shift = slot.Eg_Rate_H < 12 ? (12U - slot.Eg_Rate_H) : 0U;
				}
			}

			slot.Update_Requests = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Reset_Slot(Opl_Slot slot, c_int number)
		{
			slot.Patch = new Opl_Patch();
			slot.Number = (uint8_t)number;
			slot.Type = (uint8_t)(number % 2);
			slot.Pg_Keep = 0;
			slot.Wave_Table = wave_Table_Map[0];
			slot.Pg_Phase = 0;
			slot.Output[0] = 0;
			slot.Output[1] = 0;
			slot.Eg_State = Eg_State.Release;
			slot.Eg_Shift = 0;
			slot.Rks = 0;
			slot.Tll = 0;
			slot.Blk_FNum = 0;
			slot.Blk = 0;
			slot.FNum = 0;
			slot.Pg_Out = 0;
			slot.Eg_Rate_H = 0;
			slot.Eg_Rate_L = 0;
			slot.Eg_Out = EG_MUTE;
			slot.Update_Requests = Slot_Update_Flag.None;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SlotOn(c_int i)
		{
			Opl_Slot slot = this.slot[i];

			slot.Rks = (uint8_t)rks_Table[noteSel][slot.Blk_FNum >> 8][slot.Patch.Kr];

			if (Math.Min(15, slot.Patch.Ar + (slot.Rks >> 2)) == 15)
			{
				slot.Eg_State = Eg_State.Decay;
				slot.Eg_Out = 0;
			}
			else
				slot.Eg_State = Eg_State.Attack;

			if (slot.Pg_Keep == 0)
				slot.Pg_Phase = 0;

			Request_Update(slot, Slot_Update_Flag.Update_EG);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SlotOff(c_int i)
		{
			Opl_Slot slot = this.slot[i];

			slot.Eg_State = Eg_State.Release;
			Request_Update(slot, Slot_Update_Flag.Update_EG);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Update_Key_Status()
		{
			uint8_t r14 = reg[0xbd];
			uint8_t rhythm_Mode = Bit(r14, 5);
			uint32_t new_Slot_Key_Status = 0;

			if ((csm_Mode != 0) && (csm_Key_Count != 0))
				new_Slot_Key_Status = 0x3ffff;

			for (c_int ch = 0; ch < 9; ch++)
			{
				if ((reg[0xb0 + ch] & 0x20) != 0)
					new_Slot_Key_Status |= 3U << (ch * 2);
			}

			if (rhythm_Mode != 0)
			{
				if ((r14 & 0x10) != 0)
					new_Slot_Key_Status |= 3U << SLOT_BD1;

				if ((r14 & 0x01) != 0)
					new_Slot_Key_Status |= 1U << SLOT_HH;

				if ((r14 & 0x08) != 0)
					new_Slot_Key_Status |= 1U << SLOT_SD;

				if ((r14 & 0x04) != 0)
					new_Slot_Key_Status |= 1U << SLOT_TOM;

				if ((r14 & 0x02) != 0)
					new_Slot_Key_Status |= 1U << SLOT_CYM;
			}

			uint32_t updated_Status = slot_Key_Status ^ new_Slot_Key_Status;

			if (updated_Status != 0)
			{
				for (c_int i = 0; i < 18; i++)
				{
					if (Bit(updated_Status, i) != 0)
					{
						if (Bit(new_Slot_Key_Status, i) != 0)
							SlotOn(i);
						else
							SlotOff(i);
					}
				}
			}

			slot_Key_Status = new_Slot_Key_Status;
		}



		/********************************************************************/
		/// <summary>
		/// Set f-Nnmber ( fnum : 10bit )
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Set_FNumber(c_int ch, c_int fNum)
		{
			Opl_Slot car = Car(ch);
			Opl_Slot mod = Mod(ch);

			car.FNum = (uint16_t)fNum;
			car.Blk_FNum = (uint16_t)((car.Blk_FNum & 0x1c00) | (fNum & 0x3ff));

			mod.FNum = (uint16_t)fNum;
			mod.Blk_FNum = (uint16_t)((mod.Blk_FNum & 0x1c00) | (fNum & 0x3ff));

			Request_Update(car, Slot_Update_Flag.Update_EG | Slot_Update_Flag.Update_RKS | Slot_Update_Flag.Update_TLL);
			Request_Update(mod, Slot_Update_Flag.Update_EG | Slot_Update_Flag.Update_RKS | Slot_Update_Flag.Update_TLL);
		}



		/********************************************************************/
		/// <summary>
		/// Set block data (blk : 3bit )
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Set_Block(c_int ch, c_int blk)
		{
			Opl_Slot car = Car(ch);
			Opl_Slot mod = Mod(ch);

			car.Blk = (uint8_t)blk;
			car.Blk_FNum = (uint16_t)(((blk & 7) << 10) | (car.Blk_FNum & 0x3ff));

			mod.Blk = (uint8_t)blk;
			mod.Blk_FNum = (uint16_t)(((blk & 7) << 10) | (mod.Blk_FNum & 0x3ff));

			Request_Update(car, Slot_Update_Flag.Update_EG | Slot_Update_Flag.Update_RKS | Slot_Update_Flag.Update_TLL);
			Request_Update(mod, Slot_Update_Flag.Update_EG | Slot_Update_Flag.Update_RKS | Slot_Update_Flag.Update_TLL);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Update_Rhythm_Mode()
		{
			uint8_t new_Rhythm_Mode = (uint8_t)((reg[0xbd] >> 5) & 1);

			if (rhythm_Mode != new_Rhythm_Mode)
			{
				if (new_Rhythm_Mode != 0)
				{
					slot[SLOT_HH].Type = 3;
					slot[SLOT_HH].Pg_Keep = 1;
					slot[SLOT_SD].Type = 3;
					slot[SLOT_TOM].Type = 3;
					slot[SLOT_CYM].Type = 3;
					slot[SLOT_CYM].Pg_Keep = 1;
				}
				else
				{
					slot[SLOT_HH].Type = 0;
					slot[SLOT_HH].Pg_Keep = 0;
					slot[SLOT_SD].Type = 1;
					slot[SLOT_TOM].Type = 0;
					slot[SLOT_CYM].Type = 1;
					slot[SLOT_CYM].Pg_Keep = 0;
				}
			}

			rhythm_Mode = new_Rhythm_Mode;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Update_AmPm()
		{
			uint32_t pm_Inc = (test_Flag & 8) != 0 ? pm_DPhase << 10 : pm_DPhase;
			uint32_t am_Inc = (test_Flag & 8) != 0 ? 64U : 1U;

			if ((test_Flag & 2) != 0)
			{
				pm_Phase = 0;
				am_Phase = 0;
			}
			else
			{
				pm_Phase = (pm_Phase + pm_Inc) & (PM_DP_WIDTH - 1);
				am_Phase = (int32_t)(am_Phase + am_Inc);
			}

			lfo_Am = (uint8_t)(Tables.Am_Table[(size_t)(am_Phase >> 6) % (size_t)Tables.Am_Table.Length] >> (am_Mode != 0 ? 0 : 2));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Update_Noise(c_int cycle)
		{
			for (c_int i = 0; i < cycle; i++)
			{
				if ((noise & 1) != 0)
					noise ^= 0x800200;

				noise >>= 1;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Update_Short_Noise()
		{
			uint32_t pg_hh = slot[SLOT_HH].Pg_Out;
			uint32_t pg_cym = slot[SLOT_CYM].Pg_Out;

			uint8_t h_Bit2 = Bit(pg_hh, PG_BITS - 8);
			uint8_t h_Bit7 = Bit(pg_hh, PG_BITS - 3);
			uint8_t h_Bit3 = Bit(pg_hh, PG_BITS - 7);

			uint8_t c_Bit3 = Bit(pg_cym, PG_BITS - 7);
			uint8_t c_Bit5 = Bit(pg_cym, PG_BITS - 5);

			short_Noise = (uint8_t)((h_Bit2 ^ h_Bit7) | (h_Bit3 ^ c_Bit5) | (c_Bit3 ^ c_Bit5));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Calc_Phase(Opl_Slot slot, int32_t pm_Phase, uint8_t pm_Mode, uint8_t reset)
		{
			int8_t pm = 0;

			if (slot.Patch.Pm != 0)
			{
				pm = Tables.Pm_Table[(slot.FNum >> 7) & 7][pm_Phase >> (PM_DP_BITS - PM_PG_BITS)];
				pm >>= (pm_Mode != 0 ? 0 : 1);
			}

			if (reset != 0)
				slot.Pg_Phase = 0;

			slot.Pg_Phase += (uint32_t)(((((slot.FNum & 0x3ff) + pm) * Tables.Ml_Table[slot.Patch.Ml]) << slot.Blk) >> 1);
			slot.Pg_Phase &= (DP_WIDTH - 1);
			slot.Pg_Out = slot.Pg_Phase >> DP_BASE_BITS;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private uint8_t Lookup_Attack_Step(Opl_Slot slot, uint32_t counter)
		{
			c_int index = (c_int)(counter >> (int)slot.Eg_Shift) & 7;

			switch (slot.Eg_Rate_H)
			{
				case 13:
					return Tables.Eg_Step_Tables_Fast[slot.Eg_Rate_L][index];

				case 14:
					return (uint8_t)(Tables.Eg_Step_Tables_Fast[slot.Eg_Rate_L][index] << 1);

				case 0:
				case 15:
					return 0;

				default:
					return Tables.Eg_Step_Tables[slot.Eg_Rate_L][index];
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private uint8_t Lookup_Decay_Step(Opl_Slot slot, uint32_t counter)
		{
			c_int index = (c_int)(counter >> (int)slot.Eg_Shift) & 7;

			switch (slot.Eg_Rate_H)
			{
				case 0:
					return 0;

				case 13:
					return Tables.Eg_Step_Tables_Fast[slot.Eg_Rate_L][index];

				case 14:
					return (uint8_t)(Tables.Eg_Step_Tables_Fast[slot.Eg_Rate_L][index] << 1);

				case 15:
					return 4;

				default:
					return Tables.Eg_Step_Tables[slot.Eg_Rate_L][index];
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Calc_Envelope(Opl_Slot slot, uint16_t eg_Counter, uint8_t test)
		{
			uint16_t mask = (uint16_t)((1 << (int)slot.Eg_Shift) - 1);

			if (slot.Eg_State == Eg_State.Attack)
			{
				if ((0 < slot.Eg_Out) && (slot.Eg_Rate_H > 0) && ((eg_Counter & mask) == 0))
				{
					uint8_t s = Lookup_Attack_Step(slot, eg_Counter);
					slot.Eg_Out += (int16_t)((~slot.Eg_Out * s) >> 3);
				}
			}
			else
			{
				if ((slot.Eg_Rate_H > 0) && ((eg_Counter & mask) == 0))
					slot.Eg_Out = (int16_t)Math.Min(EG_MUTE, slot.Eg_Out + Lookup_Decay_Step(slot, eg_Counter));
			}

			switch (slot.Eg_State)
			{
				case Eg_State.Attack:
				{
					if (slot.Eg_Out == 0)
					{
						slot.Eg_State = Eg_State.Decay;
						Request_Update(slot, Slot_Update_Flag.Update_EG);
					}

					break;
				}

				case Eg_State.Decay:
				{
					if ((slot.Patch.Sl != 15) && ((slot.Eg_Out >> 4) == slot.Patch.Sl))
					{
						slot.Eg_State = Eg_State.Sustain;
						Request_Update(slot, Slot_Update_Flag.Update_EG);
					}

					break;
				}
			}

			if (test != 0)
				slot.Eg_Out = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Update_Slots()
		{
			eg_Counter++;

			for (c_int i = 0; i < 18; i++)
			{
				Opl_Slot slot = this.slot[i];

				if (slot.Update_Requests != Slot_Update_Flag.None)
					Commit_Slot_Update(slot, noteSel);

				Calc_Envelope(slot, (uint16_t)eg_Counter, (uint8_t)(test_Flag & 1));
				Calc_Phase(slot, (int32_t)pm_Phase, pm_Mode, (uint8_t)(test_Flag & 4));
			}
		}



		/********************************************************************/
		/// <summary>
		/// input: 0..8191 output: -4095..4095
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Lookup_Exp_Table(uint16_t i)
		{
			// From Andete's expressoin
			int16_t t = (int16_t)(Tables.Exp_Table[(i & 0xff) ^ 0xff] + 1024);
			int16_t res = (int16_t)(t >> ((i & 0x7f00) >> 8));

			return (int16_t)((((i & 0x8000) != 0) ? ~res : res) << 1);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t To_Linear(uint16_t h, Opl_Slot slot, int16_t am)
		{
			if (slot.Eg_Out >= EG_MAX)
				return 0;

			uint16_t att = (uint16_t)(Math.Min(EG_MUTE, slot.Eg_Out + slot.Tll + am) << 3);

			return Lookup_Exp_Table((uint16_t)(h + att));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Calc_Slot_Car(c_int ch, int16_t fm)
		{
			Opl_Slot slot = Car(ch);

			uint8_t am = (uint8_t)(slot.Patch.Am != 0 ? lfo_Am : 0);

			slot.Output[1] = slot.Output[0];
			slot.Output[0] = To_Linear(slot.Wave_Table[(slot.Pg_Out + (2 * (fm >> 1))) & (PG_WIDTH - 1)], slot, am);

			return (int16_t)slot.Output[0];
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Calc_Slot_Mod(c_int ch)
		{
			Opl_Slot slot = Mod(ch);

			int16_t fm = (int16_t)(slot.Patch.Fb > 0 ? (slot.Output[1] + slot.Output[0]) >> (9 - slot.Patch.Fb) : 0);
			uint8_t am = (uint8_t)(slot.Patch.Am != 0 ? lfo_Am : 0);

			slot.Output[1] = slot.Output[0];
			slot.Output[0] = To_Linear(slot.Wave_Table[(slot.Pg_Out + fm) & (PG_WIDTH - 1)], slot, am);

			return (int16_t)slot.Output[0];
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Calc_Slot_Tom()
		{
			Opl_Slot slot = this.slot[SLOT_TOM];

			return To_Linear(slot.Wave_Table[slot.Pg_Out], slot, 0);
		}



		/********************************************************************/
		/// <summary>
		/// Specify phase offset directly based on 10-bit (1024-length) sine
		/// table
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private uint32_t _Pd(c_int phase)
		{
#pragma warning disable CS0162 // Unreachable code detected
			return (uint32_t)((PG_BITS < 10) ? (phase >> (10 - PG_BITS)) : (phase << (PG_BITS - 10)));
#pragma warning restore CS0162 // Unreachable code detected
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Calc_Slot_Snare()
		{
			Opl_Slot slot = this.slot[SLOT_SD];

			uint32_t phase;

			if (Bit(this.slot[SLOT_HH].Pg_Out, PG_BITS - 2) != 0)
				phase = (noise & 1) != 0 ? _Pd(0x300) : _Pd(0x200);
			else
				phase = (noise & 1) != 0 ? _Pd(0x0) : _Pd(0x100);

			return To_Linear(slot.Wave_Table[phase], slot, 0);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Calc_Slot_Cym()
		{
			Opl_Slot slot = this.slot[SLOT_CYM];

			uint32_t phase = short_Noise != 0 ? _Pd(0x300) : _Pd(0x100);

			return To_Linear(slot.Wave_Table[phase], slot, 0);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Calc_Slot_Hat()
		{
			Opl_Slot slot = this.slot[SLOT_HH];

			uint32_t phase;

			if (short_Noise != 0)
				phase = (noise & 1) != 0 ? _Pd(0x2d0) : _Pd(0x234);
			else
				phase = (noise & 1) != 0 ? _Pd(0x34) : _Pd(0xd0);

			return To_Linear(slot.Wave_Table[phase], slot, 0);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t _Mo(int16_t x)
		{
			return (int16_t)(-x >> 1);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t _Ro(int16_t x)
		{
			return x;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int16_t Calc_Fm(c_int ch)
		{
			if (ch_Alg[ch] != 0)
				return (int16_t)(Calc_Slot_Car(ch, 0) + Calc_Slot_Mod(ch));

			return Calc_Slot_Car(ch, Calc_Slot_Mod(ch));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Latch_Timer1()
		{
			timer1_Counter = (uint32_t)(reg[0x02] << 2);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Latch_Timer2()
		{
			timer2_Counter = (uint32_t)(reg[0x03] << 4);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Csm_Key_On()
		{
			csm_Key_Count = 1;
			Update_Key_Status();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Csm_Key_Off()
		{
			csm_Key_Count = 0;
			Update_Key_Status();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Update_Timer()
		{
			if ((csm_Mode != 0) && (0 < csm_Key_Count))
				Csm_Key_Off();

			if ((reg[0x04] & 0x01) != 0)
			{
				timer1_Counter++;

				if ((timer1_Counter >> 10) != 0)
				{
					status |= 0x40;		// timer1 overflow

					if (csm_Mode != 0)
						Csm_Key_On();

					if (timer1_Func != null)
						timer1_Func(timer1_User_Data);

					Latch_Timer1();
				}
			}

			if ((reg[0x04] & 0x02) != 0)
			{
				timer2_Counter++;

				if ((timer2_Counter >> 12) != 0)
				{
					status |= 0x20;		// timer2 overflow

					if (timer2_Func != null)
						timer2_Func(timer2_User_Data);

					Latch_Timer2();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Update_Output()
		{
			Update_Timer();
			Update_AmPm();
			Update_Short_Noise();
			Update_Slots();

			int16_t[] @out = ch_Out;

			// CH1-6
			for (c_int i = 0; i < 6; i++)
			{
				if ((mask & Opl_Mask_Ch(i)) == 0)
					@out[i] = _Mo(Calc_Fm(i));
			}

			// CH7
			if (rhythm_Mode == 0)
			{
				if ((mask & Opl_Mask_Ch(6)) == 0)
					@out[6] = _Mo(Calc_Fm(6));
			}
			else
			{
				if ((mask & OPL_MASK_BD) == 0)
				{
					if (ch_Alg[6] != 0)
					{
						// CON=1: BD is the carrier alone. The modulator keeps running but is not mixed in
						Calc_Slot_Mod(6);
						@out[9] = _Ro(Calc_Slot_Car(6, 0));
					}
					else
						@out[9] = _Ro(Calc_Fm(6));
				}
			}

			Update_Noise(14);

			// CH8
			if (rhythm_Mode == 0)
			{
				if ((mask & Opl_Mask_Ch(7)) == 0)
					@out[7] = _Mo(Calc_Fm(7));
			}
			else
			{
				if ((mask & OPL_MASK_HH) == 0)
					@out[10] = _Ro(Calc_Slot_Hat());

				if ((mask & OPL_MASK_SD) == 0)
					@out[11] = _Ro(Calc_Slot_Snare());
			}

			Update_Noise(2);

			// CH9
			if (rhythm_Mode == 0)
			{
				if ((mask & Opl_Mask_Ch(8)) == 0)
					@out[8] = _Mo(Calc_Fm(8));
			}
			else
			{
				if ((mask & OPL_MASK_TOM) == 0)
					@out[12] = _Ro(Calc_Slot_Tom());

				if ((mask & OPL_MASK_CYM) == 0)
					@out[13] = _Ro(Calc_Slot_Cym());
			}

			Update_Noise(2);

			// ADPCM
			if ((adpcm != null) && ((mask & OPL_MASK_ADPCM) == 0))
				@out[14] = adpcm.Opl_Adpcm_Calc();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Mix_Output()
		{
			int16_t @out = 0;

			for (c_int i = 0; i < 15; i++)
				@out += ch_Out[i];

			if (conv != null)
				conv.Opl_RateConv_PutData(0, @out);
			else
				mix_Out[0] = @out;
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private c_int TL2EG(uint8_t tl)
		{
			return tl << 2;
		}



		/********************************************************************/
		/// <summary>
		/// Output phase of the rate converter:
		/// round(dn * SINC_RESO), where dn = (inp_step - out_time) / inp_step
		/// (or 0 if out_time is 0) is the position of the output sample
		/// between the last two input samples.
		/// It is derived from out_time every time, so that it never drifts
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private uint32_t Get_Conv_Phase()
		{
			uint32_t d = out_Time != 0 ? inp_Step - out_Time : 0;

			// dn in 0.32 fixed point
			uint32_t dn = (uint32_t)(((uint64_t)d * inp_Recip) >> (int)(inp_Shift - 32));

			return (uint32_t)(((uint64_t)dn + (1U << (31 - Sinc_Reso_Bits))) >> (32 - Sinc_Reso_Bits));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private c_int Opl_Mask_Ch(c_int x)
		{
			return 1 << x;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Reset_Rate_Conversion_Params()
		{
			c_double f_Out = rate;
			c_double f_Inp = clk / 72.0;

			out_Time = 0;
			out_Step = clk;
			inp_Step = rate * 72;

			// The largest inp_shift such that inp_recip fits in 32 bits
			inp_Shift = 32;

			while ((((uint64_t)1U << (int)(inp_Shift + 1)) - 1) / inp_Step < 0xffffffff)
				inp_Shift++;

			inp_Recip = (uint32_t)((((uint64_t)1 << (int)inp_Shift) - 1) / inp_Step) + 1;

			if (conv != null)
			{
				conv.Opl_RateConv_Delete();
				conv = null;
			}

			if ((CMath.floor(f_Inp) != f_Out) && (CMath.floor(f_Inp + 0.5) != f_Out))
				conv = new Opl_RateConv(f_Inp, f_Out, 2);

			if (conv != null)
				conv.Opl_RateConv_Reset();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Refresh_Adpcm_Object()
		{
			if (chip_Type == Opl_Type.Y8950)
			{
				if (adpcm == null)
					adpcm = new Opl_Adpcm(clk);
			}
			else
			{
				if (adpcm != null)
				{
					adpcm.Opl_Adpcm_Delete();
					adpcm = null;
				}
			}

			if (adpcm != null)
				adpcm.Opl_Adpcm_Reset();
		}
		#endregion
	}
}
