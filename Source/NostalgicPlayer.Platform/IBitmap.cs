/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.IO;

namespace Polycode.NostalgicPlayer.Platform
{
	/// <summary>
	/// Helper methods for bitmap using
	/// </summary>
	public interface IBitmap : IDisposable
	{
		/// <summary>
		/// Return the width of the bitmap
		/// </summary>
		int Width { get; }

		/// <summary>
		/// Return the height of the bitmap
		/// </summary>
		int Height { get; }

		/// <summary>
		/// Save the bitmap to the given stream as PNG
		/// </summary>
		void Save(Stream stream);
	}
}
