/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;
using Polycode.NostalgicPlayer.Controls.Theme.PurpleDelight.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.PurpleDelight
{
	/// <summary>
	/// Holds all colors used by the images
	/// </summary>
	internal class PurpleDelightImageColors : IImageColors
	{
		private static readonly PurpleDelightImageGeneralColors imageGeneralColors = new PurpleDelightImageGeneralColors();
		private static readonly PurpleDelightImageMainColors imageMainColors = new PurpleDelightImageMainColors();
		private static readonly PurpleDelightImageModuleInformationColors imageModuleInformationColors = new PurpleDelightImageModuleInformationColors();
		private static readonly PurpleDelightImageSampleInformationColors imageSampleInformationColors = new PurpleDelightImageSampleInformationColors();
		private static readonly PurpleDelightImageAudiusColors imageAudiusColors = new PurpleDelightImageAudiusColors();
		private static readonly PurpleDelightImageModLibraryColors imageModLibraryColors = new PurpleDelightImageModLibraryColors();
		private static readonly PurpleDelightImageSettingsColors imageSettingsColors = new PurpleDelightImageSettingsColors();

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
