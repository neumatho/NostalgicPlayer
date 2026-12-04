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
	/// Colors used by images in the module library window read from an external theme
	/// </summary>
	internal class ExternalImageModLibraryColors : ExternalColorsBase, IImageModLibraryColors
	{
		private readonly IImageModLibraryColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageModLibraryColors(Dictionary<string, string> colors, IImageModLibraryColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IImageModLibraryColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(DirectoryColor)] = FormatColor(colors.DirectoryColor),
				[nameof(FileColor)] = FormatColor(colors.FileColor),
				[nameof(FavoriteColor)] = FormatColor(colors.FavoriteColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DirectoryColor => GetColor(nameof(DirectoryColor), fallback.DirectoryColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FileColor => GetColor(nameof(FileColor), fallback.FileColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FavoriteColor => GetColor(nameof(FavoriteColor), fallback.FavoriteColor);
	}
}
