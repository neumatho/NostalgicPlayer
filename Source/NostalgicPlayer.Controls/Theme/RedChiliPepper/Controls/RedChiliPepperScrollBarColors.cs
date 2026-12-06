/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper.Controls
{
	/// <summary>
	/// Red chili pepper theme colors for ScrollBar
	/// </summary>
	internal class RedChiliPepperScrollBarColors : IScrollBarColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(252, 243, 235);

		private static readonly Color normalArrowColor = Color.FromArgb(200, 120, 105);
		private static readonly Color normalThumbColor = Color.FromArgb(235, 195, 175);

		private static readonly Color hoverArrowColor = Color.FromArgb(235, 110, 40);
		private static readonly Color hoverThumbColor = Color.FromArgb(245, 160, 120);

		private static readonly Color pressedArrowColor = Color.FromArgb(90, 10, 15);
		private static readonly Color pressedThumbColor = Color.FromArgb(225, 160, 140);

		private static readonly Color disabledArrowColor = Color.FromArgb(180, 180, 180);
		private static readonly Color disabledThumbColor = Color.FromArgb(235, 195, 175);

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
