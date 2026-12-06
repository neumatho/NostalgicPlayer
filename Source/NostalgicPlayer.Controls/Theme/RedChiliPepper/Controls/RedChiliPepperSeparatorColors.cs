/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper.Controls
{
	/// <summary>
	/// Red chili pepper theme colors for separators
	/// </summary>
	internal class RedChiliPepperSeparatorColors : ISeparatorColors
	{
		private static readonly Color lineColor = Color.FromArgb(200, 120, 105);

		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color LineColor => lineColor;
	}
}
