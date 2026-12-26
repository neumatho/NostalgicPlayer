/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer.Containers
{
	/// <summary>
	/// Contains all the streams for a single voice
	/// </summary>
	internal class VoiceStream
	{
		public byte[] Command { get; set; }
		public byte[] Sample { get; set; }
		public byte[] Volume { get; set; }
		public ushort[] Period { get; set; }
	}
}
