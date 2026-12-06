/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.BananaSplit.Images
{
	/// <summary>
	/// Banana split theme colors for ModLibrary window images
	/// </summary>
	internal class BananaSplitImageModLibraryColors : IImageModLibraryColors
	{
		private static readonly Color directoryColor = Color.FromArgb(75, 45, 25);
		private static readonly Color fileColor = Color.FromArgb(75, 45, 25);
		private static readonly Color favoriteColor = Color.FromArgb(200, 30, 50);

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
