/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using Polycode.NostalgicPlayer.Controls.Theme.External.Images;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.External
{
	/// <summary>
	/// Holds all colors used by the images read from an external theme
	/// </summary>
	internal class ExternalImageColors : IImageColors
	{
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageColors(Dictionary<string, Dictionary<string, string>> imageColors, IImageColors fallback)
		{
			GeneralColors = new ExternalImageGeneralColors(imageColors.GetValueOrDefault(nameof(IImageColors.GeneralColors)), fallback.GeneralColors);
			MainColors = new ExternalImageMainColors(imageColors.GetValueOrDefault(nameof(IImageColors.MainColors)), fallback.MainColors);
			ModuleInformationColors = new ExternalImageModuleInformationColors(imageColors.GetValueOrDefault(nameof(IImageColors.ModuleInformationColors)), fallback.ModuleInformationColors);
			SampleInformationColors = new ExternalImageSampleInformationColors(imageColors.GetValueOrDefault(nameof(IImageColors.SampleInformationColors)), fallback.SampleInformationColors);
			AudiusColors = new ExternalImageAudiusColors(imageColors.GetValueOrDefault(nameof(IImageColors.AudiusColors)), fallback.AudiusColors);
			ModLibraryColors = new ExternalImageModLibraryColors(imageColors.GetValueOrDefault(nameof(IImageColors.ModLibraryColors)), fallback.ModLibraryColors);
			SettingsColors = new ExternalImageSettingsColors(imageColors.GetValueOrDefault(nameof(IImageColors.SettingsColors)), fallback.SettingsColors);
		}



		/********************************************************************/
		/// <summary>
		/// Return all the image colors from the given collection, so they
		/// can be stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, Dictionary<string, string>> ToDictionary(IImageColors colors)
		{
			return new Dictionary<string, Dictionary<string, string>>
			{
				[nameof(IImageColors.GeneralColors)] = ExternalImageGeneralColors.ToDictionary(colors.GeneralColors),
				[nameof(IImageColors.MainColors)] = ExternalImageMainColors.ToDictionary(colors.MainColors),
				[nameof(IImageColors.ModuleInformationColors)] = ExternalImageModuleInformationColors.ToDictionary(colors.ModuleInformationColors),
				[nameof(IImageColors.SampleInformationColors)] = ExternalImageSampleInformationColors.ToDictionary(colors.SampleInformationColors),
				[nameof(IImageColors.AudiusColors)] = ExternalImageAudiusColors.ToDictionary(colors.AudiusColors),
				[nameof(IImageColors.ModLibraryColors)] = ExternalImageModLibraryColors.ToDictionary(colors.ModLibraryColors),
				[nameof(IImageColors.SettingsColors)] = ExternalImageSettingsColors.ToDictionary(colors.SettingsColors)
			};
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public IImageGeneralColors GeneralColors { get; }



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public IImageMainColors MainColors { get; }



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public IImageModuleInformationColors ModuleInformationColors { get; }



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public IImageSampleInformationColors SampleInformationColors { get; }



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public IImageAudiusColors AudiusColors { get; }



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public IImageModLibraryColors ModLibraryColors { get; }



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public IImageSettingsColors SettingsColors { get; }
	}
}
