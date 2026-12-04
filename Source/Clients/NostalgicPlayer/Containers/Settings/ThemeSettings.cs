/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Services;
using Polycode.NostalgicPlayer.Controls.Theme.Standard;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.Settings
{
	/// <summary>
	/// This class holds all the settings for themes
	/// </summary>
	public class ThemeSettings
	{
		private readonly ISettings settings;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ThemeSettings(ISettingsService settingsService)
		{
			settings = settingsService.Settings;
		}



		/********************************************************************/
		/// <summary>
		/// Active theme
		/// </summary>
		/********************************************************************/
		public Guid ActiveTheme
		{
			get
			{
				if (Guid.TryParse(settings.GetStringEntry("Theme", "ActiveTheme"), out Guid g))
					return g;

				return new StandardTheme().Id;
			}

			set => settings.SetStringEntry("Theme", "ActiveTheme", value.ToString("D"));
		}
	}
}
