/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Platform
{
	/// <summary>
	/// Create new font instances
	/// </summary>
	public interface IFontFactory
	{
		/// <summary>
		/// Add a TTF font to an internal collection.
		/// 
		/// NOTE: You may only call this once for the same font, since it is
		/// undefined what happens with duplicates
		/// </summary>
		void AddFont(byte[] fontData);

		/// <summary>
		/// Create a new font with the given size
		/// </summary>
		IFont CreateFont(string familyName, float emSize);
	}
}
