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
	/// Midnight steel theme colors for DataGridView
	/// </summary>
	internal class MidnightSteelDataGridViewColors : IDataGridViewColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(26, 28, 42);

		private static readonly Color normalHeaderBorderColor = Color.FromArgb(54, 60, 79);
		private static readonly Color normalHeaderBackgroundStartColor = Color.FromArgb(80, 92, 110);
		private static readonly Color normalHeaderBackgroundStopColor = Color.FromArgb(42, 49, 62);
		private static readonly Color normalHeaderTextColor = Color.FromArgb(210, 224, 240);

		private static readonly Color pressedHeaderBorderColor = Color.FromArgb(54, 60, 79);
		private static readonly Color pressedHeaderBackgroundStartColor = Color.FromArgb(31, 34, 48);
		private static readonly Color pressedHeaderBackgroundStopColor = Color.FromArgb(42, 48, 64);
		private static readonly Color pressedHeaderTextColor = Color.FromArgb(210, 224, 240);

		private static readonly Color normalCellLinkColor = Color.FromArgb(120, 215, 240);
		private static readonly Color selectedCellLinkColor = Color.FromArgb(170, 225, 245);

		private static readonly Color normalCellHighlightTextColor = Color.FromArgb(255, 200, 90);
		private static readonly Color selectedCellHighlightTextColor = Color.FromArgb(255, 210, 120);

		private readonly IListItemColors listItemColors = new MidnightSteelListItemColors();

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
