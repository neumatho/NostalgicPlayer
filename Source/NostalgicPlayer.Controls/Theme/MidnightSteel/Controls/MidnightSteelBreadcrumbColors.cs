/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel.Controls
{
	/// <summary>
	/// Different colors used by breadcrumbs
	/// </summary>
	internal class MidnightSteelBreadcrumbColors : IBreadcrumbColors
	{
		private static readonly Color hoverTextColor = Color.FromArgb(120, 215, 240);
		private static readonly Color pressedTextColor = Color.FromArgb(50, 185, 215);

		private static readonly Color separatorColor = Color.FromArgb(102, 114, 142);

		private readonly ITextColors textColors = new MidnightSteelTextColors();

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
