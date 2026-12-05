/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Dark.Controls
{
	/// <summary>
	/// Different dark colors used by buttons
	/// </summary>
	internal class DarkButtonColors : IButtonColors
	{
		private static readonly Color normalBorderColor = Color.FromArgb(85, 85, 85);
		private static readonly Color normalBackgroundStartColor = Color.FromArgb(60, 60, 60);
		private static readonly Color normalBackgroundStopColor = Color.FromArgb(51, 51, 51);
		private static readonly Color normalTextColor = Color.FromArgb(224, 224, 224);

		private static readonly Color hoverBorderColor = Color.FromArgb(110, 110, 110);
		private static readonly Color hoverBackgroundStartColor = Color.FromArgb(72, 72, 72);
		private static readonly Color hoverBackgroundStopColor = Color.FromArgb(62, 62, 62);
		private static readonly Color hoverTextColor = Color.FromArgb(240, 240, 240);

		private static readonly Color pressedBorderColor = Color.FromArgb(95, 95, 95);
		private static readonly Color pressedBackgroundStartColor = Color.FromArgb(40, 40, 40);
		private static readonly Color pressedBackgroundStopColor = Color.FromArgb(36, 36, 36);
		private static readonly Color pressedTextColor = Color.FromArgb(224, 224, 224);

		private static readonly Color focusedBorderColor = Color.FromArgb(61, 139, 253);
		private static readonly Color focusedBackgroundStartColor = Color.FromArgb(60, 60, 60);
		private static readonly Color focusedBackgroundStopColor = Color.FromArgb(51, 51, 51);
		private static readonly Color focusedTextColor = Color.FromArgb(224, 224, 224);

		private static readonly Color disabledBorderColor = Color.FromArgb(60, 60, 60);
		private static readonly Color disabledBackgroundStartColor = Color.FromArgb(45, 45, 45);
		private static readonly Color disabledBackgroundStopColor = Color.FromArgb(45, 45, 45);
		private static readonly Color disabledTextColor = Color.FromArgb(110, 110, 110);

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
