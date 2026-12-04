/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

namespace Polycode.NostalgicPlayer.Controls.Theme.External
{
	/// <summary>
	/// Base class for all color collections read from an external theme.
	/// Colors missing or invalid in the theme, will use the fallback
	/// color instead
	/// </summary>
	internal abstract class ExternalColorsBase
	{
		private readonly Dictionary<string, Color> colors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		protected ExternalColorsBase(Dictionary<string, string> colorStrings)
		{
			if (colorStrings != null)
			{
				foreach (KeyValuePair<string, string> pair in colorStrings)
				{
					if (TryParseColor(pair.Value, out Color color))
						colors[pair.Key] = color;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Return the color with the given name or the fallback color if
		/// not found
		/// </summary>
		/********************************************************************/
		protected Color GetColor(string name, Color fallback)
		{
			return colors.TryGetValue(name, out Color color) ? color : fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Convert the given color to a string in the format #RRGGBB or
		/// #AARRGGBB if the color is not fully opaque
		/// </summary>
		/********************************************************************/
		protected static string FormatColor(Color color)
		{
			if (color.A == 255)
				return $"#{color.R:X2}{color.G:X2}{color.B:X2}";

			return $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
		}



		/********************************************************************/
		/// <summary>
		/// Try to parse a color string in the format #RRGGBB or #AARRGGBB
		/// </summary>
		/********************************************************************/
		private static bool TryParseColor(string value, out Color color)
		{
			color = Color.Empty;

			if (string.IsNullOrWhiteSpace(value))
				return false;

			ReadOnlySpan<char> span = value.AsSpan().Trim();
			if ((span.Length == 0) || (span[0] != '#'))
				return false;

			span = span.Slice(1);
			if ((span.Length != 6) && (span.Length != 8))
				return false;

			if (!uint.TryParse(span, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint argb))
				return false;

			if (span.Length == 6)
				argb |= 0xff000000;

			color = Color.FromArgb(unchecked((int)argb));
			return true;
		}
	}
}
