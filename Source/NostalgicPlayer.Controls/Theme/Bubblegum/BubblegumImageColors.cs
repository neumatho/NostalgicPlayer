/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class BubblegumImageColors : IImageColors
	{
		private static readonly BubblegumImageGeneralColors imageGeneralColors = new BubblegumImageGeneralColors();
		private static readonly BubblegumImageMainColors imageMainColors = new BubblegumImageMainColors();
		private static readonly BubblegumImageModuleInformationColors imageModuleInformationColors = new BubblegumImageModuleInformationColors();
		private static readonly BubblegumImageSampleInformationColors imageSampleInformationColors = new BubblegumImageSampleInformationColors();
		private static readonly BubblegumImageAudiusColors imageAudiusColors = new BubblegumImageAudiusColors();
		private static readonly BubblegumImageModLibraryColors imageModLibraryColors = new BubblegumImageModLibraryColors();
		private static readonly BubblegumImageSettingsColors imageSettingsColors = new BubblegumImageSettingsColors();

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
