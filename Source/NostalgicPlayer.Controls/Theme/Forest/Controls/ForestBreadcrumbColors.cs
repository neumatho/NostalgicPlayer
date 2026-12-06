/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Forest.Controls
{
	/// <summary>
	/// Different colors used by breadcrumbs
	/// </summary>
	internal class ForestBreadcrumbColors : IBreadcrumbColors
	{
		private static readonly Color hoverTextColor = Color.FromArgb(50, 120, 60);
		private static readonly Color pressedTextColor = Color.FromArgb(20, 45, 20);

		private static readonly Color separatorColor = Color.FromArgb(120, 145, 110);

		private readonly ITextColors textColors = new ForestTextColors();

		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color TextColor => textColors.NormalTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverTextColor => hoverTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color PressedTextColor => pressedTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color CurrentTextColor => textColors.NormalTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledTextColor => textColors.DisabledTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color SeparatorColor => separatorColor;
	}
}
