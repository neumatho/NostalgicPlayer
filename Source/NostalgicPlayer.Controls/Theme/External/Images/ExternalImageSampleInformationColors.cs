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
	/// Colors used by images in the sample information window read from an external theme
	/// </summary>
	internal class ExternalImageSampleInformationColors : ExternalColorsBase, IImageSampleInformationColors
	{
		private readonly IImageSampleInformationColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageSampleInformationColors(Dictionary<string, string> colors, IImageSampleInformationColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IImageSampleInformationColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(SampleLoopColor)] = FormatColor(colors.SampleLoopColor),
				[nameof(SamplePingPongColor)] = FormatColor(colors.SamplePingPongColor),
				[nameof(SampleStereoColor)] = FormatColor(colors.SampleStereoColor),
				[nameof(SampleMultiOctavesColor)] = FormatColor(colors.SampleMultiOctavesColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SampleLoopColor => GetColor(nameof(SampleLoopColor), fallback.SampleLoopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SamplePingPongColor => GetColor(nameof(SamplePingPongColor), fallback.SamplePingPongColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SampleStereoColor => GetColor(nameof(SampleStereoColor), fallback.SampleStereoColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SampleMultiOctavesColor => GetColor(nameof(SampleMultiOctavesColor), fallback.SampleMultiOctavesColor);
	}
}
