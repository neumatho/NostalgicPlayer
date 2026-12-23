/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Runtime.InteropServices;
using Polycode.NostalgicPlayer.Controls;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents;

// This is needed to uniquely identify this agent
[assembly: Guid("0717046C-6416-4D7B-A6E1-CDB340DD26C3")]

namespace Polycode.NostalgicPlayer.Agent.Visual.SpinningSquares
{
	/// <summary>
	/// NostalgicPlayer agent interface implementation
	/// </summary>
	public class SpinningSquares : AgentBase
	{
		private static readonly Guid agent1Id = Guid.Parse("1888A07F-6416-4AB3-85A6-501505D249E0");

		private readonly IControlCreatorService controlCreatorService;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SpinningSquares(IControlCreatorService controlCreatorService)
		{
			this.controlCreatorService = controlCreatorService;
		}

		#region IAgent implementation
		/********************************************************************/
		/// <summary>
		/// Returns the name of this agent
		/// </summary>
		/********************************************************************/
		public override string Name => Resources.IDS_SPIN_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns all the formats/types this agent supports
		/// </summary>
		/********************************************************************/
		public override AgentSupportInfo[] AgentInformation =>
		[
			new AgentSupportInfo(Resources.IDS_SPIN_NAME_AGENT1, Resources.IDS_SPIN_DESCRIPTION_AGENT1, agent1Id)
		];



		/********************************************************************/
		/// <summary>
		/// Creates a new worker instance
		/// </summary>
		/********************************************************************/
		public override IAgentWorker CreateInstance(Guid typeId)
		{
			return new SpinningSquaresWorker(controlCreatorService);
		}
		#endregion
	}
}
