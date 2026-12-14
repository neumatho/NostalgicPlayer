/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.RichardJoseph.Containers
{
	/// <summary>
	/// Holds information about a single sample
	/// </summary>
	internal class Sample
	{
		public uint SampleOffset { get; set; }
		public uint VibratoTableOffset { get; set; }
		public uint TremoloTableOffset { get; set; }
		public ushort EnvelopeNumber { get; set; }
		public short Volume { get; set; }
		public uint SampleStart { get; set; }
		public ushort SampleLength { get; set; }
		public ushort LoopStart { get; set; }
		public ushort LoopLength { get; set; }
		public ushort VibratoLoopStart { get; set; }
		public ushort VibratoLength { get; set; }
		public ushort TremoloLoopStart { get; set; }
		public ushort TremoloLength { get; set; }
	}
}
