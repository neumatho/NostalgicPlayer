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
	/// Midnight steel theme colors for tab control
	/// </summary>
	internal class MidnightSteelTabColors : ITabColors
	{
		private static readonly Color borderColor = Color.FromArgb(54, 60, 79);
		private static readonly Color backgroundColor = Color.FromArgb(27, 30, 44);

		private static readonly Color normalTabBackgroundStartColor = Color.FromArgb(80, 92, 110);
		private static readonly Color normalTabBackgroundStopColor = Color.FromArgb(42, 49, 62);
		private static readonly Color normalTabTextColor = Color.FromArgb(185, 200, 218);

		private static readonly Color hoverTabBackgroundStartColor = Color.FromArgb(100, 114, 136);
		private static readonly Color hoverTabBackgroundStopColor = Color.FromArgb(54, 63, 78);
		private static readonly Color hoverTabTextColor = Color.FromArgb(232, 242, 255);

		private static readonly Color selectedTabBackgroundStartColor = Color.FromArgb(32, 88, 106);
		private static readonly Color selectedTabBackgroundStopColor = Color.FromArgb(37, 41, 56);
		private static readonly Color selectedTabTextColor = Color.FromArgb(255, 255, 255);

		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color BorderColor => borderColor;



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
		public Color NormalTabBackgroundStartColor => normalTabBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalTabBackgroundStopColor => normalTabBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalTabTextColor => normalTabTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverTabBackgroundStartColor => hoverTabBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverTabBackgroundStopColor => hoverTabBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverTabTextColor => hoverTabTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color SelectedTabBackgroundStartColor => selectedTabBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color SelectedTabBackgroundStopColor => selectedTabBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color SelectedTabTextColor => selectedTabTextColor;
	}
}
