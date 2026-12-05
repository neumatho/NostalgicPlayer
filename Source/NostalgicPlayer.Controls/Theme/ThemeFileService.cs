/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.IO;
using System.Text.Json;
using Polycode.NostalgicPlayer.Controls.Theme.External;
using Polycode.NostalgicPlayer.Controls.Theme.External.Models;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;

namespace Polycode.NostalgicPlayer.Controls.Theme
{
	/// <summary>
	/// Can import and export themes in JSON format
	/// </summary>
	internal class ThemeFileService : IThemeFileService
	{
		private const int CurrentVersion = 1;

		private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
		{
			WriteIndented = true,
			PropertyNameCaseInsensitive = true
		};

		/********************************************************************/
		/// <summary>
		/// Create a theme from the given JSON. Colors missing in the JSON
		/// will use the colors from the standard theme
		/// </summary>
		/********************************************************************/
		public ITheme Import(string json)
		{
			ThemeFileModel model = JsonSerializer.Deserialize<ThemeFileModel>(json, jsonOptions);
			if (model == null)
				throw new InvalidDataException(Resources.IDS_ERR_INVALID_FILE);

			if (!model.Id.HasValue || (model.Id.Value == Guid.Empty))
				throw new InvalidDataException(Resources.IDS_ERR_MISSING_ID);

			if (string.IsNullOrWhiteSpace(model.Name))
				throw new InvalidDataException(Resources.IDS_ERR_MISSING_NAME);

			return new ExternalTheme(model);
		}



		/********************************************************************/
		/// <summary>
		/// Export the given theme to JSON
		/// </summary>
		/********************************************************************/
		public string Export(ITheme theme)
		{
			ThemeFileModel model = new ThemeFileModel
			{
				Version = CurrentVersion,
				Id = theme.Id,
				Name = theme.Name,
				Description = theme.Description,
				Colors = ExternalTheme.GetColors(theme),
				ImageColors = ExternalImageColors.ToDictionary(theme.ImageColors)
			};

			return JsonSerializer.Serialize(model, jsonOptions);
		}
	}
}
