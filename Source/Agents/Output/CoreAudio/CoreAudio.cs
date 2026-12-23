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
[assembly: Guid("12F3ABBD-79A3-40EA-97FC-BC8DD4248136")]

namespace Polycode.NostalgicPlayer.Agent.Output.CoreAudio
{
	/// <summary>
	/// NostalgicPlayer agent interface implementation
	/// </summary>
	public class CoreAudio : AgentBase
	{
		private static readonly Guid agent1Id = Guid.Parse("B9CEF7E4-C74C-4AF0-B01D-802F0D1B4CC7");

		private readonly IAgentWorkerFactory agentWorkerFactory;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public CoreAudio(IAgentWorkerFactory agentWorkerFactory)
		{
			this.agentWorkerFactory = agentWorkerFactory;
		}

		#region IAgent implementation
		/********************************************************************/
		/// <summary>
		/// Returns the name of this agent
		/// </summary>
		/********************************************************************/
		public override string Name => Resources.IDS_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns all the formats/types this agent supports
		/// </summary>
		/********************************************************************/
		public override AgentSupportInfo[] AgentInformation =>
		[
			new AgentSupportInfo(Resources.IDS_NAME_AGENT1, Resources.IDS_DESCRIPTION_AGENT1, agent1Id)
		];



		/********************************************************************/
		/// <summary>
		/// Creates a new worker instance
		/// </summary>
		/********************************************************************/
		public override IAgentWorker CreateInstance(Guid typeId)
		{
			return agentWorkerFactory.GetWorkerInstance<CoreAudioWorker>(typeId);
		}
		#endregion
	}
}
