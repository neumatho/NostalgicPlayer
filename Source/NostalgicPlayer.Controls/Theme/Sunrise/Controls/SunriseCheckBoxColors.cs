/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Sunrise.Controls
{
	/// <summary>
	/// Different sunrise inspired colors used by check boxes
	/// </summary>
	internal class SunriseCheckBoxColors : ICheckBoxColors
	{
        private static readonly Color normalBorderColor = Color.FromArgb(215, 150, 120);
        private static readonly Color normalBackgroundStartColor = Color.FromArgb(255, 242, 228);
        private static readonly Color normalBackgroundStopColor = Color.FromArgb(250, 220, 195);
		private static readonly Color normalCheckMarkColor = Color.FromArgb(80, 30, 40);

        private static readonly Color hoverBorderColor = Color.FromArgb(230, 165, 40);
        private static readonly Color hoverBackgroundStartColor = Color.FromArgb(255, 236, 170);
        private static readonly Color hoverBackgroundStopColor = Color.FromArgb(252, 215, 120);
		private static readonly Color hoverCheckMarkColor = Color.FromArgb(80, 30, 40);

        private static readonly Color pressedBorderColor = Color.FromArgb(190, 110, 70);
        private static readonly Color pressedBackgroundStartColor = Color.FromArgb(245, 195, 160);
        private static readonly Color pressedBackgroundStopColor = Color.FromArgb(235, 175, 140);
		private static readonly Color pressedCheckMarkColor = Color.FromArgb(80, 30, 40);

        private static readonly Color focusedBorderColor = Color.FromArgb(230, 90, 100);
        private static readonly Color focusedBackgroundStartColor = Color.FromArgb(255, 246, 236);
        private static readonly Color focusedBackgroundStopColor = Color.FromArgb(252, 226, 210);
        private static readonly Color focusedCheckMarkColor = Color.FromArgb(80, 30, 40);

        private static readonly Color disabledBorderColor = Color.FromArgb(180, 180, 180);
        private static readonly Color disabledBackgroundStartColor = Color.FromArgb(235, 235, 235);
        private static readonly Color disabledBackgroundStopColor = Color.FromArgb(235, 235, 235);
		private static readonly Color disabledCheckMarkColor = Color.FromArgb(168, 168, 168);

		private readonly ITextColors textColors = new SunriseTextColors();

		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalBorderColor => normalBorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStartColor => normalBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStopColor => normalBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalCheckMarkColor => normalCheckMarkColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalTextColor => textColors.NormalTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverBorderColor => hoverBorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverBackgroundStartColor => hoverBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverBackgroundStopColor => hoverBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverCheckMarkColor => hoverCheckMarkColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverTextColor => textColors.HoverTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color PressedBorderColor => pressedBorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color PressedBackgroundStartColor => pressedBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color PressedBackgroundStopColor => pressedBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color PressedCheckMarkColor => pressedCheckMarkColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color PressedTextColor => textColors.PressedTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color FocusedBorderColor => focusedBorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color FocusedBackgroundStartColor => focusedBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color FocusedBackgroundStopColor => focusedBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color FocusedCheckMarkColor => focusedCheckMarkColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color FocusedTextColor => textColors.NormalTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledBorderColor => disabledBorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStartColor => disabledBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStopColor => disabledBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledCheckMarkColor => disabledCheckMarkColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledTextColor => textColors.DisabledTextColor;
	}
}
