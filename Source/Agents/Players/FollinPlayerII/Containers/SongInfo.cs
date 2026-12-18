/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII.Containers
{
	/// <summary>
	/// Holds information about a single sub-song
	/// </summary>
	internal class SongInfo
	{
		public uint[] TrackOffsets { get; } = new uint[4];
		public byte ChannelsUsed { get; set; }
		public uint[] Samples { get; set; }
	}
}
