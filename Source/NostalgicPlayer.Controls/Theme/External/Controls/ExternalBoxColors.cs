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
	/// Colors used by boxes read from an external theme
	/// </summary>
	internal class ExternalBoxColors : ExternalColorsBase, IBoxColors
	{
		private readonly IBoxColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalBoxColors(Dictionary<string, string> colors, IBoxColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IBoxColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(BackgroundColor)] = FormatColor(colors.BackgroundColor),
				[nameof(BorderColor)] = FormatColor(colors.BorderColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BackgroundColor => GetColor(nameof(BackgroundColor), fallback.BackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BorderColor => GetColor(nameof(BorderColor), fallback.BorderColor);
	}
}
