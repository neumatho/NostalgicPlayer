/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer.Containers
{
	/// <summary>
	/// Holds playing information for a single voice
	/// </summary>
	internal class VoiceInfo : IDeepCloneable<VoiceInfo>
	{
		public Sample CurrentSample { get; set; }

		// Only used by micro format
		public int CommandPosition { get; set; }
		public int SamplePosition { get; set; }
		public int VolumePosition { get; set; }
		public int PeriodPosition { get; set; }

		public int CommandLoopPosition { get; set; }
		public int SampleLoopPosition { get; set; }
		public int VolumeLoopPosition { get; set; }
		public int PeriodLoopPosition { get; set; }

		public bool SetSampleLoop { get; set; }

		/********************************************************************/
		/// <summary>
		/// Make a deep copy of the current object
		/// </summary>
		/********************************************************************/
		public VoiceInfo MakeDeepClone()
		{
			return (VoiceInfo)MemberwiseClone();
		}
	}
}
