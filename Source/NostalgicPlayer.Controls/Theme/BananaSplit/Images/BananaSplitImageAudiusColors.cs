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
	/// Banana split theme colors for Audius window images
	/// </summary>
	internal class BananaSplitImageAudiusColors : IImageAudiusColors
	{
		private static readonly Color repostColor = Color.FromArgb(200, 30, 50);
		private static readonly Color favoriteColor = Color.FromArgb(200, 30, 50);
		private static readonly Color showProfileInfoColor = Color.FromArgb(75, 45, 25);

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
