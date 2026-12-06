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
	/// Sunrise theme colors for ScrollBar
	/// </summary>
	internal class SunriseScrollBarColors : IScrollBarColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(255, 244, 234);

		private static readonly Color normalArrowColor = Color.FromArgb(215, 150, 120);
		private static readonly Color normalThumbColor = Color.FromArgb(245, 205, 175);

		private static readonly Color hoverArrowColor = Color.FromArgb(230, 165, 40);
		private static readonly Color hoverThumbColor = Color.FromArgb(245, 180, 120);

		private static readonly Color pressedArrowColor = Color.FromArgb(80, 30, 40);
		private static readonly Color pressedThumbColor = Color.FromArgb(225, 160, 130);

		private static readonly Color disabledArrowColor = Color.FromArgb(180, 180, 180);
		private static readonly Color disabledThumbColor = Color.FromArgb(245, 205, 175);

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
