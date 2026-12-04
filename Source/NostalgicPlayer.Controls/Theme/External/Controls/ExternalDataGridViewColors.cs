/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.External.Controls
{
	/// <summary>
	/// Colors used by DataGridView read from an external theme
	/// </summary>
	internal class ExternalDataGridViewColors : ExternalColorsBase, IDataGridViewColors
	{
		private readonly IDataGridViewColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalDataGridViewColors(Dictionary<string, string> colors, IDataGridViewColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IDataGridViewColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(BackgroundColor)] = FormatColor(colors.BackgroundColor),
				[nameof(NormalHeaderBorderColor)] = FormatColor(colors.NormalHeaderBorderColor),
				[nameof(NormalHeaderBackgroundStartColor)] = FormatColor(colors.NormalHeaderBackgroundStartColor),
				[nameof(NormalHeaderBackgroundStopColor)] = FormatColor(colors.NormalHeaderBackgroundStopColor),
				[nameof(NormalHeaderTextColor)] = FormatColor(colors.NormalHeaderTextColor),
				[nameof(PressedHeaderBorderColor)] = FormatColor(colors.PressedHeaderBorderColor),
				[nameof(PressedHeaderBackgroundStartColor)] = FormatColor(colors.PressedHeaderBackgroundStartColor),
				[nameof(PressedHeaderBackgroundStopColor)] = FormatColor(colors.PressedHeaderBackgroundStopColor),
				[nameof(PressedHeaderTextColor)] = FormatColor(colors.PressedHeaderTextColor),
				[nameof(NormalCellBackgroundStartColor)] = FormatColor(colors.NormalCellBackgroundStartColor),
				[nameof(NormalCellBackgroundMiddleColor)] = FormatColor(colors.NormalCellBackgroundMiddleColor),
				[nameof(NormalCellBackgroundStopColor)] = FormatColor(colors.NormalCellBackgroundStopColor),
				[nameof(NormalCellTextColor)] = FormatColor(colors.NormalCellTextColor),
				[nameof(NormalCellLinkColor)] = FormatColor(colors.NormalCellLinkColor),
				[nameof(NormalCellHighlightTextColor)] = FormatColor(colors.NormalCellHighlightTextColor),
				[nameof(SelectedCellBackgroundStartColor)] = FormatColor(colors.SelectedCellBackgroundStartColor),
				[nameof(SelectedCellBackgroundMiddleColor)] = FormatColor(colors.SelectedCellBackgroundMiddleColor),
				[nameof(SelectedCellBackgroundStopColor)] = FormatColor(colors.SelectedCellBackgroundStopColor),
				[nameof(SelectedCellTextColor)] = FormatColor(colors.SelectedCellTextColor),
				[nameof(SelectedCellLinkColor)] = FormatColor(colors.SelectedCellLinkColor),
				[nameof(SelectedCellHighlightTextColor)] = FormatColor(colors.SelectedCellHighlightTextColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BackgroundColor => GetColor(nameof(BackgroundColor), fallback.BackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalHeaderBorderColor => GetColor(nameof(NormalHeaderBorderColor), fallback.NormalHeaderBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalHeaderBackgroundStartColor => GetColor(nameof(NormalHeaderBackgroundStartColor), fallback.NormalHeaderBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalHeaderBackgroundStopColor => GetColor(nameof(NormalHeaderBackgroundStopColor), fallback.NormalHeaderBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalHeaderTextColor => GetColor(nameof(NormalHeaderTextColor), fallback.NormalHeaderTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderBorderColor => GetColor(nameof(PressedHeaderBorderColor), fallback.PressedHeaderBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderBackgroundStartColor => GetColor(nameof(PressedHeaderBackgroundStartColor), fallback.PressedHeaderBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderBackgroundStopColor => GetColor(nameof(PressedHeaderBackgroundStopColor), fallback.PressedHeaderBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedHeaderTextColor => GetColor(nameof(PressedHeaderTextColor), fallback.PressedHeaderTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellBackgroundStartColor => GetColor(nameof(NormalCellBackgroundStartColor), fallback.NormalCellBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellBackgroundMiddleColor => GetColor(nameof(NormalCellBackgroundMiddleColor), fallback.NormalCellBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellBackgroundStopColor => GetColor(nameof(NormalCellBackgroundStopColor), fallback.NormalCellBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellTextColor => GetColor(nameof(NormalCellTextColor), fallback.NormalCellTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellLinkColor => GetColor(nameof(NormalCellLinkColor), fallback.NormalCellLinkColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCellHighlightTextColor => GetColor(nameof(NormalCellHighlightTextColor), fallback.NormalCellHighlightTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellBackgroundStartColor => GetColor(nameof(SelectedCellBackgroundStartColor), fallback.SelectedCellBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellBackgroundMiddleColor => GetColor(nameof(SelectedCellBackgroundMiddleColor), fallback.SelectedCellBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellBackgroundStopColor => GetColor(nameof(SelectedCellBackgroundStopColor), fallback.SelectedCellBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellTextColor => GetColor(nameof(SelectedCellTextColor), fallback.SelectedCellTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellLinkColor => GetColor(nameof(SelectedCellLinkColor), fallback.SelectedCellLinkColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedCellHighlightTextColor => GetColor(nameof(SelectedCellHighlightTextColor), fallback.SelectedCellHighlightTextColor);
	}
}
