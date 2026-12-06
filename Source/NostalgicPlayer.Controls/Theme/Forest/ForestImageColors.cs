/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.Forest.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Forest
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class ForestImageColors : IImageColors
	{
		private static readonly ForestImageGeneralColors imageGeneralColors = new ForestImageGeneralColors();
		private static readonly ForestImageMainColors imageMainColors = new ForestImageMainColors();
		private static readonly ForestImageModuleInformationColors imageModuleInformationColors = new ForestImageModuleInformationColors();
		private static readonly ForestImageSampleInformationColors imageSampleInformationColors = new ForestImageSampleInformationColors();
		private static readonly ForestImageAudiusColors imageAudiusColors = new ForestImageAudiusColors();
		private static readonly ForestImageModLibraryColors imageModLibraryColors = new ForestImageModLibraryColors();
		private static readonly ForestImageSettingsColors imageSettingsColors = new ForestImageSettingsColors();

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
