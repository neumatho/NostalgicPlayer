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
	/// Colors used by RichText views read from an external theme
	/// </summary>
	internal class ExternalRichTextViewColors : ExternalColorsBase, IRichTextViewColors
	{
		private readonly IRichTextViewColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalRichTextViewColors(Dictionary<string, string> colors, IRichTextViewColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IRichTextViewColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(NormalBorderColor)] = FormatColor(colors.NormalBorderColor),
				[nameof(NormalBackgroundColor)] = FormatColor(colors.NormalBackgroundColor),
				[nameof(NormalTextColor)] = FormatColor(colors.NormalTextColor),
				[nameof(HoverBorderColor)] = FormatColor(colors.HoverBorderColor),
				[nameof(HoverBackgroundColor)] = FormatColor(colors.HoverBackgroundColor),
				[nameof(HoverTextColor)] = FormatColor(colors.HoverTextColor),
				[nameof(FocusedBorderColor)] = FormatColor(colors.FocusedBorderColor),
				[nameof(FocusedBackgroundColor)] = FormatColor(colors.FocusedBackgroundColor),
				[nameof(FocusedTextColor)] = FormatColor(colors.FocusedTextColor),
				[nameof(DisabledBorderColor)] = FormatColor(colors.DisabledBorderColor),
				[nameof(DisabledBackgroundColor)] = FormatColor(colors.DisabledBackgroundColor),
				[nameof(DisabledTextColor)] = FormatColor(colors.DisabledTextColor),
				[nameof(SelectedTextBackgroundColor)] = FormatColor(colors.SelectedTextBackgroundColor),
				[nameof(SelectedTextColor)] = FormatColor(colors.SelectedTextColor),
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
		public Color SelectedTextBackgroundColor => GetColor(nameof(SelectedTextBackgroundColor), fallback.SelectedTextBackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedTextColor => GetColor(nameof(SelectedTextColor), fallback.SelectedTextColor);
	}
}
