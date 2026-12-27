/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using System.Runtime.Versioning;

namespace Polycode.NostalgicPlayer.Platform.Windows
{
	/// <summary>
	/// Windows wrapper for Font
	/// </summary>
	[SupportedOSPlatform("windows")]
	public class WindowsFont : IFont
	{
		private Font font;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		internal WindowsFont(Font font)
		{
			this.font = font;
		}



		/********************************************************************/
		/// <summary>
		/// Dispose the font
		/// </summary>
		/********************************************************************/
		public void Dispose()
		{
			font?.Dispose();
			font = null;
		}



		/********************************************************************/
		/// <summary>
		/// Return the real Windows font
		/// </summary>
		/********************************************************************/
		public Font RealFont => font;
	}
}
