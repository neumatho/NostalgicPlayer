/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvFormat.Containers
{
	/// <summary>
	/// 
	/// </summary>
	public class AvStreamGroupEntry
	{
		/// <summary>
		/// 
		/// </summary>
		public AvStreamGroupEntryType Type;

		/// <summary>
		/// Anonymous union in the original
		/// </summary>
		public AvStream Stream;

		/// <summary>
		/// Anonymous union in the original
		/// </summary>
		public AvStreamGroup Stream_Group;
	}
}
