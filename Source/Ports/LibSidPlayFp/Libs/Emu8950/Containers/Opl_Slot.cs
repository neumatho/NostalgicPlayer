/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Libs.Emu8950.Containers
{
	/// <summary>
	/// Slot
	/// </summary>
	internal class Opl_Slot
	{
		public uint8_t Number;

		/// <summary>
		/// type flags:
		/// 000000SM 
		///       |+-- M: 0:modulator 1:carrier
		///       +--- S: 0:normal 1:single slot mode (sd, tom, hh or cym)
		/// </summary>
		public uint8_t Type;

		public Opl_Patch Patch;

		// Slot output

		/// <summary>
		/// Output value, latest and previous
		/// </summary>
		public readonly int32_t[] Output = new int32_t[2];

		// Phase generator (pg)

		/// <summary>
		/// Wave table
		/// </summary>
		public uint16_t[] Wave_Table;

		/// <summary>
		/// Pg phase
		/// </summary>
		public uint32_t Pg_Phase;

		/// <summary>
		/// Pg output, as index of wave table
		/// </summary>
		public uint32_t Pg_Out;

		/// <summary>
		/// If 1, pg_phase is preserved when key-on
		/// </summary>
		public uint8_t Pg_Keep;

		/// <summary>
		/// (block ‹‹ 9) | f-number
		/// </summary>
		public uint16_t Blk_FNum;

		/// <summary>
		/// F-number (9 bits)
		/// </summary>
		public uint16_t FNum;

		/// <summary>
		/// Block (3 bits)
		/// </summary>
		public uint8_t Blk;

		// Envelope generator (eg)


		/// <summary>
		/// Current state
		/// </summary>
		public Eg_State Eg_State;

		/// <summary>
		/// Total level + key scale level
		/// </summary>
		public uint16_t Tll;

		/// <summary>
		/// Key scale offset (rks) for eg speed
		/// </summary>
		public uint8_t Rks;

		/// <summary>
		/// Eg speed rate high 4bits
		/// </summary>
		public uint8_t Eg_Rate_H;

		/// <summary>
		/// Eg speed rate low 2bits
		/// </summary>
		public uint8_t Eg_Rate_L;

		/// <summary>
		/// Shift for eg global counter, controls envelope speed
		/// </summary>
		public uint32_t Eg_Shift;

		/// <summary>
		/// Eg output
		/// </summary>
		public int16_t Eg_Out;

		/// <summary>
		/// Flags to debounce update
		/// </summary>
		public Slot_Update_Flag Update_Requests;
	}
}
