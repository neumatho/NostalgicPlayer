/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Libs.Emu8950.Containers
{
	/// <summary>
	/// 
	/// </summary>
	[Flags]
	internal enum Slot_Update_Flag
	{
		None = 0,
		Update_WS = 1,
		Update_TLL = 2,
		Update_RKS = 4,
		Update_EG = 8,
		Update_All = 255
	}
}
