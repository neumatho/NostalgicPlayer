/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Dark.Controls
{
	/// <summary>
	/// Dark theme colors for boxes
	/// </summary>
	internal class DarkBoxColors : IBoxColors
	{
		private static readonly Color backgroundColor = Color.FromArgb(43, 43, 43);
		private static readonly Color borderColor = Color.FromArgb(63, 63, 63);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BackgroundColor => backgroundColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BorderColor => borderColor;
	}
}
