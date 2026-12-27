/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Runtime.Versioning;

namespace Polycode.NostalgicPlayer.Platform.Windows
{
	/// <summary>
	/// Create new instances of the picture downloader
	/// </summary>
	[SupportedOSPlatform("windows")]
	internal class PictureDownloaderFactory : IPictureDownloaderFactory
	{
		/********************************************************************/
		/// <summary>
		/// Returns a picture downloader instance
		/// </summary>
		/********************************************************************/
		public IPictureDownloader GetDownloader()
		{
			return new PictureDownloader();
		}
	}
}
