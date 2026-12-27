/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Versioning;

namespace Polycode.NostalgicPlayer.Platform.Windows
{
	/// <summary>
	/// Windows wrapper for Bitmap
	/// </summary>
	[SupportedOSPlatform("windows")]
	public class WindowsBitmap : IBitmap
	{
		private Bitmap bitmap;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		internal WindowsBitmap(Bitmap bitmap)
		{
			this.bitmap = bitmap;
		}



		/********************************************************************/
		/// <summary>
		/// Dispose the font
		/// </summary>
		/********************************************************************/
		public void Dispose()
		{
			bitmap?.Dispose();
			bitmap = null;
		}



		/********************************************************************/
		/// <summary>
		/// Return the width of the bitmap
		/// </summary>
		/********************************************************************/
		public int Width => bitmap.Width;



		/********************************************************************/
		/// <summary>
		/// Return the height of the bitmap
		/// </summary>
		/********************************************************************/
		public int Height => bitmap.Height;



		/********************************************************************/
		/// <summary>
		/// Save the bitmap to the given stream as PNG
		/// </summary>
		/********************************************************************/
		public void Save(Stream stream)
		{
			bitmap.Save(stream, ImageFormat.Png);
		}



		/********************************************************************/
		/// <summary>
		/// Return the real Windows bitmap
		/// </summary>
		/********************************************************************/
		public Bitmap RealBitmap => bitmap;
	}
}
