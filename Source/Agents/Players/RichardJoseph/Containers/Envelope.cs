/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.RichardJoseph.Containers
{
	/// <summary>
	/// Holds information about a single envelope
	/// </summary>
	internal class Envelope
	{
		public byte StartValue { get; set; }
		public byte AttackValue { get; set; }
		public byte AttackDuration { get; set; }
		public byte DecayValue { get; set; }
		public byte DecayDuration { get; set; }
		public byte ReleaseDuration { get; set; }
	}
}
