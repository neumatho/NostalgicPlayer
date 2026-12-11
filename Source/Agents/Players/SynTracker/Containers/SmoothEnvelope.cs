/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.SynTracker.Containers
{
	/// <summary>
	/// A single smooth envelope point
	/// </summary>
	internal class SmoothEnvelope
	{
		public byte Duration { get; set; }
		public byte Factor { get; set; }
	}
}
