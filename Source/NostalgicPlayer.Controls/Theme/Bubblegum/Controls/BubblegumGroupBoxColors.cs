/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Controls
{
	/// <summary>
	/// Bubblegum theme colors for group boxes
	/// </summary>
	internal class BubblegumGroupBoxColors : IGroupBoxColors
	{
		private readonly IBoxColors boxColors = new BubblegumBoxColors();
		private readonly ILabelColors labelColors = new BubblegumLabelColors();

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BorderColor => boxColors.BorderColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HeaderColor => labelColors.TextColor;
	}
}
