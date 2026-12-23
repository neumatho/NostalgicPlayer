/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Visuals;

namespace Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players
{
	/// <summary>
	/// You need to implement this interface on your player agent, if you use Buffer channels
	/// </summary>
	public interface IBufferPlayer : IVisualChannels, IModulePlayerAgent
	{
	}
}
