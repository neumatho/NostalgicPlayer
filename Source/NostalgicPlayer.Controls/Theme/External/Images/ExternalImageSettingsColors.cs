/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.External.Images
{
	/// <summary>
	/// Colors used by images in the settings window read from an external theme
	/// </summary>
	internal class ExternalImageSettingsColors : ExternalColorsBase, IImageSettingsColors
	{
		private readonly IImageSettingsColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageSettingsColors(Dictionary<string, string> colors, IImageSettingsColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IImageSettingsColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(AgentCheckmarkColor)] = FormatColor(colors.AgentCheckmarkColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color AgentCheckmarkColor => GetColor(nameof(AgentCheckmarkColor), fallback.AgentCheckmarkColor);
	}
}
