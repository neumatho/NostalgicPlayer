/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Forest.Images
{
	/// <summary>
	/// Forest theme colors for Audius window images
	/// </summary>
	internal class ForestImageAudiusColors : IImageAudiusColors
	{
		private static readonly Color repostColor = Color.FromArgb(200, 70, 60);
		private static readonly Color favoriteColor = Color.FromArgb(200, 70, 60);
		private static readonly Color showProfileInfoColor = Color.FromArgb(30, 55, 30);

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
