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
	/// Red chili pepper theme colors for tab control
	/// </summary>
	internal class RedChiliPepperTabColors : ITabColors
	{
		private static readonly Color borderColor = Color.FromArgb(200, 120, 105);
		private static readonly Color backgroundColor = Color.FromArgb(252, 243, 232);

		private static readonly Color normalTabBackgroundStartColor = Color.FromArgb(255, 244, 232);
		private static readonly Color normalTabBackgroundStopColor = Color.FromArgb(245, 222, 205);
		private static readonly Color normalTabTextColor = Color.FromArgb(90, 10, 15);

		private static readonly Color hoverTabBackgroundStartColor = Color.FromArgb(255, 225, 190);
		private static readonly Color hoverTabBackgroundStopColor = Color.FromArgb(255, 252, 247);
		private static readonly Color hoverTabTextColor = Color.FromArgb(90, 10, 15);

		private static readonly Color selectedTabBackgroundStartColor = Color.FromArgb(245, 195, 180);
		private static readonly Color selectedTabBackgroundStopColor = Color.FromArgb(255, 252, 247);
		private static readonly Color selectedTabTextColor = Color.FromArgb(90, 10, 15);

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
