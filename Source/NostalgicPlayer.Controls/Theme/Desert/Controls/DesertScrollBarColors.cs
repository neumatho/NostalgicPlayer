/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Desert.Controls
{
	/// <summary>
	/// Desert theme colors for ScrollBar
	/// </summary>
	internal class DesertScrollBarColors : IScrollBarColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(250, 243, 228);

		private static readonly Color normalArrowColor = Color.FromArgb(195, 160, 120);
		private static readonly Color normalThumbColor = Color.FromArgb(232, 212, 178);

		private static readonly Color hoverArrowColor = Color.FromArgb(90, 150, 190);
		private static readonly Color hoverThumbColor = Color.FromArgb(215, 190, 150);

		private static readonly Color pressedArrowColor = Color.FromArgb(85, 50, 30);
		private static readonly Color pressedThumbColor = Color.FromArgb(200, 165, 120);

		private static readonly Color disabledArrowColor = Color.FromArgb(180, 180, 180);
		private static readonly Color disabledThumbColor = Color.FromArgb(232, 212, 178);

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
