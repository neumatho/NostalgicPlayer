/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec.Containers
{
	/// <summary>
	/// 
	/// </summary>
	public enum FFDct
	{
		/// <summary>
		/// 
		/// </summary>
		Auto = 0,

		/// <summary>
		/// 
		/// </summary>
		FastInt = 1,

		/// <summary>
		/// 
		/// </summary>
		Int = 2,

		/// <summary>
		/// 
		/// </summary>
		MMX = 3,

		/// <summary>
		/// 
		/// </summary>
		Altivec = 5,

		/// <summary>
		/// 
		/// </summary>
		Faan = 6,

		/// <summary>
		/// 
		/// </summary>
		Neon = 7,

		/// <summary>
		/// Select a RISC-V Vector implementation of the forward DCT when available
		/// </summary>
		Rvv = 8
	}
}
