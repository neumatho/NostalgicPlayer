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
	/// Colors used by images in the Audius window read from an external theme
	/// </summary>
	internal class ExternalImageAudiusColors : ExternalColorsBase, IImageAudiusColors
	{
		private readonly IImageAudiusColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageAudiusColors(Dictionary<string, string> colors, IImageAudiusColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IImageAudiusColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(RepostColor)] = FormatColor(colors.RepostColor),
				[nameof(FavoriteColor)] = FormatColor(colors.FavoriteColor),
				[nameof(ShowProfileInfoColor)] = FormatColor(colors.ShowProfileInfoColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color RepostColor => GetColor(nameof(RepostColor), fallback.RepostColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FavoriteColor => GetColor(nameof(FavoriteColor), fallback.FavoriteColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ShowProfileInfoColor => GetColor(nameof(ShowProfileInfoColor), fallback.ShowProfileInfoColor);
	}
}
