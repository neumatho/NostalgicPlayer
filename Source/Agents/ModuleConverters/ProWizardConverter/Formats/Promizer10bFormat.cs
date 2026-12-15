/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Streams;

namespace Polycode.NostalgicPlayer.Agent.ModuleConverter.ProWizardConverter.Formats
{
	/// <summary>
	/// Promizer 1.0b
	/// </summary>
	internal class Promizer10bFormat : Promizer1xFormatBase
	{
		#region ModuleConverterAgentBase implementation
		/********************************************************************/
		/// <summary>
		/// Return the original format. If it returns null or an empty
		/// string, the agent name will be used
		/// </summary>
		/********************************************************************/
		public override string OriginalFormat => Resources.IDS_PROWIZ_NAME_AGENT72;
		#endregion

		#region ProWizardConverterWorkerBase implementation
		/********************************************************************/
		/// <summary>
		/// Check to see if the module is in the correct format
		/// </summary>
		/********************************************************************/
		protected override bool CheckModule(ModuleStream moduleStream)
		{
			return CheckForPromizerFormat(moduleStream) == PromizerFormat.V10b;
		}
		#endregion

		#region Promizer1xFormatBase implementation
		/********************************************************************/
		/// <summary>
		/// Return needed offsets in the module
		/// </summary>
		/********************************************************************/
		protected override Offsets GetOffsets()
		{
			return new Offsets
			{
				Offset1 = 0x1182,
				Offset2 = 0x1186,
				Offset3 = 0x117e
			};
		}
		#endregion
	}
}
