/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Controls
{
	/// <summary>
	/// Bubblegum theme colors for separators
	/// </summary>
	internal class BubblegumSeparatorColors : ISeparatorColors
	{
		private static readonly Color lineColor = Color.FromArgb(215, 135, 175);

		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color LineColor => lineColor;
	}
}
