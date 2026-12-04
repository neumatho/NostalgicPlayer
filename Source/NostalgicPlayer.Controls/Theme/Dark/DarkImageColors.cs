/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.Dark.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Dark
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class DarkImageColors : IImageColors
	{
		private static readonly DarkImageGeneralColors imageGeneralColors = new DarkImageGeneralColors();
		private static readonly DarkImageMainColors imageMainColors = new DarkImageMainColors();
		private static readonly DarkImageModuleInformationColors imageModuleInformationColors = new DarkImageModuleInformationColors();
		private static readonly DarkImageSampleInformationColors imageSampleInformationColors = new DarkImageSampleInformationColors();
		private static readonly DarkImageAudiusColors imageAudiusColors = new DarkImageAudiusColors();
		private static readonly DarkImageModLibraryColors imageModLibraryColors = new DarkImageModLibraryColors();
		private static readonly DarkImageSettingsColors imageSettingsColors = new DarkImageSettingsColors();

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
