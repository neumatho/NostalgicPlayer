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
	/// Colors used by images in the module information window read from an external theme
	/// </summary>
	internal class ExternalImageModuleInformationColors : ExternalColorsBase, IImageModuleInformationColors
	{
		private readonly IImageModuleInformationColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageModuleInformationColors(Dictionary<string, string> colors, IImageModuleInformationColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IImageModuleInformationColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(PreviousPictureColor)] = FormatColor(colors.PreviousPictureColor),
				[nameof(NextPictureColor)] = FormatColor(colors.NextPictureColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PreviousPictureColor => GetColor(nameof(PreviousPictureColor), fallback.PreviousPictureColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NextPictureColor => GetColor(nameof(NextPictureColor), fallback.NextPictureColor);
	}
}
