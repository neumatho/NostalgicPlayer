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
	/// Banana split theme colors for tab control
	/// </summary>
	internal class BananaSplitTabColors : ITabColors
	{
		private static readonly Color borderColor = Color.FromArgb(190, 150, 90);
		private static readonly Color backgroundColor = Color.FromArgb(255, 248, 225);

		private static readonly Color normalTabBackgroundStartColor = Color.FromArgb(255, 245, 190);
		private static readonly Color normalTabBackgroundStopColor = Color.FromArgb(250, 225, 130);
		private static readonly Color normalTabTextColor = Color.FromArgb(75, 45, 25);

		private static readonly Color hoverTabBackgroundStartColor = Color.FromArgb(255, 220, 230);
		private static readonly Color hoverTabBackgroundStopColor = Color.FromArgb(255, 253, 245);
		private static readonly Color hoverTabTextColor = Color.FromArgb(75, 45, 25);

		private static readonly Color selectedTabBackgroundStartColor = Color.FromArgb(252, 200, 215);
		private static readonly Color selectedTabBackgroundStopColor = Color.FromArgb(255, 253, 245);
		private static readonly Color selectedTabTextColor = Color.FromArgb(75, 45, 25);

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
