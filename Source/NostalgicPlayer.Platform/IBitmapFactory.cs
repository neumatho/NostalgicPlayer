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
		/// Scale the given bitmap to the size given and return a new one
		/// </summary>
		IBitmap Create(IBitmap originalBitmap, int width, int height);

		/// <summary>
		/// Create a circular bitmap from the given source bitmap
		/// </summary>
		IBitmap CreateCircularBitmap(IBitmap bitmap, int borderWidth = 0);
	}
}
