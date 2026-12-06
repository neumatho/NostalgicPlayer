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
	/// Midnight steel theme colors for ScrollBar
	/// </summary>
	internal class MidnightSteelScrollBarColors : IScrollBarColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(26, 28, 42);

		private static readonly Color normalArrowColor = Color.FromArgb(102, 114, 142);
		private static readonly Color normalThumbColor = Color.FromArgb(63, 70, 91);

		private static readonly Color hoverArrowColor = Color.FromArgb(153, 171, 210);
		private static readonly Color hoverThumbColor = Color.FromArgb(80, 89, 113);

		private static readonly Color pressedArrowColor = Color.FromArgb(210, 224, 240);
		private static readonly Color pressedThumbColor = Color.FromArgb(102, 114, 142);

		private static readonly Color disabledArrowColor = Color.FromArgb(60, 66, 86);
		private static readonly Color disabledThumbColor = Color.FromArgb(42, 48, 64);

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
