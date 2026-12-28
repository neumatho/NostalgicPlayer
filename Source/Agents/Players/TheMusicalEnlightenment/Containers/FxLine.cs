/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// Holds information for a single FX line
	/// </summary>
	internal class FxLine
	{
		public FxOpcode Opcode { get; set; }
		public byte Lfo { get; set; }
		public byte Value { get; set; }
		public ushort Time { get; set; }
	}
}
