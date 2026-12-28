/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// Hold information about a single arpeggio
	/// </summary>
	internal class Arpeggio
	{
		public byte Speed { get; set; }
		public byte Length { get; set; }
		public sbyte[] Values { get; } = new sbyte[8];
	}
}
