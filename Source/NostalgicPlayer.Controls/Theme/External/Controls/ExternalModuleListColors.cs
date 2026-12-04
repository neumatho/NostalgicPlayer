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
	/// Colors used by module list control read from an external theme
	/// </summary>
	internal class ExternalModuleListColors : ExternalColorsBase, IModuleListColors
	{
		private readonly IModuleListColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalModuleListColors(Dictionary<string, string> colors, IModuleListColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IModuleListColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(BackgroundColor)] = FormatColor(colors.BackgroundColor),
				[nameof(DropLineColor)] = FormatColor(colors.DropLineColor),
				[nameof(NormalItemBackgroundStartColor)] = FormatColor(colors.NormalItemBackgroundStartColor),
				[nameof(NormalItemBackgroundMiddleColor)] = FormatColor(colors.NormalItemBackgroundMiddleColor),
				[nameof(NormalItemBackgroundStopColor)] = FormatColor(colors.NormalItemBackgroundStopColor),
				[nameof(NormalItemTextColor)] = FormatColor(colors.NormalItemTextColor),
				[nameof(NormalItemSubSongColor)] = FormatColor(colors.NormalItemSubSongColor),
				[nameof(SelectedItemBackgroundStartColor)] = FormatColor(colors.SelectedItemBackgroundStartColor),
				[nameof(SelectedItemBackgroundMiddleColor)] = FormatColor(colors.SelectedItemBackgroundMiddleColor),
				[nameof(SelectedItemBackgroundStopColor)] = FormatColor(colors.SelectedItemBackgroundStopColor),
				[nameof(SelectedItemTextColor)] = FormatColor(colors.SelectedItemTextColor),
				[nameof(SelectedItemSubSongColor)] = FormatColor(colors.SelectedItemSubSongColor),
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
		public Color DropLineColor => GetColor(nameof(DropLineColor), fallback.DropLineColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalItemBackgroundStartColor => GetColor(nameof(NormalItemBackgroundStartColor), fallback.NormalItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalItemBackgroundMiddleColor => GetColor(nameof(NormalItemBackgroundMiddleColor), fallback.NormalItemBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalItemBackgroundStopColor => GetColor(nameof(NormalItemBackgroundStopColor), fallback.NormalItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalItemTextColor => GetColor(nameof(NormalItemTextColor), fallback.NormalItemTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalItemSubSongColor => GetColor(nameof(NormalItemSubSongColor), fallback.NormalItemSubSongColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedItemBackgroundStartColor => GetColor(nameof(SelectedItemBackgroundStartColor), fallback.SelectedItemBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedItemBackgroundMiddleColor => GetColor(nameof(SelectedItemBackgroundMiddleColor), fallback.SelectedItemBackgroundMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedItemBackgroundStopColor => GetColor(nameof(SelectedItemBackgroundStopColor), fallback.SelectedItemBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedItemTextColor => GetColor(nameof(SelectedItemTextColor), fallback.SelectedItemTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedItemSubSongColor => GetColor(nameof(SelectedItemSubSongColor), fallback.SelectedItemSubSongColor);
	}
}
