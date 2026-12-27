/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Platform.Windows.Native
{
	/// <summary>
	/// Different list box messages
	/// </summary>
	// ReSharper disable InconsistentNaming
	public enum LB : uint
	{
		/// <summary></summary>
		ADDSTRING = 0x0180,
		/// <summary></summary>
		INSERTSTRING = 0x0181,
		/// <summary></summary>
		DELETESTRING = 0x0182,
		/// <summary></summary>
		RESETCONTENT = 0x0184
	}
	// ReSharper restore InconsistentNaming
}
