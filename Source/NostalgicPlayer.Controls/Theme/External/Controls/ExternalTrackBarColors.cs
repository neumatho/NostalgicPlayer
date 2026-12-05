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
	/// Colors used by track bars read from an external theme
	/// </summary>
	internal class ExternalTrackBarColors : ExternalColorsBase, ITrackBarColors
	{
		private readonly ITrackBarColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalTrackBarColors(Dictionary<string, string> colors, ITrackBarColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(ITrackBarColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(NormalTrackBorderColor)] = FormatColor(colors.NormalTrackBorderColor),
				[nameof(NormalTrackBackgroundColor)] = FormatColor(colors.NormalTrackBackgroundColor),
				[nameof(NormalTrackFillStartColor)] = FormatColor(colors.NormalTrackFillStartColor),
				[nameof(NormalTrackFillStopColor)] = FormatColor(colors.NormalTrackFillStopColor),
				[nameof(NormalTickColor)] = FormatColor(colors.NormalTickColor),
				[nameof(NormalThumbBorderColor)] = FormatColor(colors.NormalThumbBorderColor),
				[nameof(NormalThumbBackgroundStartColor)] = FormatColor(colors.NormalThumbBackgroundStartColor),
				[nameof(NormalThumbBackgroundStopColor)] = FormatColor(colors.NormalThumbBackgroundStopColor),
				[nameof(HoverThumbBorderColor)] = FormatColor(colors.HoverThumbBorderColor),
				[nameof(HoverThumbBackgroundStartColor)] = FormatColor(colors.HoverThumbBackgroundStartColor),
				[nameof(HoverThumbBackgroundStopColor)] = FormatColor(colors.HoverThumbBackgroundStopColor),
				[nameof(PressedThumbBorderColor)] = FormatColor(colors.PressedThumbBorderColor),
				[nameof(PressedThumbBackgroundStartColor)] = FormatColor(colors.PressedThumbBackgroundStartColor),
				[nameof(PressedThumbBackgroundStopColor)] = FormatColor(colors.PressedThumbBackgroundStopColor),
				[nameof(FocusedThumbBorderColor)] = FormatColor(colors.FocusedThumbBorderColor),
				[nameof(FocusedThumbBackgroundStartColor)] = FormatColor(colors.FocusedThumbBackgroundStartColor),
				[nameof(FocusedThumbBackgroundStopColor)] = FormatColor(colors.FocusedThumbBackgroundStopColor),
				[nameof(DisabledTrackBorderColor)] = FormatColor(colors.DisabledTrackBorderColor),
				[nameof(DisabledTrackBackgroundColor)] = FormatColor(colors.DisabledTrackBackgroundColor),
				[nameof(DisabledTrackFillStartColor)] = FormatColor(colors.DisabledTrackFillStartColor),
				[nameof(DisabledTrackFillStopColor)] = FormatColor(colors.DisabledTrackFillStopColor),
				[nameof(DisabledTickColor)] = FormatColor(colors.DisabledTickColor),
				[nameof(DisabledThumbBorderColor)] = FormatColor(colors.DisabledThumbBorderColor),
				[nameof(DisabledThumbBackgroundStartColor)] = FormatColor(colors.DisabledThumbBackgroundStartColor),
				[nameof(DisabledThumbBackgroundStopColor)] = FormatColor(colors.DisabledThumbBackgroundStopColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTrackBorderColor => GetColor(nameof(NormalTrackBorderColor), fallback.NormalTrackBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTrackBackgroundColor => GetColor(nameof(NormalTrackBackgroundColor), fallback.NormalTrackBackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTrackFillStartColor => GetColor(nameof(NormalTrackFillStartColor), fallback.NormalTrackFillStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTrackFillStopColor => GetColor(nameof(NormalTrackFillStopColor), fallback.NormalTrackFillStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTickColor => GetColor(nameof(NormalTickColor), fallback.NormalTickColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalThumbBorderColor => GetColor(nameof(NormalThumbBorderColor), fallback.NormalThumbBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalThumbBackgroundStartColor => GetColor(nameof(NormalThumbBackgroundStartColor), fallback.NormalThumbBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalThumbBackgroundStopColor => GetColor(nameof(NormalThumbBackgroundStopColor), fallback.NormalThumbBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverThumbBorderColor => GetColor(nameof(HoverThumbBorderColor), fallback.HoverThumbBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverThumbBackgroundStartColor => GetColor(nameof(HoverThumbBackgroundStartColor), fallback.HoverThumbBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverThumbBackgroundStopColor => GetColor(nameof(HoverThumbBackgroundStopColor), fallback.HoverThumbBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedThumbBorderColor => GetColor(nameof(PressedThumbBorderColor), fallback.PressedThumbBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedThumbBackgroundStartColor => GetColor(nameof(PressedThumbBackgroundStartColor), fallback.PressedThumbBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedThumbBackgroundStopColor => GetColor(nameof(PressedThumbBackgroundStopColor), fallback.PressedThumbBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedThumbBorderColor => GetColor(nameof(FocusedThumbBorderColor), fallback.FocusedThumbBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedThumbBackgroundStartColor => GetColor(nameof(FocusedThumbBackgroundStartColor), fallback.FocusedThumbBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedThumbBackgroundStopColor => GetColor(nameof(FocusedThumbBackgroundStopColor), fallback.FocusedThumbBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTrackBorderColor => GetColor(nameof(DisabledTrackBorderColor), fallback.DisabledTrackBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTrackBackgroundColor => GetColor(nameof(DisabledTrackBackgroundColor), fallback.DisabledTrackBackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTrackFillStartColor => GetColor(nameof(DisabledTrackFillStartColor), fallback.DisabledTrackFillStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTrackFillStopColor => GetColor(nameof(DisabledTrackFillStopColor), fallback.DisabledTrackFillStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTickColor => GetColor(nameof(DisabledTickColor), fallback.DisabledTickColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledThumbBorderColor => GetColor(nameof(DisabledThumbBorderColor), fallback.DisabledThumbBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledThumbBackgroundStartColor => GetColor(nameof(DisabledThumbBackgroundStartColor), fallback.DisabledThumbBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledThumbBackgroundStopColor => GetColor(nameof(DisabledThumbBackgroundStopColor), fallback.DisabledThumbBackgroundStopColor);
	}
}
