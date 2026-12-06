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
	/// Forest theme colors for ScrollBar
	/// </summary>
	internal class ForestScrollBarColors : IScrollBarColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(244, 248, 238);

		private static readonly Color normalArrowColor = Color.FromArgb(120, 145, 110);
		private static readonly Color normalThumbColor = Color.FromArgb(195, 215, 180);

		private static readonly Color hoverArrowColor = Color.FromArgb(175, 140, 50);
		private static readonly Color hoverThumbColor = Color.FromArgb(165, 195, 145);

		private static readonly Color pressedArrowColor = Color.FromArgb(30, 55, 30);
		private static readonly Color pressedThumbColor = Color.FromArgb(160, 185, 145);

		private static readonly Color disabledArrowColor = Color.FromArgb(180, 180, 180);
		private static readonly Color disabledThumbColor = Color.FromArgb(195, 215, 180);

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
