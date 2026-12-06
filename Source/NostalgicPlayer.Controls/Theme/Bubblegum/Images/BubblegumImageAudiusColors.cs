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
	/// Bubblegum theme colors for Audius window images
	/// </summary>
	internal class BubblegumImageAudiusColors : IImageAudiusColors
	{
		private static readonly Color repostColor = Color.FromArgb(240, 90, 170);
		private static readonly Color favoriteColor = Color.FromArgb(240, 90, 170);
		private static readonly Color showProfileInfoColor = Color.FromArgb(95, 25, 65);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color RepostColor => repostColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FavoriteColor => favoriteColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ShowProfileInfoColor => showProfileInfoColor;
	}
}
