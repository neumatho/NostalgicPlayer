/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Platform
{
	/// <summary>
	/// Create new bitmap instances
	/// </summary>
	public interface IBitmapFactory
	{
		/// <summary>
		/// Create a new bitmap with the size given and with the image in
		/// 32bppArgb format
		/// </summary>
		IBitmap Create(int[] image, int width, int height);

		/// <summary>
		/// Scale the given bitmap to the size given and return a new one
		/// </summary>
		IBitmap Create(IBitmap originalBitmap, int width, int height);

		/// <summary>
		/// Create a circular bitmap from the given source bitmap
		/// </summary>
		IBitmap CreateCircularBitmap(IBitmap bitmap, int borderWidth = 0);
	}
}
