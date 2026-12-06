/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper.Images
{
	/// <summary>
	/// Red chili pepper theme colors for Audius window images
	/// </summary>
	internal class RedChiliPepperImageAudiusColors : IImageAudiusColors
	{
		private static readonly Color repostColor = Color.FromArgb(220, 30, 50);
		private static readonly Color favoriteColor = Color.FromArgb(220, 30, 50);
		private static readonly Color showProfileInfoColor = Color.FromArgb(90, 10, 15);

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
