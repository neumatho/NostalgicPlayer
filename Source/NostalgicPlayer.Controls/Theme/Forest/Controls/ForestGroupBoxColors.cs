/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Forest.Controls
{
	/// <summary>
	/// Forest theme colors for group boxes
	/// </summary>
	internal class ForestGroupBoxColors : IGroupBoxColors
	{
		private readonly IBoxColors boxColors = new ForestBoxColors();
		private readonly ILabelColors labelColors = new ForestLabelColors();

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BorderColor => boxColors.BorderColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HeaderColor => labelColors.TextColor;
	}
}
