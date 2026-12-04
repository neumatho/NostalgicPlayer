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
	/// Colors used by tab controls read from an external theme
	/// </summary>
	internal class ExternalTabColors : ExternalColorsBase, ITabColors
	{
		private readonly ITabColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalTabColors(Dictionary<string, string> colors, ITabColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(ITabColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(BorderColor)] = FormatColor(colors.BorderColor),
				[nameof(BackgroundColor)] = FormatColor(colors.BackgroundColor),
				[nameof(NormalTabBackgroundStartColor)] = FormatColor(colors.NormalTabBackgroundStartColor),
				[nameof(NormalTabBackgroundStopColor)] = FormatColor(colors.NormalTabBackgroundStopColor),
				[nameof(NormalTabTextColor)] = FormatColor(colors.NormalTabTextColor),
				[nameof(HoverTabBackgroundStartColor)] = FormatColor(colors.HoverTabBackgroundStartColor),
				[nameof(HoverTabBackgroundStopColor)] = FormatColor(colors.HoverTabBackgroundStopColor),
				[nameof(HoverTabTextColor)] = FormatColor(colors.HoverTabTextColor),
				[nameof(SelectedTabBackgroundStartColor)] = FormatColor(colors.SelectedTabBackgroundStartColor),
				[nameof(SelectedTabBackgroundStopColor)] = FormatColor(colors.SelectedTabBackgroundStopColor),
				[nameof(SelectedTabTextColor)] = FormatColor(colors.SelectedTabTextColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BorderColor => GetColor(nameof(BorderColor), fallback.BorderColor);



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
		public Color NormalTabBackgroundStartColor => GetColor(nameof(NormalTabBackgroundStartColor), fallback.NormalTabBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTabBackgroundStopColor => GetColor(nameof(NormalTabBackgroundStopColor), fallback.NormalTabBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTabTextColor => GetColor(nameof(NormalTabTextColor), fallback.NormalTabTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverTabBackgroundStartColor => GetColor(nameof(HoverTabBackgroundStartColor), fallback.HoverTabBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverTabBackgroundStopColor => GetColor(nameof(HoverTabBackgroundStopColor), fallback.HoverTabBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverTabTextColor => GetColor(nameof(HoverTabTextColor), fallback.HoverTabTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedTabBackgroundStartColor => GetColor(nameof(SelectedTabBackgroundStartColor), fallback.SelectedTabBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedTabBackgroundStopColor => GetColor(nameof(SelectedTabBackgroundStopColor), fallback.SelectedTabBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedTabTextColor => GetColor(nameof(SelectedTabTextColor), fallback.SelectedTabTextColor);
	}
}
