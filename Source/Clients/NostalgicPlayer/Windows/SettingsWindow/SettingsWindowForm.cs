/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.Settings;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Services;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.MainWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow
{
	/// <summary>
	/// This shows the settings window
	/// </summary>
	public partial class SettingsWindowForm : WindowFormBase
	{
		private IMainWindowApi mainWindowApi;

		private ISettingsService settingsService;
		private SettingsWindowSettings windowSettings;

		private const int Page_Options = 0;
		private const int Page_Modules = 1;
		private const int Page_Paths = 2;
		private const int Page_Mixer = 3;
		private const int Page_Themes = 4;
		private const int Page_Agents = 5;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SettingsWindowForm()
		{
			InitializeComponent();
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the form
		///
		/// Called from FormCreatorService
		/// </summary>
		/********************************************************************/
		public void InitializeForm(IMainWindowApi mainWindowApi, ISettingsService settingsService)
		{
			// Remember the arguments
			this.mainWindowApi = mainWindowApi;
			this.settingsService = settingsService;

			// Load window settings
			windowSettings = new SettingsWindowSettings(allWindowSettings);

			// Set the title of the window
			Text = Resources.IDS_SETTINGS_TITLE;

			// Set the string resources on each string per tab
			tabControl.Pages[Page_Options].Text = Resources.IDS_SETTINGS_TAB_OPTIONS;
			tabControl.Pages[Page_Modules].Text = Resources.IDS_SETTINGS_TAB_MODULES;
			tabControl.Pages[Page_Paths].Text = Resources.IDS_SETTINGS_TAB_PATHS;
			tabControl.Pages[Page_Mixer].Text = Resources.IDS_SETTINGS_TAB_MIXER;
			tabControl.Pages[Page_Themes].Text = Resources.IDS_SETTINGS_TAB_THEMES;
			tabControl.Pages[Page_Agents].Text = Resources.IDS_SETTINGS_TAB_AGENTS;

			// Initialize the pages
			InitSettings();
		}



		/********************************************************************/
		/// <summary>
		/// Will refresh different tabs
		/// </summary>
		/********************************************************************/
		public void RefreshWindow()
		{
			if (mainWindowApi != null)
			{
				optionsPageControl.RefreshWindow();
				modulesPageControl.RefreshWindow();
				pathsPageControl.RefreshWindow();
				mixerPageControl.RefreshWindow();
				themesPageControl.RefreshWindow();
				agentsPageControl.RefreshWindow();
			}
		}

		#region WindowFormBase overrides
		/********************************************************************/
		/// <summary>
		/// Return the window settings name
		/// </summary>
		/********************************************************************/
		protected override string WindowSettingsName => "SettingsWindow";



		/********************************************************************/
		/// <summary>
		/// Return the URL to the help page
		/// </summary>
		/********************************************************************/
		protected override string HelpUrl
		{
			get
			{
				switch (tabControl.SelectedIndex)
				{
					case Page_Options:
						return "settings.html#options";

					case Page_Modules:
						return "settings.html#modules";

					case Page_Paths:
						return "settings.html#paths";

					case Page_Mixer:
						return "settings.html#mixer";

					case Page_Themes:
						return "settings.html#themes";

					case Page_Agents:
						return "settings.html#agents";

					default:
						return null;
				}
			}
		}
		#endregion

		#region Event handlers

		#region Form events
		/********************************************************************/
		/// <summary>
		/// Is called when the window is closed
		/// </summary>
		/********************************************************************/
		private void SettingsWindowForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (mainWindowApi != null)
			{
				// Cancel the settings
				CancelSettings();

				// Save any specific window settings
				windowSettings.ActiveTab = tabControl.SelectedIndex;

				optionsPageControl.WriteWindowSettings();
				modulesPageControl.WriteWindowSettings();
				pathsPageControl.WriteWindowSettings();
				mixerPageControl.WriteWindowSettings();
				themesPageControl.WriteWindowSettings();
				agentsPageControl.WriteWindowSettings();

				// Cleanup
				mainWindowApi = null;
			}
		}
		#endregion

		#region Button events
		/********************************************************************/
		/// <summary>
		/// Is called when the user clicked the ok button
		/// </summary>
		/********************************************************************/
		private void OkButton_Click(object sender, EventArgs e)
		{
			// Save the settings and close
			SaveSettings();
			Close();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicked the cancel button
		/// </summary>
		/********************************************************************/
		private void CancelButton_Click(object sender, EventArgs e)
		{
			// Just close the window, which will also do a cancel
			Close();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicked the apply button
		/// </summary>
		/********************************************************************/
		private void ApplyButton_Click(object sender, EventArgs e)
		{
			// Save the settings
			SaveSettings();
		}
		#endregion

		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Return all setting pages
		/// </summary>
		/********************************************************************/
		private IEnumerable<ISettingsPage> GetPages()
		{
			yield return optionsPageControl;
			yield return modulesPageControl;
			yield return pathsPageControl;
			yield return mixerPageControl;
			yield return themesPageControl;
			yield return agentsPageControl;
		}



		/********************************************************************/
		/// <summary>
		/// Will initialize all the pages, so they show the current settings
		/// </summary>
		/********************************************************************/
		private void InitSettings()
		{
			// Initialize the tab pages
			foreach (ISettingsPage page in GetPages())
			{
				page.InitSettings(allWindowSettings);

				// Make a backup of the settings. This is used for real-time
				// settings, that can be restored back when clicking cancel
				page.MakeBackup();
			}

			// Then load all the settings
			LoadSettings();

			// Refresh the pages
			RefreshWindow();

			// Select the last selected tab page
			tabControl.SelectedIndex = windowSettings.ActiveTab;
		}



		/********************************************************************/
		/// <summary>
		/// Load all the settings
		/// </summary>
		/********************************************************************/
		private void LoadSettings()
		{
			// Load all the settings
			foreach (ISettingsPage page in GetPages())
			{
				page.ReadWindowSettings();
				page.ReadSettings();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Save all the settings
		/// </summary>
		/********************************************************************/
		private void SaveSettings()
		{
			// Save all the settings
			foreach (ISettingsPage page in GetPages())
			{
				page.WriteSettings();
				page.MakeBackup();
			}

			// Save the settings to disk
			settingsService.SaveSettings();

			// Update main window UI based on changed settings
			mainWindowApi?.EnableUserInterfaceSettings();
		}



		/********************************************************************/
		/// <summary>
		/// Will restore real-time values
		/// </summary>
		/********************************************************************/
		private void CancelSettings()
		{
			// Cancel all the settings
			foreach (ISettingsPage page in GetPages())
				page.CancelSettings();
		}
		#endregion
	}
}
