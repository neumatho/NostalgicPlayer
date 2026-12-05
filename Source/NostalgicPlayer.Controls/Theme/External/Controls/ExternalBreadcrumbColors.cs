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
	/// Colors used by breadcrumb controls read from an external theme
	/// </summary>
	internal class ExternalBreadcrumbColors : ExternalColorsBase, IBreadcrumbColors
	{
		private readonly IBreadcrumbColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalBreadcrumbColors(Dictionary<string, string> colors, IBreadcrumbColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IBreadcrumbColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(TextColor)] = FormatColor(colors.TextColor),
				[nameof(HoverTextColor)] = FormatColor(colors.HoverTextColor),
				[nameof(PressedTextColor)] = FormatColor(colors.PressedTextColor),
				[nameof(CurrentTextColor)] = FormatColor(colors.CurrentTextColor),
				[nameof(DisabledTextColor)] = FormatColor(colors.DisabledTextColor),
				[nameof(SeparatorColor)] = FormatColor(colors.SeparatorColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color TextColor => GetColor(nameof(TextColor), fallback.TextColor);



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
		public Color PressedTextColor => GetColor(nameof(PressedTextColor), fallback.PressedTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CurrentTextColor => GetColor(nameof(CurrentTextColor), fallback.CurrentTextColor);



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
		public Color SeparatorColor => GetColor(nameof(SeparatorColor), fallback.SeparatorColor);
	}
}
