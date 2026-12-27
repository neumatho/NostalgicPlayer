/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Runtime.Versioning;
using SimpleInjector;

namespace Polycode.NostalgicPlayer.Platform.Windows.Composition
{
	/// <summary>
	/// Register all classes/interfaces into the dependency injection container
	/// </summary>
	public static class CompositionRoot
	{
		/********************************************************************/
		/// <summary>
		/// Register all platform specific classes into the container
		/// </summary>
		/********************************************************************/
		[SupportedOSPlatform("windows")]
		public static void RegisterPlatform(this Container container)
		{
			container.RegisterSingleton<IFontFactory, FontFactory>();
			container.RegisterSingleton<IBitmapFactory, BitmapFactory>();

			container.RegisterSingleton<IPlatformPath, PlatformPath>();
			container.RegisterSingleton<IPictureDownloaderFactory, PictureDownloaderFactory>();
		}
	}
}
