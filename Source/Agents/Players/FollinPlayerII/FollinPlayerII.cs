/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Runtime.InteropServices;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents;

// This is needed to uniquely identify this agent
[assembly: Guid("3E017726-5F20-4803-9E09-F75205FF0D89")]

namespace Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII
{
	/// <summary>
	/// NostalgicPlayer agent interface implementation
	/// </summary>
	public class FollinPlayerII : AgentBase
	{
		private static readonly Guid agent1Id = Guid.Parse("FF521089-F730-442E-BCCB-F4E4615CAB6F");

		#region IAgent implementation
		/********************************************************************/
		/// <summary>
		/// Returns the name of this agent
		/// </summary>
		/********************************************************************/
		public override string Name => Resources.IDS_TF_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description of this agent
		/// </summary>
		/********************************************************************/
		public override string Description => Resources.IDS_TF_DESCRIPTION;



		/********************************************************************/
		/// <summary>
		/// Returns all the formats/types this agent supports
		/// </summary>
		/********************************************************************/
		public override AgentSupportInfo[] AgentInformation =>
		[
			new AgentSupportInfo(Resources.IDS_TF_NAME_AGENT1, Resources.IDS_TF_DESCRIPTION_AGENT1, agent1Id)
		];



		/********************************************************************/
		/// <summary>
		/// Creates a new worker instance
		/// </summary>
		/********************************************************************/
		public override IAgentWorker CreateInstance(Guid typeId)
		{
			return new FollinPlayerIIWorker();
		}
		#endregion
	}
}
