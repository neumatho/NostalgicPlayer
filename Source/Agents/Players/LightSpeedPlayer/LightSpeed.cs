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
[assembly: Guid("B931858E-9732-4F8F-BA60-A9CA3EE6F500")]

namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer
{
	/// <summary>
	/// NostalgicPlayer agent interface implementation
	/// </summary>
	public class LightSpeed : AgentBase
	{
		internal static readonly Guid Agent1Id = Guid.Parse("F4E1F143-8E10-4942-AF8F-8C81F163E575");
		internal static readonly Guid Agent2Id = Guid.Parse("B78EFE51-DF62-4B46-8904-02424C8DC508");

		#region IAgent implementation
		/********************************************************************/
		/// <summary>
		/// Returns the name of this agent
		/// </summary>
		/********************************************************************/
		public override string Name => Resources.IDS_LS_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description of this agent
		/// </summary>
		/********************************************************************/
		public override string Description => Resources.IDS_LS_DESCRIPTION;



		/********************************************************************/
		/// <summary>
		/// Returns all the formats/types this agent supports
		/// </summary>
		/********************************************************************/
		public override AgentSupportInfo[] AgentInformation =>
		[
			new AgentSupportInfo(Resources.IDS_LS_NAME_AGENT1, Resources.IDS_LS_DESCRIPTION_AGENT1, Agent1Id),
			new AgentSupportInfo(Resources.IDS_LS_NAME_AGENT2, Resources.IDS_LS_DESCRIPTION_AGENT2, Agent2Id)
		];



		/********************************************************************/
		/// <summary>
		/// Creates a new worker instance
		/// </summary>
		/********************************************************************/
		public override IAgentWorker CreateInstance(Guid typeId)
		{
			return new LightSpeedWorker(typeId);
		}
		#endregion
	}
}
