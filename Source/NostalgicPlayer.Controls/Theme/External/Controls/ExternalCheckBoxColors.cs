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
	/// Colors used by check boxes read from an external theme
	/// </summary>
	internal class ExternalCheckBoxColors : ExternalColorsBase, ICheckBoxColors
	{
		private readonly ICheckBoxColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalCheckBoxColors(Dictionary<string, string> colors, ICheckBoxColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(ICheckBoxColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(NormalBorderColor)] = FormatColor(colors.NormalBorderColor),
				[nameof(NormalBackgroundStartColor)] = FormatColor(colors.NormalBackgroundStartColor),
				[nameof(NormalBackgroundStopColor)] = FormatColor(colors.NormalBackgroundStopColor),
				[nameof(NormalCheckMarkColor)] = FormatColor(colors.NormalCheckMarkColor),
				[nameof(NormalTextColor)] = FormatColor(colors.NormalTextColor),
				[nameof(HoverBorderColor)] = FormatColor(colors.HoverBorderColor),
				[nameof(HoverBackgroundStartColor)] = FormatColor(colors.HoverBackgroundStartColor),
				[nameof(HoverBackgroundStopColor)] = FormatColor(colors.HoverBackgroundStopColor),
				[nameof(HoverCheckMarkColor)] = FormatColor(colors.HoverCheckMarkColor),
				[nameof(HoverTextColor)] = FormatColor(colors.HoverTextColor),
				[nameof(PressedBorderColor)] = FormatColor(colors.PressedBorderColor),
				[nameof(PressedBackgroundStartColor)] = FormatColor(colors.PressedBackgroundStartColor),
				[nameof(PressedBackgroundStopColor)] = FormatColor(colors.PressedBackgroundStopColor),
				[nameof(PressedCheckMarkColor)] = FormatColor(colors.PressedCheckMarkColor),
				[nameof(PressedTextColor)] = FormatColor(colors.PressedTextColor),
				[nameof(FocusedBorderColor)] = FormatColor(colors.FocusedBorderColor),
				[nameof(FocusedBackgroundStartColor)] = FormatColor(colors.FocusedBackgroundStartColor),
				[nameof(FocusedBackgroundStopColor)] = FormatColor(colors.FocusedBackgroundStopColor),
				[nameof(FocusedCheckMarkColor)] = FormatColor(colors.FocusedCheckMarkColor),
				[nameof(FocusedTextColor)] = FormatColor(colors.FocusedTextColor),
				[nameof(DisabledBorderColor)] = FormatColor(colors.DisabledBorderColor),
				[nameof(DisabledBackgroundStartColor)] = FormatColor(colors.DisabledBackgroundStartColor),
				[nameof(DisabledBackgroundStopColor)] = FormatColor(colors.DisabledBackgroundStopColor),
				[nameof(DisabledCheckMarkColor)] = FormatColor(colors.DisabledCheckMarkColor),
				[nameof(DisabledTextColor)] = FormatColor(colors.DisabledTextColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBorderColor => GetColor(nameof(NormalBorderColor), fallback.NormalBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStartColor => GetColor(nameof(NormalBackgroundStartColor), fallback.NormalBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStopColor => GetColor(nameof(NormalBackgroundStopColor), fallback.NormalBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalCheckMarkColor => GetColor(nameof(NormalCheckMarkColor), fallback.NormalCheckMarkColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTextColor => GetColor(nameof(NormalTextColor), fallback.NormalTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverBorderColor => GetColor(nameof(HoverBorderColor), fallback.HoverBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverBackgroundStartColor => GetColor(nameof(HoverBackgroundStartColor), fallback.HoverBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverBackgroundStopColor => GetColor(nameof(HoverBackgroundStopColor), fallback.HoverBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverCheckMarkColor => GetColor(nameof(HoverCheckMarkColor), fallback.HoverCheckMarkColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverTextColor => GetColor(nameof(HoverTextColor), fallback.HoverTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedBorderColor => GetColor(nameof(PressedBorderColor), fallback.PressedBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedBackgroundStartColor => GetColor(nameof(PressedBackgroundStartColor), fallback.PressedBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedBackgroundStopColor => GetColor(nameof(PressedBackgroundStopColor), fallback.PressedBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedCheckMarkColor => GetColor(nameof(PressedCheckMarkColor), fallback.PressedCheckMarkColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedTextColor => GetColor(nameof(PressedTextColor), fallback.PressedTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedBorderColor => GetColor(nameof(FocusedBorderColor), fallback.FocusedBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedBackgroundStartColor => GetColor(nameof(FocusedBackgroundStartColor), fallback.FocusedBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedBackgroundStopColor => GetColor(nameof(FocusedBackgroundStopColor), fallback.FocusedBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedCheckMarkColor => GetColor(nameof(FocusedCheckMarkColor), fallback.FocusedCheckMarkColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedTextColor => GetColor(nameof(FocusedTextColor), fallback.FocusedTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBorderColor => GetColor(nameof(DisabledBorderColor), fallback.DisabledBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStartColor => GetColor(nameof(DisabledBackgroundStartColor), fallback.DisabledBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStopColor => GetColor(nameof(DisabledBackgroundStopColor), fallback.DisabledBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledCheckMarkColor => GetColor(nameof(DisabledCheckMarkColor), fallback.DisabledCheckMarkColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTextColor => GetColor(nameof(DisabledTextColor), fallback.DisabledTextColor);
	}
}
