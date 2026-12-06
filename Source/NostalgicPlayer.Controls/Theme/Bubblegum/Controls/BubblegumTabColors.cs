/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Controls
{
	/// <summary>
	/// Bubblegum theme colors for tab control
	/// </summary>
	internal class BubblegumTabColors : ITabColors
	{
		private static readonly Color borderColor = Color.FromArgb(215, 135, 175);
		private static readonly Color backgroundColor = Color.FromArgb(255, 236, 244);

		private static readonly Color normalTabBackgroundStartColor = Color.FromArgb(255, 232, 242);
		private static readonly Color normalTabBackgroundStopColor = Color.FromArgb(250, 210, 228);
		private static readonly Color normalTabTextColor = Color.FromArgb(95, 25, 65);

		private static readonly Color hoverTabBackgroundStartColor = Color.FromArgb(210, 247, 235);
		private static readonly Color hoverTabBackgroundStopColor = Color.FromArgb(255, 246, 250);
		private static readonly Color hoverTabTextColor = Color.FromArgb(95, 25, 65);

		private static readonly Color selectedTabBackgroundStartColor = Color.FromArgb(190, 225, 250);
		private static readonly Color selectedTabBackgroundStopColor = Color.FromArgb(255, 246, 250);
		private static readonly Color selectedTabTextColor = Color.FromArgb(95, 25, 65);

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
