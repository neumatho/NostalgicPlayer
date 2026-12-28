/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;

namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// The different track flags
	/// </summary>
	[Flags]
	internal enum TrackFlag : byte
	{
		None = 0,
		Arpeggio = 0x01,
		SimpleGlide = 0x02,
		NoNoteAdd = 0x04,
		NoSampleAdd = 0x08,
		SuperGlide = 0x10,
		ArpOnce = 0x20,
		ArpBlow = 0x40
	}
}
