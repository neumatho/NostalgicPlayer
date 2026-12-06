/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class RedChiliPepperImageColors : IImageColors
	{
		private static readonly RedChiliPepperImageGeneralColors imageGeneralColors = new RedChiliPepperImageGeneralColors();
		private static readonly RedChiliPepperImageMainColors imageMainColors = new RedChiliPepperImageMainColors();
		private static readonly RedChiliPepperImageModuleInformationColors imageModuleInformationColors = new RedChiliPepperImageModuleInformationColors();
		private static readonly RedChiliPepperImageSampleInformationColors imageSampleInformationColors = new RedChiliPepperImageSampleInformationColors();
		private static readonly RedChiliPepperImageAudiusColors imageAudiusColors = new RedChiliPepperImageAudiusColors();
		private static readonly RedChiliPepperImageModLibraryColors imageModLibraryColors = new RedChiliPepperImageModLibraryColors();
		private static readonly RedChiliPepperImageSettingsColors imageSettingsColors = new RedChiliPepperImageSettingsColors();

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
