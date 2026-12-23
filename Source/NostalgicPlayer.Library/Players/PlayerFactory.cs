/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Library.Players
{
	/// <summary>
	/// Factory implementation to create new instances of the right player
	/// </summary>
	internal class PlayerFactory : IPlayerFactory
	{
		private readonly IApplicationContext applicationContext;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public PlayerFactory(IApplicationContext applicationContext)
		{
			this.applicationContext = applicationContext;
		}



		/********************************************************************/
		/// <summary>
		/// Return a new instance of the player to use based on the given
		/// agent
		/// </summary>
		/********************************************************************/
		public IPlayer GetPlayer(IAgentWorker agent)
		{
			if (agent is IModulePlayerAgent)
				return applicationContext.Container.GetInstance<IModulePlayer>();

			if (agent is ISamplePlayerAgent)
				return applicationContext.Container.GetInstance<ISamplePlayer>();

			if (agent is IStreamerAgent)
				return applicationContext.Container.GetInstance<IStreamingPlayer>();

			return null;
		}
	}
}
