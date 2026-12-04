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
	/// Colors used by combo boxes read from an external theme
	/// </summary>
	internal class ExternalComboBoxColors : ExternalColorsBase, IComboBoxColors
	{
		private readonly IComboBoxColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalComboBoxColors(Dictionary<string, string> colors, IComboBoxColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IComboBoxColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(NormalBorderColor)] = FormatColor(colors.NormalBorderColor),
				[nameof(NormalBackgroundColor)] = FormatColor(colors.NormalBackgroundColor),
				[nameof(NormalTextColor)] = FormatColor(colors.NormalTextColor),
				[nameof(NormalArrowButtonBorderColor)] = FormatColor(colors.NormalArrowButtonBorderColor),
				[nameof(NormalArrowButtonBackgroundStartColor)] = FormatColor(colors.NormalArrowButtonBackgroundStartColor),
				[nameof(NormalArrowButtonBackgroundStopColor)] = FormatColor(colors.NormalArrowButtonBackgroundStopColor),
				[nameof(NormalArrowColor)] = FormatColor(colors.NormalArrowColor),
				[nameof(HoverBorderColor)] = FormatColor(colors.HoverBorderColor),
				[nameof(HoverBackgroundColor)] = FormatColor(colors.HoverBackgroundColor),
				[nameof(HoverTextColor)] = FormatColor(colors.HoverTextColor),
				[nameof(HoverArrowButtonBorderColor)] = FormatColor(colors.HoverArrowButtonBorderColor),
				[nameof(HoverArrowButtonBackgroundStartColor)] = FormatColor(colors.HoverArrowButtonBackgroundStartColor),
				[nameof(HoverArrowButtonBackgroundStopColor)] = FormatColor(colors.HoverArrowButtonBackgroundStopColor),
				[nameof(HoverArrowColor)] = FormatColor(colors.HoverArrowColor),
				[nameof(PressedBorderColor)] = FormatColor(colors.PressedBorderColor),
				[nameof(PressedBackgroundColor)] = FormatColor(colors.PressedBackgroundColor),
				[nameof(PressedTextColor)] = FormatColor(colors.PressedTextColor),
				[nameof(PressedArrowButtonBorderColor)] = FormatColor(colors.PressedArrowButtonBorderColor),
				[nameof(PressedArrowButtonBackgroundStartColor)] = FormatColor(colors.PressedArrowButtonBackgroundStartColor),
				[nameof(PressedArrowButtonBackgroundStopColor)] = FormatColor(colors.PressedArrowButtonBackgroundStopColor),
				[nameof(PressedArrowColor)] = FormatColor(colors.PressedArrowColor),
				[nameof(FocusedBorderColor)] = FormatColor(colors.FocusedBorderColor),
				[nameof(FocusedBackgroundColor)] = FormatColor(colors.FocusedBackgroundColor),
				[nameof(FocusedTextColor)] = FormatColor(colors.FocusedTextColor),
				[nameof(FocusedArrowButtonBorderColor)] = FormatColor(colors.FocusedArrowButtonBorderColor),
				[nameof(FocusedArrowButtonBackgroundStartColor)] = FormatColor(colors.FocusedArrowButtonBackgroundStartColor),
				[nameof(FocusedArrowButtonBackgroundStopColor)] = FormatColor(colors.FocusedArrowButtonBackgroundStopColor),
				[nameof(FocusedArrowColor)] = FormatColor(colors.FocusedArrowColor),
				[nameof(DisabledBorderColor)] = FormatColor(colors.DisabledBorderColor),
				[nameof(DisabledBackgroundColor)] = FormatColor(colors.DisabledBackgroundColor),
				[nameof(DisabledTextColor)] = FormatColor(colors.DisabledTextColor),
				[nameof(DisabledArrowButtonBorderColor)] = FormatColor(colors.DisabledArrowButtonBorderColor),
				[nameof(DisabledArrowButtonBackgroundStartColor)] = FormatColor(colors.DisabledArrowButtonBackgroundStartColor),
				[nameof(DisabledArrowButtonBackgroundStopColor)] = FormatColor(colors.DisabledArrowButtonBackgroundStopColor),
				[nameof(DisabledArrowColor)] = FormatColor(colors.DisabledArrowColor),
				[nameof(NormalDropDownBackgroundStartColor)] = FormatColor(colors.NormalDropDownBackgroundStartColor),
				[nameof(NormalDropDownBackgroundMiddleColor)] = FormatColor(colors.NormalDropDownBackgroundMiddleColor),
				[nameof(NormalDropDownBackgroundStopColor)] = FormatColor(colors.NormalDropDownBackgroundStopColor),
				[nameof(NormalDropDownTextColor)] = FormatColor(colors.NormalDropDownTextColor),
				[nameof(SelectedDropDownBackgroundStartColor)] = FormatColor(colors.SelectedDropDownBackgroundStartColor),
				[nameof(SelectedDropDownBackgroundMiddleColor)] = FormatColor(colors.SelectedDropDownBackgroundMiddleColor),
				[nameof(SelectedDropDownBackgroundStopColor)] = FormatColor(colors.SelectedDropDownBackgroundStopColor),
				[nameof(SelectedDropDownTextColor)] = FormatColor(colors.SelectedDropDownTextColor),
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
		public Color NormalBackgroundColor => GetColor(nameof(NormalBackgroundColor), fallback.NormalBackgroundColor);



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
		public Color NormalArrowButtonBorderColor => GetColor(nameof(NormalArrowButtonBorderColor), fallback.NormalArrowButtonBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalArrowButtonBackgroundStartColor => GetColor(nameof(NormalArrowButtonBackgroundStartColor), fallback.NormalArrowButtonBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalArrowButtonBackgroundStopColor => GetColor(nameof(NormalArrowButtonBackgroundStopColor), fallback.NormalArrowButtonBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalArrowColor => GetColor(nameof(NormalArrowColor), fallback.NormalArrowColor);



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
		public Color HoverBackgroundColor => GetColor(nameof(HoverBackgroundColor), fallback.HoverBackgroundColor);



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
		public Color HoverArrowButtonBorderColor => GetColor(nameof(HoverArrowButtonBorderColor), fallback.HoverArrowButtonBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverArrowButtonBackgroundStartColor => GetColor(nameof(HoverArrowButtonBackgroundStartColor), fallback.HoverArrowButtonBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverArrowButtonBackgroundStopColor => GetColor(nameof(HoverArrowButtonBackgroundStopColor), fallback.HoverArrowButtonBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverArrowColor => GetColor(nameof(HoverArrowColor), fallback.HoverArrowColor);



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
		public Color PressedBackgroundColor => GetColor(nameof(PressedBackgroundColor), fallback.PressedBackgroundColor);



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
		public Color PressedArrowButtonBorderColor => GetColor(nameof(PressedArrowButtonBorderColor), fallback.PressedArrowButtonBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedArrowButtonBackgroundStartColor => GetColor(nameof(PressedArrowButtonBackgroundStartColor), fallback.PressedArrowButtonBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedArrowButtonBackgroundStopColor => GetColor(nameof(PressedArrowButtonBackgroundStopColor), fallback.PressedArrowButtonBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedArrowColor => GetColor(nameof(PressedArrowColor), fallback.PressedArrowColor);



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
		public Color FocusedBackgroundColor => GetColor(nameof(FocusedBackgroundColor), fallback.FocusedBackgroundColor);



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
		public Color FocusedArrowButtonBorderColor => GetColor(nameof(FocusedArrowButtonBorderColor), fallback.FocusedArrowButtonBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedArrowButtonBackgroundStartColor => GetColor(nameof(FocusedArrowButtonBackgroundStartColor), fallback.FocusedArrowButtonBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedArrowButtonBackgroundStopColor => GetColor(nameof(FocusedArrowButtonBackgroundStopColor), fallback.FocusedArrowButtonBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FocusedArrowColor => GetColor(nameof(FocusedArrowColor), fallback.FocusedArrowColor);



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
		public Color DisabledBackgroundColor => GetColor(nameof(DisabledBackgroundColor), fallback.DisabledBackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTextColor => GetColor(nameof(DisabledTextColor), fallback.DisabledTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledArrowButtonBorderColor => GetColor(nameof(DisabledArrowButtonBorderColor), fallback.DisabledArrowButtonBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledArrowButtonBackgroundStartColor => GetColor(nameof(DisabledArrowButtonBackgroundStartColor), fallback.DisabledArrowButtonBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledArrowButtonBackgroundStopColor => GetColor(nameof(DisabledArrowButtonBackgroundStopColor), fallback.DisabledArrowButtonBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledArrowColor => GetColor(nameof(DisabledArrowColor), fallback.DisabledArrowColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownBackgroundStartColor => GetColor(nameof(NormalDropDownBackgroundStartColor), fallback.NormalDropDownBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownBackgroundMiddleColor => GetColor(nameof(NormalDropDownBackgroundMiddleColor), fallback.NormalDropDownBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownBackgroundStopColor => GetColor(nameof(NormalDropDownBackgroundStopColor), fallback.NormalDropDownBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownTextColor => GetColor(nameof(NormalDropDownTextColor), fallback.NormalDropDownTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedDropDownBackgroundStartColor => GetColor(nameof(SelectedDropDownBackgroundStartColor), fallback.SelectedDropDownBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedDropDownBackgroundMiddleColor => GetColor(nameof(SelectedDropDownBackgroundMiddleColor), fallback.SelectedDropDownBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedDropDownBackgroundStopColor => GetColor(nameof(SelectedDropDownBackgroundStopColor), fallback.SelectedDropDownBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedDropDownTextColor => GetColor(nameof(SelectedDropDownTextColor), fallback.SelectedDropDownTextColor);
	}
}
