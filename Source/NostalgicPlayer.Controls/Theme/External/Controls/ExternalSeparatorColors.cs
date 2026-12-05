/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.External.Controls
{
	/// <summary>
	/// Colors used by separator controls read from an external theme
	/// </summary>
	internal class ExternalSeparatorColors : ExternalColorsBase, ISeparatorColors
	{
		private readonly ISeparatorColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalSeparatorColors(Dictionary<string, string> colors, ISeparatorColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(ISeparatorColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(LineColor)] = FormatColor(colors.LineColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color LineColor => GetColor(nameof(LineColor), fallback.LineColor);
	}
}
