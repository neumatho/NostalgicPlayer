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
	/// Colors used by group boxes read from an external theme
	/// </summary>
	internal class ExternalGroupBoxColors : ExternalColorsBase, IGroupBoxColors
	{
		private readonly IGroupBoxColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalGroupBoxColors(Dictionary<string, string> colors, IGroupBoxColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IGroupBoxColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(BorderColor)] = FormatColor(colors.BorderColor),
				[nameof(HeaderColor)] = FormatColor(colors.HeaderColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BorderColor => GetColor(nameof(BorderColor), fallback.BorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HeaderColor => GetColor(nameof(HeaderColor), fallback.HeaderColor);
	}
}
