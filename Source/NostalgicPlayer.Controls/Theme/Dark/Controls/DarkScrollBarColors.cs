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
	/// Dark theme colors for ScrollBar
	/// </summary>
	internal class DarkScrollBarColors : IScrollBarColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(30, 30, 30);

		private static readonly Color normalArrowColor = Color.FromArgb(120, 120, 120);
		private static readonly Color normalThumbColor = Color.FromArgb(74, 74, 74);

		private static readonly Color hoverArrowColor = Color.FromArgb(180, 180, 180);
		private static readonly Color hoverThumbColor = Color.FromArgb(94, 94, 94);

		private static readonly Color pressedArrowColor = Color.FromArgb(224, 224, 224);
		private static readonly Color pressedThumbColor = Color.FromArgb(120, 120, 120);

		private static readonly Color disabledArrowColor = Color.FromArgb(70, 70, 70);
		private static readonly Color disabledThumbColor = Color.FromArgb(50, 50, 50);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BackgroundColor => backgroundColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalArrowColor => normalArrowColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalThumbColor => normalThumbColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverArrowColor => hoverArrowColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverThumbColor => hoverThumbColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedArrowColor => pressedArrowColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedThumbColor => pressedThumbColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledArrowColor => disabledArrowColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledThumbColor => disabledThumbColor;
	}
}
