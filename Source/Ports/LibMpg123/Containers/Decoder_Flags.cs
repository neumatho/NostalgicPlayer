/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;

namespace Polycode.NostalgicPlayer.Ports.LibMpg123.Containers
{
	/// <summary>
	/// 
	/// </summary>
	[Flags]
	internal enum Decoder_Flags : uint
	{
		/// <summary>
		/// 
		/// </summary>
		None = 0,

		/// <summary>
		/// Found a mixed block in the current stream
		/// </summary>
		Mixed_Block_Found = 0x1,

		/// <summary>
		/// Found a mixed MPEG 2.x block, even
		/// </summary>
		Mixed_Lsf_Found = 0x2
	}
}
