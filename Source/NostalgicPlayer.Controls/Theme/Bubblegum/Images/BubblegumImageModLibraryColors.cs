/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Images
{
	/// <summary>
	/// Bubblegum theme colors for ModLibrary window images
	/// </summary>
	internal class BubblegumImageModLibraryColors : IImageModLibraryColors
	{
		private static readonly Color directoryColor = Color.FromArgb(95, 25, 65);
		private static readonly Color fileColor = Color.FromArgb(95, 25, 65);
		private static readonly Color favoriteColor = Color.FromArgb(240, 90, 170);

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
