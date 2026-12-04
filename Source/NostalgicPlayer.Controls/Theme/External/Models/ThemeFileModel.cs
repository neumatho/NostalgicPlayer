/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;

namespace Polycode.NostalgicPlayer.Controls.Theme.External.Models
{
	/// <summary>
	/// The structure of a theme file
	/// </summary>
	internal class ThemeFileModel
	{
		/// <summary>
		/// The version of the file format
		/// </summary>
		public int Version { get; set; }

		/// <summary>
		/// Unique ID of the theme
		/// </summary>
		public Guid? Id { get; set; }

		/// <summary>
		/// The name of the theme
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// A description of the theme
		/// </summary>
		public string Description { get; set; }

		/// <summary>
		/// Colors used by the controls. The key is the name of the color
		/// collection in ITheme, the value holds the colors in that collection
		/// </summary>
		public Dictionary<string, Dictionary<string, string>> Colors { get; set; }

		/// <summary>
		/// Colors used by the images. The key is the name of the color
		/// collection in IImageColors, the value holds the colors in that
		/// collection
		/// </summary>
		public Dictionary<string, Dictionary<string, string>> ImageColors { get; set; }
	}
}
