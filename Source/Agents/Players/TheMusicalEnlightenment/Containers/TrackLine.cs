/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// Hold information about a single track line
	/// </summary>
	internal class TrackLine
	{
		public byte Note { get; set; }
		public byte Sample { get; set; }
		public byte Fx { get; set; }
		public sbyte VolumeTranspose { get; set; }
		public TrackFlag Flags { get; set; }
		public byte FlagArgument { get; set; }
	}
}
