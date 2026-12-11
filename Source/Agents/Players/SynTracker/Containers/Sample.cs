/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.SynTracker.Containers
{
	/// <summary>
	/// Holds information about a single sample
	/// </summary>
	internal class Sample
	{
		public string Name { get; set; }
		public int SampleOffset { get; set; }
		public ushort Length { get; set; }
		public ushort Volume { get; set; }
		public ushort SampleStart { get; set; }
		public ushort LoopStart { get; set; }
		public ushort LoopLength { get; set; }
	}
}
