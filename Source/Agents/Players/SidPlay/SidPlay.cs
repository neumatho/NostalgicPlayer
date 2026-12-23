/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents;

// This is needed to uniquely identify this agent
[assembly: Guid("278F5859-79FF-49D5-A376-021EADA893E0")]

// Make unit test able to read internals
[assembly: InternalsVisibleTo("LibSidPlayFp.Test")]

namespace Polycode.NostalgicPlayer.Agent.Player.SidPlay
{
	/// <summary>
	/// NostalgicPlayer agent interface implementation
	/// </summary>
	public class SidPlay : AgentBase
	{
		private static readonly Guid agent1Id = Guid.Parse("1048D3BB-EA39-4CF2-91F0-619AC7270946");

		private readonly IAgentWorkerFactory agentWorkerFactory;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SidPlay(IAgentWorkerFactory agentWorkerFactory)
		{
			this.agentWorkerFactory = agentWorkerFactory;
		}

		#region IAgent implementation
		/********************************************************************/
		/// <summary>
		/// Returns the name of this agent
		/// </summary>
		/********************************************************************/
		public override string Name => Resources.IDS_SID_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description of this agent
		/// </summary>
		/********************************************************************/
		public override string Description => Resources.IDS_SID_DESCRIPTION;



		/********************************************************************/
		/// <summary>
		/// Returns all the formats/types this agent supports
		/// </summary>
		/********************************************************************/
		public override AgentSupportInfo[] AgentInformation =>
		[
			new AgentSupportInfo(Resources.IDS_SID_NAME_AGENT1, Resources.IDS_SID_DESCRIPTION_AGENT1, agent1Id)
		];



		/********************************************************************/
		/// <summary>
		/// Creates a new worker instance
		/// </summary>
		/********************************************************************/
		public override IAgentWorker CreateInstance(Guid typeId)
		{
			return agentWorkerFactory.GetWorkerInstance<SidPlayWorker>(typeId);
		}
		#endregion
	}
}
