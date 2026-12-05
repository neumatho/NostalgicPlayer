/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.Settings;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.MainWindow;
using Polycode.NostalgicPlayer.Controls.Events;
using Polycode.NostalgicPlayer.Controls.Forms;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows
{
	/// <summary>
	/// Use the class as the base class for all windows
	/// </summary>
	public class WindowFormBase : NostalgicForm, IWindowForm
	{
		/// <summary>
		/// Holds all the settings for the form itself
		/// </summary>
		protected ISettings allWindowSettings;

		/// <summary>
		/// Set this to true, if you don't want the escape
		/// key to close the window
		/// </summary>
		protected bool disableEscapeKey = false;

		/// <summary>
		/// Holds the interface to the main window API
		/// </summary>
		private IMainWindowApi mainWindowApi;

		private WindowSettings windowSettings;
		private ThemeSettings themeSettings;
		private IThemeManager themeManager;
		private Guid selectedTheme;

		/********************************************************************/
		/// <summary>
		/// Initialize the form
		///
		/// Called from FormCreatorService
		/// </summary>
		/********************************************************************/
		public void InitializeBaseForm(IMainWindowApi mainWindowApi, ISettingsFactory settingsFactory, OptionSettings optionSettings, ThemeSettings themeSettings, IThemeManager themeManager)
		{
			// Remember the arguments
			this.mainWindowApi = mainWindowApi;
			allWindowSettings = settingsFactory.GetSettings();
			this.themeSettings = themeSettings;
			this.themeManager = themeManager;

			// Find current theme ID
			selectedTheme = themeManager.CurrentTheme.Id;
			themeManager.ThemeChanged += ThemeManager_ThemeChanged;

			// Set how the window should act in the task bar and task switcher.
			// Only apply to child windows - the main window (where mainWindowApi.Form
			// is not yet initialized) should always keep its default ShowInTaskbar = true
			if (mainWindowApi.Form != null)
			{
				if (!optionSettings.SeparateWindows)
				{
					Owner = mainWindowApi.Form;
					ShowInTaskbar = false;
				}
				else
					ShowInTaskbar = optionSettings.ShowWindowsInTaskBar;
			}

			LoadWindowSettings();
		}



		/********************************************************************/
		/// <summary>
		/// Will update the window settings
		/// </summary>
		/********************************************************************/
		public void UpdateWindowSettings()
		{
			if (WindowState == FormWindowState.Normal)
			{
				// Update the settings with the window position
				windowSettings.Location = Location;

				if (AllowResizing)
					windowSettings.Size = Size;

				windowSettings.Geometry = ScreensGeometry();
			}

			windowSettings.Maximized = WindowState == FormWindowState.Maximized;
		}



		/********************************************************************/
		/// <summary>
		/// Call this to load window settings
		/// </summary>
		/********************************************************************/
		public void LoadWindowSettings()
		{
			// Load the windows settings
			string windowSettingsName = WindowSettingsName;
			if (string.IsNullOrEmpty(windowSettingsName))
				return;

			allWindowSettings.LoadSettings(windowSettingsName);

			windowSettings = new WindowSettings(allWindowSettings);

			string geometry = windowSettings.Geometry;
			if (!string.IsNullOrEmpty(geometry) && (ScreensGeometry() == geometry))
			{
				StartPosition = FormStartPosition.Manual;
				Location = windowSettings.Location;
			}

			if (AllowResizing)
			{
				Size windowSize = windowSettings.Size;

				if (windowSize.Width < MinimumSize.Width)
					windowSize.Width = MinimumSize.Width;

				if (windowSize.Height < MinimumSize.Height)
					windowSize.Height = MinimumSize.Height;

				if ((windowSize.Width != 0) && (windowSize.Height != 0))
					Size = new Size(windowSize.Width, windowSize.Height);

				bool? maximized = windowSettings.Maximized;
				if (maximized.HasValue)
					WindowState = maximized.Value ? FormWindowState.Maximized : FormWindowState.Normal;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Return the window settings name
		/// </summary>
		/********************************************************************/
		protected virtual string WindowSettingsName => null;



		/********************************************************************/
		/// <summary>
		/// Return the URL to the help page
		/// </summary>
		/********************************************************************/
		protected virtual string HelpUrl => null;



		/********************************************************************/
		/// <summary>
		/// Is called when the form is closed
		/// </summary>
		/********************************************************************/
		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			base.OnFormClosed(e);

			if (windowSettings != null)
			{
				UpdateWindowSettings();

				// Save the window settings
				allWindowSettings.SaveSettings();
				allWindowSettings = null;

				windowSettings = null;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when a key is pressed in the main window
		/// </summary>
		/********************************************************************/
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			// Check for different keyboard shortcuts
			Keys modifiers = keyData & Keys.Modifiers;
			Keys key = keyData & Keys.KeyCode;

			if (modifiers == Keys.None)
			{
				switch (key)
				{
					case Keys.Escape:
					{
						if (disableEscapeKey)
							break;

						Close();
						return true;
					}

					case Keys.F1:
					{
						if (ShowWindowSpecificHelp())
							return true;

						break;
					}

					case Keys.F9:
					{
						Guid[] availableThemes = themeManager.GetAvailableThemes().Select(x => x.Id).ToArray();
						int currentThemeIndex = availableThemes.IndexOf(selectedTheme);

						if ((currentThemeIndex + 1) == availableThemes.Length)
							currentThemeIndex = -1;

						selectedTheme = availableThemes[currentThemeIndex + 1];

						themeManager.SwitchTheme(selectedTheme);
						themeSettings.ActiveTheme = selectedTheme;

						return true;
					}
				}
			}

			return base.ProcessCmdKey(ref msg, keyData);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the theme changes
		/// </summary>
		/********************************************************************/
		private void ThemeManager_ThemeChanged(object sender, ThemeChangedEventArgs e)
		{
			selectedTheme = e.NewTheme.Id;
		}



		/********************************************************************/
		/// <summary>
		/// Find all screens geometry and return them in a single string
		/// </summary>
		/********************************************************************/
		private string ScreensGeometry()
		{
			string geometry = string.Empty;

			foreach (Screen screen in Screen.AllScreens)
				geometry += screen.WorkingArea;

			return geometry;
		}



		/********************************************************************/
		/// <summary>
		/// Open the help and navigate to the right page
		/// </summary>
		/********************************************************************/
		private bool ShowWindowSpecificHelp()
		{
			string url = HelpUrl;
			if (string.IsNullOrEmpty(url))
				return false;

			mainWindowApi.OpenHelpWindow(url);

			return true;
		}
	}
}
