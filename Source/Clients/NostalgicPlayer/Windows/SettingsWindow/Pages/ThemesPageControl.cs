/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.Settings;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.MainWindow;
using Polycode.NostalgicPlayer.Controls;
using Polycode.NostalgicPlayer.Controls.Components;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	/// <summary>
	/// Holds all the controls for the Theme tab
	/// </summary>
	public partial class ThemesPageControl : UserControl, ISettingsPage, IDependencyInjectionControl
	{
		private class ThemeInfo
		{
			public Guid Id
			{
				get; set;
			}
			public string Name
			{
				get; set;
			}
			public string Description
			{
				get; set;
			}

			public override string ToString()
			{
				return Name;
			}
		}

		private IThemeManager themeManager;
		private ThemeSettings themeSettings;
		private PathSettings pathSettings;
		private IThemeFileService themeFileService;
		private IMainWindowApi mainWindowApi;

		private Guid originalThemeId;

		private OpenFileDialog loadFileDialog;
		private SaveFileDialog saveFileDialog;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ThemesPageControl()
		{
			InitializeComponent();

			Disposed += OnDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the control
		///
		/// Called from FormCreatorService
		/// </summary>
		/********************************************************************/
		public void InitializeControl(IThemeManager themeManager, ThemeSettings themeSettings, PathSettings pathSettings, IThemeFileService themeFileService, IMainWindowApi mainWindowApi)
		{
			this.themeManager = themeManager;
			this.themeSettings = themeSettings;
			this.pathSettings = pathSettings;
			this.themeFileService = themeFileService;
			this.mainWindowApi = mainWindowApi;

			themeManager.AfterThemeChange += ThemeManager_AfterThemeChange;
		}

		#region ISettingsPage implementation
		/********************************************************************/
		/// <summary>
		/// Will prepare to handle the settings
		/// </summary>
		/********************************************************************/
		public void InitSettings(ISettings windowSettings)
		{
			ReloadThemes();
		}



		/********************************************************************/
		/// <summary>
		/// Will make a backup of settings that can be changed in real-time
		/// </summary>
		/********************************************************************/
		public void MakeBackup()
		{
			originalThemeId = themeSettings.ActiveTheme;
		}



		/********************************************************************/
		/// <summary>
		/// Will read the settings and set all the controls
		/// </summary>
		/********************************************************************/
		public void ReadSettings()
		{
			SelectCurrentTheme();
		}



		/********************************************************************/
		/// <summary>
		/// Will read the window settings
		/// </summary>
		/********************************************************************/
		public void ReadWindowSettings()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Will read the data from the controls and store them in the
		/// settings
		/// </summary>
		/********************************************************************/
		public void WriteSettings()
		{
			ThemeInfo themeInfo = (ThemeInfo)themesListBox.SelectedItem;
			themeSettings.ActiveTheme = themeInfo.Id;
		}



		/********************************************************************/
		/// <summary>
		/// Will store window specific settings
		/// </summary>
		/********************************************************************/
		public void WriteWindowSettings()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Will restore real-time values
		/// </summary>
		/********************************************************************/
		public void CancelSettings()
		{
			themeSettings.ActiveTheme = originalThemeId;

			themeManager.SwitchTheme(originalThemeId);
		}



		/********************************************************************/
		/// <summary>
		/// Will refresh the page when a module is loaded/ejected
		/// </summary>
		/********************************************************************/
		public void RefreshWindow()
		{
		}
		#endregion

		#region Event handlers
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void OnDisposed(object sender, EventArgs e)
		{
			if (themeManager != null)
				themeManager.AfterThemeChange -= ThemeManager_AfterThemeChange;

			// Destroy the load file dialog
			if (loadFileDialog != null)
			{
				loadFileDialog.Dispose();
				loadFileDialog = null;
			}

			// Destroy the save file dialog
			if (saveFileDialog != null)
			{
				saveFileDialog.Dispose();
				saveFileDialog = null;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the theme has been changed from somewhere else,
		/// e.g. by pressing F9, so the list follows the current theme
		/// </summary>
		/********************************************************************/
		private void ThemeManager_AfterThemeChange(object sender, EventArgs e)
		{
			SelectCurrentTheme();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when a new theme is selected
		/// </summary>
		/********************************************************************/
		private void Themes_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (themesListBox.SelectedItem is not ThemeInfo themeInfo)
				return;

			themeSettings.ActiveTheme = themeInfo.Id;

			descriptionText.Text = themeInfo.Description;

			themeManager.SwitchTheme(themeInfo.Id);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the import button is clicked
		/// </summary>
		/********************************************************************/
		private void Import_Click(object sender, EventArgs e)
		{
			if (ShowLoadFileDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					ImportTheme(loadFileDialog.FileName);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the export button is clicked
		/// </summary>
		/********************************************************************/
		private void Export_Click(object sender, EventArgs e)
		{
			if (ShowSaveFileDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					ExportTheme(saveFileDialog.FileName);
				}
			}
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Will reload all the themes into the list
		/// </summary>
		/********************************************************************/
		private void ReloadThemes()
		{
			// Fill the list with all the themes
			themesListBox.Items.Clear();

			themesListBox.BeginUpdate();

			try
			{
				foreach (ITheme theme in themeManager.GetAvailableThemes())
				{
					themesListBox.Items.Add(new ThemeInfo
					{
						Id = theme.Id,
						Name = theme.Name,
						Description = theme.Description
					});
				}
			}
			finally
			{
				themesListBox.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will reload all the themes into the list
		/// </summary>
		/********************************************************************/
		private void SelectCurrentTheme()
		{
			for (int i = 0; i < themesListBox.Items.Count; i++)
			{
				ThemeInfo themeInfo = (ThemeInfo)themesListBox.Items[i];

				if (themeInfo.Id == themeManager.CurrentTheme.Id)
				{
					themesListBox.SelectedIndex = i;
					break;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will show the file dialog where the user can select where to
		/// import a theme
		/// </summary>
		/********************************************************************/
		private DialogResult ShowLoadFileDialog()
		{
			// Create the dialog if not already created
			if (loadFileDialog == null)
			{
				loadFileDialog = new OpenFileDialog();
				loadFileDialog.InitialDirectory = null;
				loadFileDialog.DefaultExt = "nptm";
				loadFileDialog.Filter = "Theme files|*.nptm";
			}

			DialogResult result = loadFileDialog.ShowDialog();

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// Will show the file dialog where the user can select where to
		/// save the selected theme
		/// </summary>
		/********************************************************************/
		private DialogResult ShowSaveFileDialog()
		{
			// Create the dialog if not already created
			if (saveFileDialog == null)
			{
				saveFileDialog = new SaveFileDialog();
				saveFileDialog.InitialDirectory = null;
				saveFileDialog.DefaultExt = "nptm";
				saveFileDialog.Filter = "Theme files|*.nptm";
			}

			DialogResult result = saveFileDialog.ShowDialog();

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// Will import a new theme
		/// </summary>
		/********************************************************************/
		private void ImportTheme(string fileName)
		{
			try
			{
				ITheme theme;

				// Open the file
				using (StreamReader sr = new StreamReader(fileName))
				{
					string jsonFormat = sr.ReadToEnd();
					theme = themeFileService.Import(jsonFormat);
				}

				if (!themeManager.AddTheme(theme, out string errorMessage))
				{
					mainWindowApi.ShowSimpleErrorMessage(errorMessage, this);
					return;
				}

				themeManager.SwitchTheme(theme.Id, true);

				ReloadThemes();
				SelectCurrentTheme();

				string exportPath = pathSettings.ExportThemePath;
				string exportFile = Path.Combine(exportPath, theme.Name + ".nptm");

				Directory.CreateDirectory(exportPath);

				ExportTheme(Path.Combine(exportFile));
			}
			catch (Exception ex)
			{
				// Show error
				mainWindowApi.ShowSimpleErrorMessage(string.Format(Resources.IDS_ERR_LOAD_THEME, ex.Message));
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will export the selected theme
		/// </summary>
		/********************************************************************/
		private void ExportTheme(string fileName)
		{
			try
			{
				string jsonFormat = themeFileService.Export(themeManager.CurrentTheme);

				// Open the file
				using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
				{
					sw.Write(jsonFormat);
				}
			}
			catch (Exception ex)
			{
				// Show error
				mainWindowApi.ShowSimpleErrorMessage(string.Format(Resources.IDS_ERR_SAVE_THEME, ex.Message), this);
			}
		}
		#endregion
	}
}
