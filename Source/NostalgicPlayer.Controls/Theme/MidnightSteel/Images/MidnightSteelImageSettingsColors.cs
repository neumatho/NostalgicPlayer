/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel.Images
{
	/// <summary>
	/// Midnight steel theme colors for Settings window images
	/// </summary>
	internal class MidnightSteelImageSettingsColors : IImageSettingsColors
	{
		private static readonly Color agentCheckmarkColor = Color.FromArgb(90, 200, 160);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color AgentCheckmarkColor => agentCheckmarkColor;
	}
}
