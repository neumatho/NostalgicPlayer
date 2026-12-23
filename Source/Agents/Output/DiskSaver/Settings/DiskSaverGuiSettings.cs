/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Polycode.NostalgicPlayer.Controls;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Gui.Windows;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.SampleConverters;

namespace Polycode.NostalgicPlayer.Agent.Output.DiskSaver.Settings
{
	/// <summary>
	/// NostalgicPlayer GUI settings interface implementation
	/// </summary>
	public class DiskSaverGuiSettings : IAgentGuiSettings, IWantOutputAgents, IWantSampleConverterAgents
	{
		private readonly IControlCreatorService controlCreatorService;

		private AgentInfo[] loadedOutputAgents;
		private AgentInfo[] loadedSampleConverterAgents;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public DiskSaverGuiSettings(IControlCreatorService controlCreatorService)
		{
			this.controlCreatorService = controlCreatorService;
		}

		#region IAgentGuiSettings implementation
		/********************************************************************/
		/// <summary>
		/// Tells which version of NostalgicPlayer this agent is compiled
		/// against
		/// </summary>
		/********************************************************************/
		public int NostalgicPlayerVersion => IAgent.NostalgicPlayer_Current_Version;



		/********************************************************************/
		/// <summary>
		/// Returns an unique ID for this setting agent
		/// </summary>
		/********************************************************************/
		public virtual Guid SettingAgentId => new Guid(Assembly.GetAssembly(GetType()).GetCustomAttribute<GuidAttribute>().Value);



		/********************************************************************/
		/// <summary>
		/// Return a new instance of the settings control
		/// </summary>
		/********************************************************************/
		public ISettingsControl GetSettingsControl()
		{
			return controlCreatorService.GetInstance<SettingsControl>(loadedOutputAgents, loadedSampleConverterAgents);
		}



		/********************************************************************/
		/// <summary>
		/// Return the anchor name on the help page or null if none exists
		/// </summary>
		/********************************************************************/
		public string HelpAnchor => "disksaver";
		#endregion

		#region IWantOutputAgents implementation
		/********************************************************************/
		/// <summary>
		/// Gives a list with all loaded output agents
		/// </summary>
		/********************************************************************/
		public void SetOutputInfo(AgentInfo[] agents)
		{
			loadedOutputAgents = agents.Where(a => a.TypeId != DiskSaver.Agent1Id).ToArray();
		}
		#endregion

		#region IWantSampleConverterAgents implementation
		/********************************************************************/
		/// <summary>
		/// Gives a list with all loaded sample converter agents
		/// </summary>
		/********************************************************************/
		public void SetSampleConverterInfo(AgentInfo[] agents)
		{
			loadedSampleConverterAgents = agents.Where(a => a.Agent.CreateInstance(a.TypeId) is ISampleSaverAgent).ToArray();
		}
		#endregion
	}
}
