/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.BananaSplit.Controls
{
	/// <summary>
	/// Banana split theme colors for ScrollBar
	/// </summary>
	internal class BananaSplitScrollBarColors : IScrollBarColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(255, 250, 230);

		private static readonly Color normalArrowColor = Color.FromArgb(190, 150, 90);
		private static readonly Color normalThumbColor = Color.FromArgb(245, 220, 140);

		private static readonly Color hoverArrowColor = Color.FromArgb(225, 100, 130);
		private static readonly Color hoverThumbColor = Color.FromArgb(245, 185, 200);

		private static readonly Color pressedArrowColor = Color.FromArgb(75, 45, 25);
		private static readonly Color pressedThumbColor = Color.FromArgb(220, 175, 100);

		private static readonly Color disabledArrowColor = Color.FromArgb(180, 180, 180);
		private static readonly Color disabledThumbColor = Color.FromArgb(245, 220, 140);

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
