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
	/// Different midnight steel colors used by buttons
	/// </summary>
	internal class MidnightSteelButtonColors : IButtonColors
	{
		private static readonly Color normalBorderColor = Color.FromArgb(120, 134, 156);
		private static readonly Color normalBackgroundStartColor = Color.FromArgb(92, 106, 126);
		private static readonly Color normalBackgroundStopColor = Color.FromArgb(46, 54, 68);
		private static readonly Color normalTextColor = Color.FromArgb(210, 224, 240);

		private static readonly Color hoverBorderColor = Color.FromArgb(50, 185, 215);
		private static readonly Color hoverBackgroundStartColor = Color.FromArgb(110, 126, 148);
		private static readonly Color hoverBackgroundStopColor = Color.FromArgb(58, 68, 84);
		private static readonly Color hoverTextColor = Color.FromArgb(232, 242, 255);

		private static readonly Color pressedBorderColor = Color.FromArgb(100, 112, 132);
		private static readonly Color pressedBackgroundStartColor = Color.FromArgb(36, 42, 54);
		private static readonly Color pressedBackgroundStopColor = Color.FromArgb(52, 60, 74);
		private static readonly Color pressedTextColor = Color.FromArgb(210, 224, 240);

		private static readonly Color focusedBorderColor = Color.FromArgb(50, 185, 215);
		private static readonly Color focusedBackgroundStartColor = Color.FromArgb(92, 106, 126);
		private static readonly Color focusedBackgroundStopColor = Color.FromArgb(46, 54, 68);
		private static readonly Color focusedTextColor = Color.FromArgb(210, 224, 240);

		private static readonly Color disabledBorderColor = Color.FromArgb(51, 57, 75);
		private static readonly Color disabledBackgroundStartColor = Color.FromArgb(38, 43, 58);
		private static readonly Color disabledBackgroundStopColor = Color.FromArgb(38, 43, 58);
		private static readonly Color disabledTextColor = Color.FromArgb(94, 104, 131);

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
		public Color NormalTextColor => normalTextColor;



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
		public Color HoverTextColor => hoverTextColor;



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
		public Color PressedTextColor => pressedTextColor;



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
		public Color FocusedTextColor => focusedTextColor;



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
		public Color DisabledTextColor => disabledTextColor;
	}
}
