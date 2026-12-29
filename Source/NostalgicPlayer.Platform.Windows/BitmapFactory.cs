/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Polycode.NostalgicPlayer.Platform.Windows
{
	/// <summary>
	/// Create new bitmap instances
	/// </summary>
	[SupportedOSPlatform("windows")]
	internal class BitmapFactory : IBitmapFactory
	{
		/********************************************************************/
		/// <summary>
		/// Create a new bitmap with the size given and with the image in
		/// 32bppArgb format
		/// </summary>
		/********************************************************************/
		public IBitmap Create(int[] image, int width, int height)
		{
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);

			BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
			Marshal.Copy(image, 0, data.Scan0, image.Length);
			bitmap.UnlockBits(data);

			return new WindowsBitmap(bitmap);
		}



		/********************************************************************/
		/// <summary>
		/// Scale the given bitmap to the size given and return a new one
		/// </summary>
		/********************************************************************/
		public IBitmap Create(IBitmap originalBitmap, int width, int height)
		{
			return new WindowsBitmap(new Bitmap(((WindowsBitmap)originalBitmap).RealBitmap, width, height));
		}



		/********************************************************************/
		/// <summary>
		/// Create a circular bitmap from the given source bitmap
		/// </summary>
		/********************************************************************/
		public IBitmap CreateCircularBitmap(IBitmap bitmap, int borderWidth)
		{
			int size = Math.Min(bitmap.Width, bitmap.Height);
			WindowsBitmap newBitmap = new WindowsBitmap(new Bitmap(size, size));

			using (Graphics g = Graphics.FromImage(newBitmap.RealBitmap))
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;

				using (GraphicsPath path = new GraphicsPath())
				{
					path.AddEllipse(0, 0, size, size);
					g.SetClip(path);
					g.DrawImage(((WindowsBitmap)bitmap).RealBitmap, 0, 0, size, size);
					g.ResetClip();
				}

				if (borderWidth > 0)
				{
					using (Pen borderPen = new Pen(Color.White, borderWidth))
					{
						float offset = borderWidth / 2.0f;
						g.DrawEllipse(borderPen, offset, offset, size - borderWidth, size - borderWidth);
					}
				}
			}

			return newBitmap;
		}
	}
}
