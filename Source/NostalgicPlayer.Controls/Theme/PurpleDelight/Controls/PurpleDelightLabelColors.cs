/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.PurpleDelight.Controls
{
	/// <summary>
	/// Different colors used by labels
	/// </summary>
	internal class PurpleDelightLabelColors : ILabelColors
	{
		private readonly ITextColors textColors = new PurpleDelightTextColors();

		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color TextColor => textColors.NormalTextColor;
	}
}
