/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// Holds information for a single position
	/// </summary>
	internal class Position
	{
		public SinglePositionInfo[] PositionInfo { get; } = ArrayHelper.InitializeArray<SinglePositionInfo>(4);
	}
}
