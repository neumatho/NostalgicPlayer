/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Dark.Controls
{
	internal class DarkInputControlColors : IInputControlColors
	{
		private static readonly Color normalBorderColor = Color.FromArgb(80, 80, 80);
		private static readonly Color normalBackgroundColor = Color.FromArgb(30, 30, 30);
		private static readonly Color normalTextColor = Color.FromArgb(224, 224, 224);

		private static readonly Color hoverBorderColor = Color.FromArgb(120, 120, 120);
		private static readonly Color hoverBackgroundColor = normalBackgroundColor;
		private static readonly Color hoverTextColor = normalTextColor;

		private static readonly Color focusedBorderColor = Color.FromArgb(61, 139, 253);
		private static readonly Color focusedBackgroundColor = normalBackgroundColor;
		private static readonly Color focusedTextColor = normalTextColor;

		private static readonly Color disabledBorderColor = Color.FromArgb(60, 60, 60);
		private static readonly Color disabledBackgroundColor = Color.FromArgb(40, 40, 40);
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
		public Color NormalBackgroundColor => normalBackgroundColor;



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
		public Color HoverBackgroundColor => hoverBackgroundColor;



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
		public Color FocusedBorderColor => focusedBorderColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedBackgroundColor => focusedBackgroundColor;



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
		public Color DisabledBackgroundColor => disabledBackgroundColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTextColor => disabledTextColor;
	}
}
