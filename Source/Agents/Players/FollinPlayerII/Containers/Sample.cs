/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII.Containers
{
	/// <summary>
	/// Holds information about a single sample
	/// </summary>
	internal class Sample
	{
		public short SampleNumber { get; set; }

		/// <summary>
		/// 0 = Sample, 1 = Synth
		/// </summary>
		public byte Type { get; set; }
		public sbyte[] SampleData { get; set; }
	}
}
