/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer.Containers
{
	/// <summary>
	/// Hold information for a single sample
	/// </summary>
	internal class Sample
	{
		public uint StartOffset { get; set; }
		public ushort Length { get; set; }
		public uint LoopStartOffset { get; set; }
		public ushort LoopLength { get; set; }
	}
}
