/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.External.Images
{
	/// <summary>
	/// Colors used by images in the main window read from an external theme
	/// </summary>
	internal class ExternalImageMainColors : ExternalColorsBase, IImageMainColors
	{
		private readonly IImageMainColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageMainColors(Dictionary<string, string> colors, IImageMainColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IImageMainColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(InformationColor)] = FormatColor(colors.InformationColor),
				[nameof(MuteColor)] = FormatColor(colors.MuteColor),
				[nameof(AddColor)] = FormatColor(colors.AddColor),
				[nameof(RemoveColor)] = FormatColor(colors.RemoveColor),
				[nameof(SwapColor)] = FormatColor(colors.SwapColor),
				[nameof(SortColor)] = FormatColor(colors.SortColor),
				[nameof(MoveUpColor)] = FormatColor(colors.MoveUpColor),
				[nameof(MoveDownColor)] = FormatColor(colors.MoveDownColor),
				[nameof(ListColor)] = FormatColor(colors.ListColor),
				[nameof(DiskColor)] = FormatColor(colors.DiskColor),
				[nameof(PreviousModuleColor)] = FormatColor(colors.PreviousModuleColor),
				[nameof(NextModuleColor)] = FormatColor(colors.NextModuleColor),
				[nameof(PreviousSongColor)] = FormatColor(colors.PreviousSongColor),
				[nameof(NextSongColor)] = FormatColor(colors.NextSongColor),
				[nameof(FastRewindColor)] = FormatColor(colors.FastRewindColor),
				[nameof(FastForwardColor)] = FormatColor(colors.FastForwardColor),
				[nameof(PlayColor)] = FormatColor(colors.PlayColor),
				[nameof(EjectColor)] = FormatColor(colors.EjectColor),
				[nameof(PauseColor)] = FormatColor(colors.PauseColor),
				[nameof(LoopColor)] = FormatColor(colors.LoopColor),
				[nameof(FavoritesColor)] = FormatColor(colors.FavoritesColor),
				[nameof(EqualizerColor)] = FormatColor(colors.EqualizerColor),
				[nameof(SamplesColor)] = FormatColor(colors.SamplesColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color InformationColor => GetColor(nameof(InformationColor), fallback.InformationColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MuteColor => GetColor(nameof(MuteColor), fallback.MuteColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color AddColor => GetColor(nameof(AddColor), fallback.AddColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color RemoveColor => GetColor(nameof(RemoveColor), fallback.RemoveColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SwapColor => GetColor(nameof(SwapColor), fallback.SwapColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SortColor => GetColor(nameof(SortColor), fallback.SortColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MoveUpColor => GetColor(nameof(MoveUpColor), fallback.MoveUpColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MoveDownColor => GetColor(nameof(MoveDownColor), fallback.MoveDownColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ListColor => GetColor(nameof(ListColor), fallback.ListColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DiskColor => GetColor(nameof(DiskColor), fallback.DiskColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PreviousModuleColor => GetColor(nameof(PreviousModuleColor), fallback.PreviousModuleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NextModuleColor => GetColor(nameof(NextModuleColor), fallback.NextModuleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PreviousSongColor => GetColor(nameof(PreviousSongColor), fallback.PreviousSongColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NextSongColor => GetColor(nameof(NextSongColor), fallback.NextSongColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FastRewindColor => GetColor(nameof(FastRewindColor), fallback.FastRewindColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FastForwardColor => GetColor(nameof(FastForwardColor), fallback.FastForwardColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PlayColor => GetColor(nameof(PlayColor), fallback.PlayColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color EjectColor => GetColor(nameof(EjectColor), fallback.EjectColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PauseColor => GetColor(nameof(PauseColor), fallback.PauseColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color LoopColor => GetColor(nameof(LoopColor), fallback.LoopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FavoritesColor => GetColor(nameof(FavoritesColor), fallback.FavoritesColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color EqualizerColor => GetColor(nameof(EqualizerColor), fallback.EqualizerColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SamplesColor => GetColor(nameof(SamplesColor), fallback.SamplesColor);
	}
}
