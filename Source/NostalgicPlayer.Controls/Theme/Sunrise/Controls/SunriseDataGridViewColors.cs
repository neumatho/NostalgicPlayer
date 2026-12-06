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
	/// Sunrise theme colors for DataGridView
	/// </summary>
	internal class SunriseDataGridViewColors : IDataGridViewColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(255, 251, 246);

		private static readonly Color normalHeaderBorderColor = Color.FromArgb(215, 150, 120);
		private static readonly Color normalHeaderBackgroundStartColor = Color.FromArgb(255, 242, 228);
		private static readonly Color normalHeaderBackgroundStopColor = Color.FromArgb(250, 220, 195);
		private static readonly Color normalHeaderTextColor = Color.FromArgb(80, 30, 40);

		private static readonly Color pressedHeaderBorderColor = Color.FromArgb(215, 150, 120);
		private static readonly Color pressedHeaderBackgroundStartColor = Color.FromArgb(245, 195, 160);
		private static readonly Color pressedHeaderBackgroundStopColor = Color.FromArgb(255, 242, 228);
		private static readonly Color pressedHeaderTextColor = Color.FromArgb(80, 30, 40);

		private static readonly Color normalCellLinkColor = Color.FromArgb(210, 80, 70);
		private static readonly Color selectedCellLinkColor = Color.FromArgb(210, 80, 70);

		private static readonly Color normalCellHighlightTextColor = Color.FromArgb(200, 110, 0);
		private static readonly Color selectedCellHighlightTextColor = Color.FromArgb(200, 110, 0);

		private readonly IListItemColors listItemColors = new SunriseListItemColors();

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
		public Color NormalHeaderBorderColor => normalHeaderBorderColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalHeaderBackgroundStartColor => normalHeaderBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalHeaderBackgroundStopColor => normalHeaderBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalHeaderTextColor => normalHeaderTextColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderBorderColor => pressedHeaderBorderColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderBackgroundStartColor => pressedHeaderBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderBackgroundStopColor => pressedHeaderBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderTextColor => pressedHeaderTextColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellBackgroundStartColor => listItemColors.NormalBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellBackgroundMiddleColor => listItemColors.NormalBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellBackgroundStopColor => listItemColors.NormalBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellTextColor => listItemColors.NormalTextColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellLinkColor => normalCellLinkColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalCellHighlightTextColor => normalCellHighlightTextColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellBackgroundStartColor => listItemColors.SelectedBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellBackgroundMiddleColor => listItemColors.SelectedBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellBackgroundStopColor => listItemColors.SelectedBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellTextColor => listItemColors.SelectedTextColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellLinkColor => selectedCellLinkColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color SelectedCellHighlightTextColor => selectedCellHighlightTextColor;
	}
}
