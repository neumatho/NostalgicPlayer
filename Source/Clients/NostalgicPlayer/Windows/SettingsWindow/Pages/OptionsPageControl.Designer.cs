
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	partial class OptionsPageControl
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

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			controlResource = new Polycode.NostalgicPlayer.Controls.Components.ControlResource();
			generalGroupBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox();
			addJumpCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			addToListCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			rememberListCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			rememberListPanel = new System.Windows.Forms.Panel();
			rememberModulePositionCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			rememberListPositionCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			tooltipsCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			showNameInTitleCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			showListNumberCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			showFullPathCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			separateWindowsCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			windowPanel = new System.Windows.Forms.Panel();
			showWindowsInTaskBarCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			useMediaControlsCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			useDatabaseCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			scanFilesCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			scanFilesPanel = new System.Windows.Forms.Panel();
			extractPlayingTimeCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			removeUnknownCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			generalGroupBox.SuspendLayout();
			rememberListPanel.SuspendLayout();
			windowPanel.SuspendLayout();
			scanFilesPanel.SuspendLayout();
			SuspendLayout();
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// generalGroupBox
			// 
			generalGroupBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			generalGroupBox.Controls.Add(addJumpCheckBox);
			generalGroupBox.Controls.Add(addToListCheckBox);
			generalGroupBox.Controls.Add(rememberListCheckBox);
			generalGroupBox.Controls.Add(rememberListPanel);
			generalGroupBox.Controls.Add(tooltipsCheckBox);
			generalGroupBox.Controls.Add(showNameInTitleCheckBox);
			generalGroupBox.Controls.Add(showListNumberCheckBox);
			generalGroupBox.Controls.Add(showFullPathCheckBox);
			generalGroupBox.Controls.Add(separateWindowsCheckBox);
			generalGroupBox.Controls.Add(windowPanel);
			generalGroupBox.Controls.Add(useMediaControlsCheckBox);
			generalGroupBox.Controls.Add(useDatabaseCheckBox);
			generalGroupBox.Controls.Add(scanFilesCheckBox);
			generalGroupBox.Controls.Add(scanFilesPanel);
			generalGroupBox.Location = new System.Drawing.Point(8, 4);
			generalGroupBox.Name = "generalGroupBox";
			controlResource.SetResourceKey(generalGroupBox, "IDS_SETTINGS_OPTIONS_GENERAL");
			generalGroupBox.Size = new System.Drawing.Size(592, 175);
			generalGroupBox.TabIndex = 0;
			generalGroupBox.Text = "General";
			// 
			// addJumpCheckBox
			// 
			addJumpCheckBox.Location = new System.Drawing.Point(6, 23);
			addJumpCheckBox.Name = "addJumpCheckBox";
			controlResource.SetResourceKey(addJumpCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_ADDJUMP");
			addJumpCheckBox.Size = new System.Drawing.Size(134, 16);
			addJumpCheckBox.TabIndex = 0;
			addJumpCheckBox.Text = "Jump to added module";
			// 
			// addToListCheckBox
			// 
			addToListCheckBox.Location = new System.Drawing.Point(6, 44);
			addToListCheckBox.Name = "addToListCheckBox";
			controlResource.SetResourceKey(addToListCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_ADDTOLIST");
			addToListCheckBox.Size = new System.Drawing.Size(122, 16);
			addToListCheckBox.TabIndex = 1;
			addToListCheckBox.Text = "Add to list as default";
			// 
			// rememberListCheckBox
			// 
			rememberListCheckBox.Location = new System.Drawing.Point(6, 65);
			rememberListCheckBox.Name = "rememberListCheckBox";
			controlResource.SetResourceKey(rememberListCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_REMEMBERLIST");
			rememberListCheckBox.Size = new System.Drawing.Size(129, 16);
			rememberListCheckBox.TabIndex = 2;
			rememberListCheckBox.Text = "Remember list on exit";
			rememberListCheckBox.CheckedChanged += RememberListCheckBox_CheckedChanged;
			// 
			// rememberListPanel
			// 
			rememberListPanel.BackColor = System.Drawing.Color.Transparent;
			rememberListPanel.Controls.Add(rememberModulePositionCheckBox);
			rememberListPanel.Controls.Add(rememberListPositionCheckBox);
			rememberListPanel.Enabled = false;
			rememberListPanel.Location = new System.Drawing.Point(14, 86);
			rememberListPanel.Name = "rememberListPanel";
			rememberListPanel.Size = new System.Drawing.Size(170, 38);
			rememberListPanel.TabIndex = 3;
			// 
			// rememberModulePositionCheckBox
			// 
			rememberModulePositionCheckBox.Location = new System.Drawing.Point(0, 21);
			rememberModulePositionCheckBox.Name = "rememberModulePositionCheckBox";
			controlResource.SetResourceKey(rememberModulePositionCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_REMEMBERMODULEPOSITION");
			rememberModulePositionCheckBox.Size = new System.Drawing.Size(157, 16);
			rememberModulePositionCheckBox.TabIndex = 1;
			rememberModulePositionCheckBox.Text = "Remember module position";
			// 
			// rememberListPositionCheckBox
			// 
			rememberListPositionCheckBox.Location = new System.Drawing.Point(0, 0);
			rememberListPositionCheckBox.Name = "rememberListPositionCheckBox";
			controlResource.SetResourceKey(rememberListPositionCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_REMEMBERLISTPOSITION");
			rememberListPositionCheckBox.Size = new System.Drawing.Size(154, 16);
			rememberListPositionCheckBox.TabIndex = 0;
			rememberListPositionCheckBox.Text = "Remember playing module";
			rememberListPositionCheckBox.CheckedChanged += RememberListPositionCheckBox_CheckedChanged;
			// 
			// tooltipsCheckBox
			// 
			tooltipsCheckBox.Location = new System.Drawing.Point(202, 23);
			tooltipsCheckBox.Name = "tooltipsCheckBox";
			controlResource.SetResourceKey(tooltipsCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_TOOLTIPS");
			tooltipsCheckBox.Size = new System.Drawing.Size(96, 16);
			tooltipsCheckBox.TabIndex = 6;
			tooltipsCheckBox.Text = "Button tool tips";
			// 
			// showNameInTitleCheckBox
			// 
			showNameInTitleCheckBox.Location = new System.Drawing.Point(202, 44);
			showNameInTitleCheckBox.Name = "showNameInTitleCheckBox";
			controlResource.SetResourceKey(showNameInTitleCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_SHOWNAME");
			showNameInTitleCheckBox.Size = new System.Drawing.Size(167, 16);
			showNameInTitleCheckBox.TabIndex = 7;
			showNameInTitleCheckBox.Text = "Show module name in titlebar";
			// 
			// showListNumberCheckBox
			// 
			showListNumberCheckBox.Location = new System.Drawing.Point(6, 128);
			showListNumberCheckBox.Name = "showListNumberCheckBox";
			controlResource.SetResourceKey(showListNumberCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_SHOWLISTNUMBER");
			showListNumberCheckBox.Size = new System.Drawing.Size(142, 16);
			showListNumberCheckBox.TabIndex = 4;
			showListNumberCheckBox.Text = "Show item number in list";
			// 
			// showFullPathCheckBox
			// 
			showFullPathCheckBox.Location = new System.Drawing.Point(6, 149);
			showFullPathCheckBox.Name = "showFullPathCheckBox";
			controlResource.SetResourceKey(showFullPathCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_SHOWFULLPATH");
			showFullPathCheckBox.Size = new System.Drawing.Size(120, 16);
			showFullPathCheckBox.TabIndex = 5;
			showFullPathCheckBox.Text = "Show full path in list";
			// 
			// separateWindowsCheckBox
			// 
			separateWindowsCheckBox.Location = new System.Drawing.Point(202, 65);
			separateWindowsCheckBox.Name = "separateWindowsCheckBox";
			controlResource.SetResourceKey(separateWindowsCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_SEPARATEWINDOWS");
			separateWindowsCheckBox.Size = new System.Drawing.Size(169, 28);
			separateWindowsCheckBox.TabIndex = 8;
			separateWindowsCheckBox.Text = "Separate each window in task\r\nswitcher";
			separateWindowsCheckBox.CheckedChanged += SeparateWindows_CheckedChanged;
			// 
			// windowPanel
			// 
			windowPanel.BackColor = System.Drawing.Color.Transparent;
			windowPanel.Controls.Add(showWindowsInTaskBarCheckBox);
			windowPanel.Enabled = false;
			windowPanel.Location = new System.Drawing.Point(210, 99);
			windowPanel.Name = "windowPanel";
			windowPanel.Size = new System.Drawing.Size(186, 17);
			windowPanel.TabIndex = 9;
			// 
			// showWindowsInTaskBarCheckBox
			// 
			showWindowsInTaskBarCheckBox.Location = new System.Drawing.Point(0, 0);
			showWindowsInTaskBarCheckBox.Name = "showWindowsInTaskBarCheckBox";
			controlResource.SetResourceKey(showWindowsInTaskBarCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_SHOWWINDOWSINTASKBAR");
			showWindowsInTaskBarCheckBox.Size = new System.Drawing.Size(163, 16);
			showWindowsInTaskBarCheckBox.TabIndex = 0;
			showWindowsInTaskBarCheckBox.Text = "Show all windows in task bar";
			// 
			// useMediaControlsCheckBox
			// 
			useMediaControlsCheckBox.Location = new System.Drawing.Point(202, 128);
			useMediaControlsCheckBox.Name = "useMediaControlsCheckBox";
			controlResource.SetResourceKey(useMediaControlsCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_USEMEDIACONTROLS");
			useMediaControlsCheckBox.Size = new System.Drawing.Size(164, 16);
			useMediaControlsCheckBox.TabIndex = 10;
			useMediaControlsCheckBox.Text = "Use Windows media controls";
			// 
			// useDatabaseCheckBox
			// 
			useDatabaseCheckBox.Location = new System.Drawing.Point(402, 23);
			useDatabaseCheckBox.Name = "useDatabaseCheckBox";
			controlResource.SetResourceKey(useDatabaseCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_USEDATABASE");
			useDatabaseCheckBox.Size = new System.Drawing.Size(169, 28);
			useDatabaseCheckBox.TabIndex = 11;
			useDatabaseCheckBox.Text = "Use database to store module\r\ninformation";
			// 
			// scanFilesCheckBox
			// 
			scanFilesCheckBox.Location = new System.Drawing.Point(402, 57);
			scanFilesCheckBox.Name = "scanFilesCheckBox";
			controlResource.SetResourceKey(scanFilesCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_SCANFILES");
			scanFilesCheckBox.Size = new System.Drawing.Size(104, 16);
			scanFilesCheckBox.TabIndex = 12;
			scanFilesCheckBox.Text = "Scan added files";
			scanFilesCheckBox.CheckedChanged += ScanFiles_CheckedChanged;
			// 
			// scanFilesPanel
			// 
			scanFilesPanel.Controls.Add(extractPlayingTimeCheckBox);
			scanFilesPanel.Controls.Add(removeUnknownCheckBox);
			scanFilesPanel.Enabled = false;
			scanFilesPanel.Location = new System.Drawing.Point(410, 78);
			scanFilesPanel.Name = "scanFilesPanel";
			scanFilesPanel.Size = new System.Drawing.Size(177, 38);
			scanFilesPanel.TabIndex = 13;
			// 
			// extractPlayingTimeCheckBox
			// 
			extractPlayingTimeCheckBox.Location = new System.Drawing.Point(0, 21);
			extractPlayingTimeCheckBox.Name = "extractPlayingTimeCheckBox";
			controlResource.SetResourceKey(extractPlayingTimeCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_EXTRACTPLAYINGTIME");
			extractPlayingTimeCheckBox.Size = new System.Drawing.Size(131, 20);
			extractPlayingTimeCheckBox.TabIndex = 1;
			extractPlayingTimeCheckBox.Text = "Extract playing time";
			// 
			// removeUnknownCheckBox
			// 
			removeUnknownCheckBox.Location = new System.Drawing.Point(0, 0);
			removeUnknownCheckBox.Name = "removeUnknownCheckBox";
			controlResource.SetResourceKey(removeUnknownCheckBox, "IDS_SETTINGS_OPTIONS_GENERAL_REMOVEUNKNOWN");
			removeUnknownCheckBox.Size = new System.Drawing.Size(172, 20);
			removeUnknownCheckBox.TabIndex = 0;
			removeUnknownCheckBox.Text = "Remove unknown modules";
			// 
			// OptionsPageControl
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(generalGroupBox);
			Name = "OptionsPageControl";
			Size = new System.Drawing.Size(608, 356);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			generalGroupBox.ResumeLayout(false);
			rememberListPanel.ResumeLayout(false);
			windowPanel.ResumeLayout(false);
			scanFilesPanel.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox generalGroupBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox addJumpCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox addToListCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox rememberListCheckBox;
		private System.Windows.Forms.Panel rememberListPanel;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox rememberModulePositionCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox rememberListPositionCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox tooltipsCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox showNameInTitleCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox showListNumberCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox scanFilesCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox useDatabaseCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox separateWindowsCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox showWindowsInTaskBarCheckBox;
		private System.Windows.Forms.Panel windowPanel;
		private System.Windows.Forms.Panel scanFilesPanel;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox extractPlayingTimeCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox removeUnknownCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox showFullPathCheckBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox useMediaControlsCheckBox;
	}
}
