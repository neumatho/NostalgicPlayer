/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// Holds information about a single sample
	/// </summary>
	internal class Sample
	{
		public string Name { get; set; }
		public ushort Length { get; set; }
		public uint LoopStart { get; set; }
		public ushort LoopLength { get; set; }
		public byte Volume { get; set; }

		/// <summary>
		/// 0 = Attack, 1 = Decay, 2 = Release
		/// </summary>
		public Envelope[] Envelope { get; } = ArrayHelper.InitializeArray<Envelope>(3);
		public FxLine[] DefaultFx { get; set; }
		public sbyte[] SampleData { get; set; }
	}
}
