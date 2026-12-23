/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Agent.Player.DigiBoosterPro.Implementation;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;

namespace Polycode.NostalgicPlayer.Agent.Player.DigiBoosterPro.Containers
{
	/// <summary>
	/// Holds all the information about the player state at a specific time
	/// </summary>
	internal class Snapshot : ISnapshot
	{
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public Snapshot(ModuleSynth moduleSynth, EffectMaster effectMaster)
		{
			ModuleSynth = moduleSynth.MakeDeepClone();
			EffectMaster = effectMaster.MakeDeepClone();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public ModuleSynth ModuleSynth
		{
			get;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public EffectMaster EffectMaster
		{
			get;
		}
	}
}
