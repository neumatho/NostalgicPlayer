/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.Sunrise.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Sunrise
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class SunriseImageColors : IImageColors
	{
		private static readonly SunriseImageGeneralColors imageGeneralColors = new SunriseImageGeneralColors();
		private static readonly SunriseImageMainColors imageMainColors = new SunriseImageMainColors();
		private static readonly SunriseImageModuleInformationColors imageModuleInformationColors = new SunriseImageModuleInformationColors();
		private static readonly SunriseImageSampleInformationColors imageSampleInformationColors = new SunriseImageSampleInformationColors();
		private static readonly SunriseImageAudiusColors imageAudiusColors = new SunriseImageAudiusColors();
		private static readonly SunriseImageModLibraryColors imageModLibraryColors = new SunriseImageModLibraryColors();
		private static readonly SunriseImageSettingsColors imageSettingsColors = new SunriseImageSettingsColors();

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public IImageGeneralColors GeneralColors => imageGeneralColors;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public IImageMainColors MainColors => imageMainColors;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public IImageModuleInformationColors ModuleInformationColors => imageModuleInformationColors;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public IImageSampleInformationColors SampleInformationColors => imageSampleInformationColors;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public IImageAudiusColors AudiusColors => imageAudiusColors;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public IImageModLibraryColors ModLibraryColors => imageModLibraryColors;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public IImageSettingsColors SettingsColors => imageSettingsColors;
	}
}
