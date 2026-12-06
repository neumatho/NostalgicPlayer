/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Images
{
	/// <summary>
	/// Bubblegum theme colors for Settings window images
	/// </summary>
	internal class BubblegumImageSettingsColors : IImageSettingsColors
	{
		private static readonly Color agentCheckmarkColor = Color.FromArgb(50, 160, 120);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color AgentCheckmarkColor => agentCheckmarkColor;
	}
}
