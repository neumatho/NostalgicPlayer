/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel.Images
{
	/// <summary>
	/// Midnight steel theme colors for ModLibrary window images
	/// </summary>
	internal class MidnightSteelImageModLibraryColors : IImageModLibraryColors
	{
		private static readonly Color directoryColor = Color.FromArgb(177, 198, 241);
		private static readonly Color fileColor = Color.FromArgb(177, 198, 241);
		private static readonly Color favoriteColor = Color.FromArgb(90, 210, 235);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DirectoryColor => directoryColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FileColor => fileColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FavoriteColor => favoriteColor;
	}
}
