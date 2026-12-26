/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer.Containers
{
	/// <summary>
	/// Holds ADPCM header information
	/// </summary>
	internal class AdpcmInfo
	{
		public uint PackedDataOffset { get; set; }
		public uint LosslessMask { get; set; }
		public ushort[] SampleLengths { get; set; }
	}
}
