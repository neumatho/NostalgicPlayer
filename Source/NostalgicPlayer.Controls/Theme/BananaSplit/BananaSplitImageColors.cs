/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.BananaSplit.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.BananaSplit
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class BananaSplitImageColors : IImageColors
	{
		private static readonly BananaSplitImageGeneralColors imageGeneralColors = new BananaSplitImageGeneralColors();
		private static readonly BananaSplitImageMainColors imageMainColors = new BananaSplitImageMainColors();
		private static readonly BananaSplitImageModuleInformationColors imageModuleInformationColors = new BananaSplitImageModuleInformationColors();
		private static readonly BananaSplitImageSampleInformationColors imageSampleInformationColors = new BananaSplitImageSampleInformationColors();
		private static readonly BananaSplitImageAudiusColors imageAudiusColors = new BananaSplitImageAudiusColors();
		private static readonly BananaSplitImageModLibraryColors imageModLibraryColors = new BananaSplitImageModLibraryColors();
		private static readonly BananaSplitImageSettingsColors imageSettingsColors = new BananaSplitImageSettingsColors();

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
