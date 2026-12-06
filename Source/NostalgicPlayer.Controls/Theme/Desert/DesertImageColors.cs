/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.Desert.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Desert
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class DesertImageColors : IImageColors
	{
		private static readonly DesertImageGeneralColors imageGeneralColors = new DesertImageGeneralColors();
		private static readonly DesertImageMainColors imageMainColors = new DesertImageMainColors();
		private static readonly DesertImageModuleInformationColors imageModuleInformationColors = new DesertImageModuleInformationColors();
		private static readonly DesertImageSampleInformationColors imageSampleInformationColors = new DesertImageSampleInformationColors();
		private static readonly DesertImageAudiusColors imageAudiusColors = new DesertImageAudiusColors();
		private static readonly DesertImageModLibraryColors imageModLibraryColors = new DesertImageModLibraryColors();
		private static readonly DesertImageSettingsColors imageSettingsColors = new DesertImageSettingsColors();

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
