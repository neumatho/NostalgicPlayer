
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow
{
	partial class SettingsWindowForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsWindowForm));
			tabControl = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTab();
			tabOptionsPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			optionsPageControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.OptionsPageControl();
			tabModulesPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			modulesPageControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.ModulesPageControl();
			tabPathsPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			pathsPageControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.PathsPageControl();
			tabMixerPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			mixerPageControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.MixerPageControl();
			tabThemesPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			tabAgentsPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			agentsPageControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentsPageControl();
			controlResource = new Polycode.NostalgicPlayer.Controls.Components.ControlResource();
			applyButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			bigFontConfiguration = new Polycode.NostalgicPlayer.Controls.Components.FontConfiguration(components);
			cancelButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			okButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			themesPageControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.ThemesPageControl();
			((System.ComponentModel.ISupportInitialize)tabControl).BeginInit();
			tabControl.SuspendLayout();
			tabOptionsPage.SuspendLayout();
			tabModulesPage.SuspendLayout();
			tabPathsPage.SuspendLayout();
			tabMixerPage.SuspendLayout();
			tabThemesPage.SuspendLayout();
			tabAgentsPage.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			SuspendLayout();
			// 
			// tabControl
			// 
			tabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			tabControl.Controls.Add(tabOptionsPage);
			tabControl.Controls.Add(tabModulesPage);
			tabControl.Controls.Add(tabPathsPage);
			tabControl.Controls.Add(tabMixerPage);
			tabControl.Controls.Add(tabThemesPage);
			tabControl.Controls.Add(tabAgentsPage);
			tabControl.Location = new System.Drawing.Point(8, 8);
			tabControl.Name = "tabControl";
			tabControl.SelectedIndex = 0;
			tabControl.Size = new System.Drawing.Size(610, 383);
			tabControl.TabIndex = 0;
			tabControl.UseAlternativeBackgroundColor = true;
			// 
			// tabOptionsPage
			// 
			tabOptionsPage.Controls.Add(optionsPageControl);
			tabOptionsPage.Location = new System.Drawing.Point(1, 24);
			tabOptionsPage.MinimumSize = new System.Drawing.Size(50, 50);
			tabOptionsPage.Name = "tabOptionsPage";
			tabOptionsPage.Size = new System.Drawing.Size(608, 356);
			tabOptionsPage.TabIndex = 0;
			// 
			// optionsPageControl
			// 
			optionsPageControl.BackColor = System.Drawing.Color.Transparent;
			optionsPageControl.Dock = System.Windows.Forms.DockStyle.Fill;
			optionsPageControl.Location = new System.Drawing.Point(0, 0);
			optionsPageControl.Name = "optionsPageControl";
			optionsPageControl.Size = new System.Drawing.Size(608, 356);
			optionsPageControl.TabIndex = 0;
			// 
			// tabModulesPage
			// 
			tabModulesPage.Controls.Add(modulesPageControl);
			tabModulesPage.Location = new System.Drawing.Point(1, 24);
			tabModulesPage.MinimumSize = new System.Drawing.Size(50, 50);
			tabModulesPage.Name = "tabModulesPage";
			tabModulesPage.Size = new System.Drawing.Size(608, 356);
			tabModulesPage.TabIndex = 1;
			// 
			// modulesPageControl
			// 
			modulesPageControl.BackColor = System.Drawing.Color.Transparent;
			modulesPageControl.Dock = System.Windows.Forms.DockStyle.Fill;
			modulesPageControl.Location = new System.Drawing.Point(0, 0);
			modulesPageControl.Name = "modulesPageControl";
			modulesPageControl.Size = new System.Drawing.Size(608, 356);
			modulesPageControl.TabIndex = 0;
			// 
			// tabPathsPage
			// 
			tabPathsPage.Controls.Add(pathsPageControl);
			tabPathsPage.Location = new System.Drawing.Point(1, 24);
			tabPathsPage.MinimumSize = new System.Drawing.Size(50, 50);
			tabPathsPage.Name = "tabPathsPage";
			tabPathsPage.Size = new System.Drawing.Size(608, 356);
			tabPathsPage.TabIndex = 2;
			// 
			// pathsPageControl
			// 
			pathsPageControl.BackColor = System.Drawing.Color.Transparent;
			pathsPageControl.Dock = System.Windows.Forms.DockStyle.Fill;
			pathsPageControl.Location = new System.Drawing.Point(0, 0);
			pathsPageControl.Name = "pathsPageControl";
			pathsPageControl.Size = new System.Drawing.Size(608, 356);
			pathsPageControl.TabIndex = 0;
			// 
			// tabMixerPage
			// 
			tabMixerPage.Controls.Add(mixerPageControl);
			tabMixerPage.Location = new System.Drawing.Point(1, 24);
			tabMixerPage.MinimumSize = new System.Drawing.Size(50, 50);
			tabMixerPage.Name = "tabMixerPage";
			tabMixerPage.Size = new System.Drawing.Size(608, 356);
			tabMixerPage.TabIndex = 3;
			// 
			// mixerPageControl
			// 
			mixerPageControl.BackColor = System.Drawing.Color.Transparent;
			mixerPageControl.Dock = System.Windows.Forms.DockStyle.Fill;
			mixerPageControl.Location = new System.Drawing.Point(0, 0);
			mixerPageControl.Name = "mixerPageControl";
			mixerPageControl.Size = new System.Drawing.Size(608, 356);
			mixerPageControl.TabIndex = 0;
			// 
			// tabThemesPage
			// 
			tabThemesPage.Controls.Add(themesPageControl);
			tabThemesPage.Location = new System.Drawing.Point(1, 24);
			tabThemesPage.Name = "tabThemesPage";
			tabThemesPage.Size = new System.Drawing.Size(608, 356);
			tabThemesPage.TabIndex = 5;
			// 
			// tabAgentsPage
			// 
			tabAgentsPage.Controls.Add(agentsPageControl);
			tabAgentsPage.Location = new System.Drawing.Point(1, 24);
			tabAgentsPage.MinimumSize = new System.Drawing.Size(50, 50);
			tabAgentsPage.Name = "tabAgentsPage";
			tabAgentsPage.Size = new System.Drawing.Size(608, 356);
			tabAgentsPage.TabIndex = 4;
			// 
			// agentsPageControl
			// 
			agentsPageControl.BackColor = System.Drawing.Color.Transparent;
			agentsPageControl.Dock = System.Windows.Forms.DockStyle.Fill;
			agentsPageControl.Location = new System.Drawing.Point(0, 0);
			agentsPageControl.Name = "agentsPageControl";
			agentsPageControl.Size = new System.Drawing.Size(608, 356);
			agentsPageControl.TabIndex = 0;
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// applyButton
			// 
			applyButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			applyButton.Location = new System.Drawing.Point(528, 399);
			applyButton.Name = "applyButton";
			controlResource.SetResourceKey(applyButton, "IDS_SETTINGS_BUTTON_APPLY");
			applyButton.Size = new System.Drawing.Size(90, 25);
			applyButton.TabIndex = 3;
			applyButton.Text = "Apply";
			applyButton.UseFont = bigFontConfiguration;
			applyButton.Click += ApplyButton_Click;
			// 
			// bigFontConfiguration
			// 
			bigFontConfiguration.FontSize = 1;
			// 
			// cancelButton
			// 
			cancelButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			cancelButton.Location = new System.Drawing.Point(430, 399);
			cancelButton.Name = "cancelButton";
			controlResource.SetResourceKey(cancelButton, "IDS_SETTINGS_BUTTON_CANCEL");
			cancelButton.Size = new System.Drawing.Size(90, 25);
			cancelButton.TabIndex = 2;
			cancelButton.Text = "Cancel";
			cancelButton.UseFont = bigFontConfiguration;
			cancelButton.Click += CancelButton_Click;
			// 
			// okButton
			// 
			okButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			okButton.Location = new System.Drawing.Point(332, 399);
			okButton.Name = "okButton";
			controlResource.SetResourceKey(okButton, "IDS_SETTINGS_BUTTON_OK");
			okButton.Size = new System.Drawing.Size(90, 25);
			okButton.TabIndex = 1;
			okButton.Text = "Ok";
			okButton.UseFont = bigFontConfiguration;
			okButton.Click += OkButton_Click;
			// 
			// themesPageControl
			// 
			themesPageControl.BackColor = System.Drawing.Color.Transparent;
			themesPageControl.Dock = System.Windows.Forms.DockStyle.Fill;
			themesPageControl.Location = new System.Drawing.Point(0, 0);
			themesPageControl.Name = "themesPageControl";
			themesPageControl.Size = new System.Drawing.Size(608, 356);
			themesPageControl.TabIndex = 0;
			// 
			// SettingsWindowForm
			// 
			AllowResizing = false;
			ClientSize = new System.Drawing.Size(626, 432);
			Controls.Add(okButton);
			Controls.Add(cancelButton);
			Controls.Add(applyButton);
			Controls.Add(tabControl);
			Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "SettingsWindowForm";
			FormClosed += SettingsWindowForm_FormClosed;
			((System.ComponentModel.ISupportInitialize)tabControl).EndInit();
			tabControl.ResumeLayout(false);
			tabOptionsPage.ResumeLayout(false);
			tabModulesPage.ResumeLayout(false);
			tabPathsPage.ResumeLayout(false);
			tabMixerPage.ResumeLayout(false);
			tabThemesPage.ResumeLayout(false);
			tabAgentsPage.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			ResumeLayout(false);
		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTab tabControl;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage tabPathsPage;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage tabMixerPage;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage tabAgentsPage;
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton applyButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton cancelButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton okButton;
		private Pages.PathsPageControl pathsPageControl;
		private Pages.MixerPageControl mixerPageControl;
		private Pages.AgentsPageControl agentsPageControl;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage tabOptionsPage;
		private Pages.OptionsPageControl optionsPageControl;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage tabModulesPage;
		private Pages.ModulesPageControl modulesPageControl;
		private NostalgicPlayer.Controls.Components.FontConfiguration bigFontConfiguration;
		private Controls.Containers.NostalgicTabPage tabThemesPage;
		private Pages.ThemesPageControl themesPageControl;
	}
}