/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;

namespace Polycode.NostalgicPlayer.Platform.Windows.Native
{
	/// <summary>
	/// Different window styles
	/// </summary>
	// ReSharper disable InconsistentNaming
	[Flags]
	public enum WS : uint
	{
		/// <summary></summary>
		HSCROLL = 0x00100000,
		/// <summary></summary>
		VSCROLL = 0x00200000
	}
	// ReSharper restore InconsistentNaming
}
