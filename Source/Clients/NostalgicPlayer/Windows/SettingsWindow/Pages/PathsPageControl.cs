/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.Settings;
using Polycode.NostalgicPlayer.Controls;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	/// <summary>
	/// Holds all the controls for the Paths tab
	/// </summary>
	public partial class PathsPageControl : UserControl, IDependencyInjectionControl, ISettingsPage
	{
		private PathSettings pathSettings;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public PathsPageControl()
		{
			InitializeComponent();
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the control
		///
		/// Called from FormCreatorService
		/// </summary>
		/********************************************************************/
		public void InitializeControl(PathSettings pathSettings)
		{
			// Remember the arguments
			this.pathSettings = pathSettings;
		}

		#region ISettingsPage implementation
		/********************************************************************/
		/// <summary>
		/// Will prepare to handle the settings
		/// </summary>
		/********************************************************************/
		public void InitSettings(ISettings windowSettings)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Will make a backup of settings that can be changed in real-time
		/// </summary>
		/********************************************************************/
		public void MakeBackup()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Will read the settings and set all the controls
		/// </summary>
		/********************************************************************/
		public void ReadSettings()
		{
			startScanTextBox.Text = pathSettings.StartScan;
			modulesTextBox.Text = pathSettings.Modules;
			listsTextBox.Text = pathSettings.ModuleList;
			modLibraryTextBox.Text = pathSettings.ModLibrary;
			themesTextBox.Text = pathSettings.Themes;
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
			pathSettings.StartScan = startScanTextBox.Text;
			pathSettings.Modules = modulesTextBox.Text;
			pathSettings.ModuleList = listsTextBox.Text;
			pathSettings.ModLibrary = modLibraryTextBox.Text;
			pathSettings.Themes = themesTextBox.Text;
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
		/// Is called when the user clicked the start scan button
		/// </summary>
		/********************************************************************/
		private void StartScanButton_Click(object sender, EventArgs e)
		{
			string newDirectory = SelectDirectory(startScanTextBox.Text);
			if (!string.IsNullOrEmpty(newDirectory))
				startScanTextBox.Text = newDirectory;
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicked the modules button
		/// </summary>
		/********************************************************************/
		private void ModulesButton_Click(object sender, EventArgs e)
		{
			string newDirectory = SelectDirectory(modulesTextBox.Text);
			if (!string.IsNullOrEmpty(newDirectory))
				modulesTextBox.Text = newDirectory;
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicked the lists button
		/// </summary>
		/********************************************************************/
		private void ListsButton_Click(object sender, EventArgs e)
		{
			string newDirectory = SelectDirectory(listsTextBox.Text);
			if (!string.IsNullOrEmpty(newDirectory))
				listsTextBox.Text = newDirectory;
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicked the module library button
		/// </summary>
		/********************************************************************/
		private void ModLibraryButton_Click(object sender, EventArgs e)
		{
			string newDirectory = SelectDirectory(modLibraryTextBox.Text);
			if (!string.IsNullOrEmpty(newDirectory))
				modLibraryTextBox.Text = newDirectory;
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicked the theme button
		/// </summary>
		/********************************************************************/
		private void Themes_Click(object sender, EventArgs e)
		{
			string newDirectory = SelectDirectory(themesTextBox.Text);
			if (!string.IsNullOrEmpty(newDirectory))
				themesTextBox.Text = newDirectory;
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Show a directory chooser and return the path. Null if no path
		/// has been selected
		/// </summary>
		/********************************************************************/
		private string SelectDirectory(string startDirectory)
		{
			using (FolderBrowserDialog dialog = new FolderBrowserDialog())
			{
				dialog.SelectedPath = startDirectory;

				if (dialog.ShowDialog() == DialogResult.OK)
					return dialog.SelectedPath;
			}

			return null;
		}
		#endregion
	}
}
