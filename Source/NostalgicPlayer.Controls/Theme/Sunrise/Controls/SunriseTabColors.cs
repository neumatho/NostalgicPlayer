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
	/// Sunrise theme colors for tab control
	/// </summary>
	internal class SunriseTabColors : ITabColors
	{
		private static readonly Color borderColor = Color.FromArgb(215, 150, 120);
		private static readonly Color backgroundColor = Color.FromArgb(255, 240, 226);

		private static readonly Color normalTabBackgroundStartColor = Color.FromArgb(255, 242, 228);
		private static readonly Color normalTabBackgroundStopColor = Color.FromArgb(250, 220, 195);
		private static readonly Color normalTabTextColor = Color.FromArgb(80, 30, 40);

		private static readonly Color hoverTabBackgroundStartColor = Color.FromArgb(255, 236, 170);
		private static readonly Color hoverTabBackgroundStopColor = Color.FromArgb(255, 251, 246);
		private static readonly Color hoverTabTextColor = Color.FromArgb(80, 30, 40);

		private static readonly Color selectedTabBackgroundStartColor = Color.FromArgb(250, 205, 195);
		private static readonly Color selectedTabBackgroundStopColor = Color.FromArgb(255, 251, 246);
		private static readonly Color selectedTabTextColor = Color.FromArgb(80, 30, 40);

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
