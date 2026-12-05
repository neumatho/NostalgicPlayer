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
	/// Dark theme colors for tab control
	/// </summary>
	internal class DarkTabColors : ITabColors
	{
		private static readonly Color borderColor = Color.FromArgb(63, 63, 63);
		private static readonly Color backgroundColor = Color.FromArgb(32, 32, 32);

		private static readonly Color normalTabBackgroundStartColor = Color.FromArgb(50, 50, 50);
		private static readonly Color normalTabBackgroundStopColor = Color.FromArgb(43, 43, 43);
		private static readonly Color normalTabTextColor = Color.FromArgb(200, 200, 200);

		private static readonly Color hoverTabBackgroundStartColor = Color.FromArgb(66, 66, 66);
		private static readonly Color hoverTabBackgroundStopColor = Color.FromArgb(56, 56, 56);
		private static readonly Color hoverTabTextColor = Color.FromArgb(240, 240, 240);

		private static readonly Color selectedTabBackgroundStartColor = Color.FromArgb(38, 79, 120);
		private static readonly Color selectedTabBackgroundStopColor = Color.FromArgb(43, 43, 43);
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
