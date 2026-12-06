/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class MidnightSteelImageColors : IImageColors
	{
		private static readonly MidnightSteelImageGeneralColors imageGeneralColors = new MidnightSteelImageGeneralColors();
		private static readonly MidnightSteelImageMainColors imageMainColors = new MidnightSteelImageMainColors();
		private static readonly MidnightSteelImageModuleInformationColors imageModuleInformationColors = new MidnightSteelImageModuleInformationColors();
		private static readonly MidnightSteelImageSampleInformationColors imageSampleInformationColors = new MidnightSteelImageSampleInformationColors();
		private static readonly MidnightSteelImageAudiusColors imageAudiusColors = new MidnightSteelImageAudiusColors();
		private static readonly MidnightSteelImageModLibraryColors imageModLibraryColors = new MidnightSteelImageModLibraryColors();
		private static readonly MidnightSteelImageSettingsColors imageSettingsColors = new MidnightSteelImageSettingsColors();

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
