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
	/// Colors used by menu strips read from an external theme
	/// </summary>
	internal class ExternalMenuStripColors : ExternalColorsBase, IMenuStripColors
	{
		private readonly IMenuStripColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalMenuStripColors(Dictionary<string, string> colors, IMenuStripColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IMenuStripColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(MenuBarBackgroundColor)] = FormatColor(colors.MenuBarBackgroundColor),
				[nameof(NormalMenuBarItemBorderColor)] = FormatColor(colors.NormalMenuBarItemBorderColor),
				[nameof(NormalMenuBarItemBackgroundStartColor)] = FormatColor(colors.NormalMenuBarItemBackgroundStartColor),
				[nameof(NormalMenuBarItemBackgroundStopColor)] = FormatColor(colors.NormalMenuBarItemBackgroundStopColor),
				[nameof(NormalMenuBarItemTextColor)] = FormatColor(colors.NormalMenuBarItemTextColor),
				[nameof(HoverMenuBarItemBorderColor)] = FormatColor(colors.HoverMenuBarItemBorderColor),
				[nameof(HoverMenuBarItemBackgroundStartColor)] = FormatColor(colors.HoverMenuBarItemBackgroundStartColor),
				[nameof(HoverMenuBarItemBackgroundStopColor)] = FormatColor(colors.HoverMenuBarItemBackgroundStopColor),
				[nameof(HoverMenuBarItemTextColor)] = FormatColor(colors.HoverMenuBarItemTextColor),
				[nameof(OpenMenuBarItemBorderColor)] = FormatColor(colors.OpenMenuBarItemBorderColor),
				[nameof(OpenMenuBarItemBackgroundStartColor)] = FormatColor(colors.OpenMenuBarItemBackgroundStartColor),
				[nameof(OpenMenuBarItemBackgroundStopColor)] = FormatColor(colors.OpenMenuBarItemBackgroundStopColor),
				[nameof(OpenMenuBarItemTextColor)] = FormatColor(colors.OpenMenuBarItemTextColor),
				[nameof(DropDownBorderColor)] = FormatColor(colors.DropDownBorderColor),
				[nameof(DropDownSeparatorColor)] = FormatColor(colors.DropDownSeparatorColor),
				[nameof(NormalDropDownItemBackgroundStartColor)] = FormatColor(colors.NormalDropDownItemBackgroundStartColor),
				[nameof(NormalDropDownItemBackgroundMiddleColor)] = FormatColor(colors.NormalDropDownItemBackgroundMiddleColor),
				[nameof(NormalDropDownItemBackgroundStopColor)] = FormatColor(colors.NormalDropDownItemBackgroundStopColor),
				[nameof(NormalDropDownItemTextColor)] = FormatColor(colors.NormalDropDownItemTextColor),
				[nameof(HoverDropDownItemBackgroundStartColor)] = FormatColor(colors.HoverDropDownItemBackgroundStartColor),
				[nameof(HoverDropDownItemBackgroundMiddleColor)] = FormatColor(colors.HoverDropDownItemBackgroundMiddleColor),
				[nameof(HoverDropDownItemBackgroundStopColor)] = FormatColor(colors.HoverDropDownItemBackgroundStopColor),
				[nameof(HoverDropDownItemTextColor)] = FormatColor(colors.HoverDropDownItemTextColor),
				[nameof(DisabledDropDownItemBackgroundStartColor)] = FormatColor(colors.DisabledDropDownItemBackgroundStartColor),
				[nameof(DisabledDropDownItemBackgroundMiddleColor)] = FormatColor(colors.DisabledDropDownItemBackgroundMiddleColor),
				[nameof(DisabledDropDownItemBackgroundStopColor)] = FormatColor(colors.DisabledDropDownItemBackgroundStopColor),
				[nameof(DisabledDropDownItemTextColor)] = FormatColor(colors.DisabledDropDownItemTextColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MenuBarBackgroundColor => GetColor(nameof(MenuBarBackgroundColor), fallback.MenuBarBackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemBorderColor => GetColor(nameof(NormalMenuBarItemBorderColor), fallback.NormalMenuBarItemBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemBackgroundStartColor => GetColor(nameof(NormalMenuBarItemBackgroundStartColor), fallback.NormalMenuBarItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemBackgroundStopColor => GetColor(nameof(NormalMenuBarItemBackgroundStopColor), fallback.NormalMenuBarItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemTextColor => GetColor(nameof(NormalMenuBarItemTextColor), fallback.NormalMenuBarItemTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemBorderColor => GetColor(nameof(HoverMenuBarItemBorderColor), fallback.HoverMenuBarItemBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemBackgroundStartColor => GetColor(nameof(HoverMenuBarItemBackgroundStartColor), fallback.HoverMenuBarItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemBackgroundStopColor => GetColor(nameof(HoverMenuBarItemBackgroundStopColor), fallback.HoverMenuBarItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemTextColor => GetColor(nameof(HoverMenuBarItemTextColor), fallback.HoverMenuBarItemTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemBorderColor => GetColor(nameof(OpenMenuBarItemBorderColor), fallback.OpenMenuBarItemBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemBackgroundStartColor => GetColor(nameof(OpenMenuBarItemBackgroundStartColor), fallback.OpenMenuBarItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemBackgroundStopColor => GetColor(nameof(OpenMenuBarItemBackgroundStopColor), fallback.OpenMenuBarItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemTextColor => GetColor(nameof(OpenMenuBarItemTextColor), fallback.OpenMenuBarItemTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DropDownBorderColor => GetColor(nameof(DropDownBorderColor), fallback.DropDownBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DropDownSeparatorColor => GetColor(nameof(DropDownSeparatorColor), fallback.DropDownSeparatorColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemBackgroundStartColor => GetColor(nameof(NormalDropDownItemBackgroundStartColor), fallback.NormalDropDownItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemBackgroundMiddleColor => GetColor(nameof(NormalDropDownItemBackgroundMiddleColor), fallback.NormalDropDownItemBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemBackgroundStopColor => GetColor(nameof(NormalDropDownItemBackgroundStopColor), fallback.NormalDropDownItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemTextColor => GetColor(nameof(NormalDropDownItemTextColor), fallback.NormalDropDownItemTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemBackgroundStartColor => GetColor(nameof(HoverDropDownItemBackgroundStartColor), fallback.HoverDropDownItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemBackgroundMiddleColor => GetColor(nameof(HoverDropDownItemBackgroundMiddleColor), fallback.HoverDropDownItemBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemBackgroundStopColor => GetColor(nameof(HoverDropDownItemBackgroundStopColor), fallback.HoverDropDownItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemTextColor => GetColor(nameof(HoverDropDownItemTextColor), fallback.HoverDropDownItemTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemBackgroundStartColor => GetColor(nameof(DisabledDropDownItemBackgroundStartColor), fallback.DisabledDropDownItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemBackgroundMiddleColor => GetColor(nameof(DisabledDropDownItemBackgroundMiddleColor), fallback.DisabledDropDownItemBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemBackgroundStopColor => GetColor(nameof(DisabledDropDownItemBackgroundStopColor), fallback.DisabledDropDownItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemTextColor => GetColor(nameof(DisabledDropDownItemTextColor), fallback.DisabledDropDownItemTextColor);
	}
}
