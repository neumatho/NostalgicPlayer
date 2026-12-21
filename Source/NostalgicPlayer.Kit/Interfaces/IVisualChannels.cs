/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Containers;

namespace Polycode.NostalgicPlayer.Kit.Interfaces
{
	/// <summary>
	/// Your player need to implement this interface if you use any
	/// of the buffer channels
	/// </summary>
	public interface IVisualChannels
	{
		/// <summary>
		/// Tell whether the player can return visual channels or not
		/// </summary>
		bool SupportVisualChannels { get; }

		/// <summary>
		/// Holds the channels used by visuals
		/// </summary>
		ChannelChanged[] VisualChannels2 { get; }//XX skal omdøbes
	}
}
