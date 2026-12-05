namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	partial class ModulesPageControl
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
			loadingGroupBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox();
			doubleBufferingCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			doubleBufferingPanel = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel();
			earlyLoadLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			doubleBufferingTrackBar = new Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar();
			moduleErrorLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			moduleErrorComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			playingGroupBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox();
			neverEndingCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			neverEndingNumberTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicNumberTextBox();
			neverEndingLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			moduleEndComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			moduleEndLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			moduleListEndComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			moduleListEndLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			showingGroupBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox();
			moduleInfoOrderDownButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			moduleInfoOrderUpButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			moduleInfoOrderLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			moduleInfoOrderListBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicListBox();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			loadingGroupBox.SuspendLayout();
			doubleBufferingPanel.SuspendLayout();
			playingGroupBox.SuspendLayout();
			showingGroupBox.SuspendLayout();
			SuspendLayout();
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// loadingGroupBox
			// 
			loadingGroupBox.Controls.Add(doubleBufferingCheckBox);
			loadingGroupBox.Controls.Add(doubleBufferingPanel);
			loadingGroupBox.Controls.Add(moduleErrorLabel);
			loadingGroupBox.Controls.Add(moduleErrorComboBox);
			loadingGroupBox.Location = new System.Drawing.Point(8, 4);
			loadingGroupBox.Name = "loadingGroupBox";
			controlResource.SetResourceKey(loadingGroupBox, "IDS_SETTINGS_MODULES_LOADING");
			loadingGroupBox.Size = new System.Drawing.Size(592, 108);
			loadingGroupBox.TabIndex = 0;
			loadingGroupBox.Text = "Loading";
			// 
			// doubleBufferingCheckBox
			// 
			doubleBufferingCheckBox.Location = new System.Drawing.Point(6, 23);
			doubleBufferingCheckBox.Name = "doubleBufferingCheckBox";
			controlResource.SetResourceKey(doubleBufferingCheckBox, "IDS_SETTINGS_MODULES_LOADING_DOUBLEBUFFERING");
			doubleBufferingCheckBox.Size = new System.Drawing.Size(104, 16);
			doubleBufferingCheckBox.TabIndex = 0;
			doubleBufferingCheckBox.Text = "Double buffering";
			doubleBufferingCheckBox.CheckedChanged += DoubleBufferingCheckBox_CheckedChanged;
			// 
			// doubleBufferingPanel
			// 
			doubleBufferingPanel.Controls.Add(earlyLoadLabel);
			doubleBufferingPanel.Controls.Add(doubleBufferingTrackBar);
			doubleBufferingPanel.Enabled = false;
			doubleBufferingPanel.Location = new System.Drawing.Point(10, 44);
			doubleBufferingPanel.Name = "doubleBufferingPanel";
			doubleBufferingPanel.Size = new System.Drawing.Size(574, 30);
			doubleBufferingPanel.TabIndex = 1;
			// 
			// earlyLoadLabel
			// 
			earlyLoadLabel.Location = new System.Drawing.Point(494, 6);
			earlyLoadLabel.Name = "earlyLoadLabel";
			controlResource.SetResourceKey(earlyLoadLabel, "IDS_SETTINGS_MODULES_LOADING_EARLYLOAD");
			earlyLoadLabel.Size = new System.Drawing.Size(53, 13);
			earlyLoadLabel.TabIndex = 1;
			earlyLoadLabel.Text = "Early load";
			// 
			// doubleBufferingTrackBar
			// 
			doubleBufferingTrackBar.Location = new System.Drawing.Point(0, 0);
			doubleBufferingTrackBar.Maximum = 8;
			doubleBufferingTrackBar.Name = "doubleBufferingTrackBar";
			doubleBufferingTrackBar.Size = new System.Drawing.Size(490, 27);
			doubleBufferingTrackBar.TabIndex = 0;
			doubleBufferingTrackBar.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
			// 
			// moduleErrorLabel
			// 
			moduleErrorLabel.Location = new System.Drawing.Point(6, 82);
			moduleErrorLabel.Name = "moduleErrorLabel";
			controlResource.SetResourceKey(moduleErrorLabel, "IDS_SETTINGS_MODULES_LOADING_MODULEERROR");
			moduleErrorLabel.Size = new System.Drawing.Size(158, 13);
			moduleErrorLabel.TabIndex = 2;
			moduleErrorLabel.Text = "When a module error is reached";
			// 
			// moduleErrorComboBox
			// 
			moduleErrorComboBox.DropDownWidth = 121;
			moduleErrorComboBox.IntegralHeight = false;
			moduleErrorComboBox.Location = new System.Drawing.Point(182, 78);
			moduleErrorComboBox.Name = "moduleErrorComboBox";
			moduleErrorComboBox.Size = new System.Drawing.Size(180, 21);
			moduleErrorComboBox.TabIndex = 3;
			// 
			// playingGroupBox
			// 
			playingGroupBox.Controls.Add(neverEndingCheckBox);
			playingGroupBox.Controls.Add(neverEndingNumberTextBox);
			playingGroupBox.Controls.Add(neverEndingLabel);
			playingGroupBox.Controls.Add(moduleEndComboBox);
			playingGroupBox.Controls.Add(moduleEndLabel);
			playingGroupBox.Controls.Add(moduleListEndComboBox);
			playingGroupBox.Controls.Add(moduleListEndLabel);
			playingGroupBox.Location = new System.Drawing.Point(8, 116);
			playingGroupBox.Name = "playingGroupBox";
			controlResource.SetResourceKey(playingGroupBox, "IDS_SETTINGS_MODULES_PLAYING");
			playingGroupBox.Size = new System.Drawing.Size(592, 76);
			playingGroupBox.TabIndex = 1;
			playingGroupBox.Text = "Playing";
			// 
			// neverEndingCheckBox
			// 
			neverEndingCheckBox.Location = new System.Drawing.Point(6, 23);
			neverEndingCheckBox.Name = "neverEndingCheckBox";
			controlResource.SetResourceKey(neverEndingCheckBox, "IDS_SETTINGS_MODULES_PLAYING_NEVERENDING");
			neverEndingCheckBox.Size = new System.Drawing.Size(166, 16);
			neverEndingCheckBox.TabIndex = 0;
			neverEndingCheckBox.Text = "Never ending module timeout";
			neverEndingCheckBox.CheckedChanged += NeverEnding_CheckedChanged;
			// 
			// neverEndingNumberTextBox
			// 
			neverEndingNumberTextBox.Enabled = false;
			neverEndingNumberTextBox.Location = new System.Drawing.Point(182, 21);
			neverEndingNumberTextBox.MaxLength = 3;
			neverEndingNumberTextBox.Name = "neverEndingNumberTextBox";
			neverEndingNumberTextBox.Size = new System.Drawing.Size(32, 21);
			neverEndingNumberTextBox.TabIndex = 1;
			// 
			// neverEndingLabel
			// 
			neverEndingLabel.Location = new System.Drawing.Point(218, 24);
			neverEndingLabel.Name = "neverEndingLabel";
			controlResource.SetResourceKey(neverEndingLabel, "IDS_SETTINGS_MODULES_PLAYING_NEVERENDING_SECONDS");
			neverEndingLabel.Size = new System.Drawing.Size(47, 13);
			neverEndingLabel.TabIndex = 2;
			neverEndingLabel.Text = "seconds";
			// 
			// moduleEndComboBox
			// 
			moduleEndComboBox.DropDownWidth = 121;
			moduleEndComboBox.IntegralHeight = false;
			moduleEndComboBox.Location = new System.Drawing.Point(110, 46);
			moduleEndComboBox.Name = "moduleEndComboBox";
			moduleEndComboBox.Size = new System.Drawing.Size(180, 21);
			moduleEndComboBox.TabIndex = 4;
			// 
			// moduleEndLabel
			// 
			moduleEndLabel.Location = new System.Drawing.Point(6, 50);
			moduleEndLabel.Name = "moduleEndLabel";
			controlResource.SetResourceKey(moduleEndLabel, "IDS_SETTINGS_MODULES_PLAYING_MODULEEND");
			moduleEndLabel.Size = new System.Drawing.Size(87, 13);
			moduleEndLabel.TabIndex = 3;
			moduleEndLabel.Text = "At end of module";
			// 
			// moduleListEndComboBox
			// 
			moduleListEndComboBox.DropDownWidth = 121;
			moduleListEndComboBox.IntegralHeight = false;
			moduleListEndComboBox.Location = new System.Drawing.Point(422, 46);
			moduleListEndComboBox.Name = "moduleListEndComboBox";
			moduleListEndComboBox.Size = new System.Drawing.Size(100, 21);
			moduleListEndComboBox.TabIndex = 6;
			// 
			// moduleListEndLabel
			// 
			moduleListEndLabel.Location = new System.Drawing.Point(302, 50);
			moduleListEndLabel.Name = "moduleListEndLabel";
			controlResource.SetResourceKey(moduleListEndLabel, "IDS_SETTINGS_MODULES_PLAYING_MODULELISTEND");
			moduleListEndLabel.Size = new System.Drawing.Size(102, 13);
			moduleListEndLabel.TabIndex = 5;
			moduleListEndLabel.Text = "At end of module list";
			// 
			// showingGroupBox
			// 
			showingGroupBox.Controls.Add(moduleInfoOrderDownButton);
			showingGroupBox.Controls.Add(moduleInfoOrderUpButton);
			showingGroupBox.Controls.Add(moduleInfoOrderLabel);
			showingGroupBox.Controls.Add(moduleInfoOrderListBox);
			showingGroupBox.Location = new System.Drawing.Point(8, 196);
			showingGroupBox.Name = "showingGroupBox";
			controlResource.SetResourceKey(showingGroupBox, "IDS_SETTINGS_MODULES_SHOWING");
			showingGroupBox.Size = new System.Drawing.Size(592, 152);
			showingGroupBox.TabIndex = 2;
			showingGroupBox.Text = "Showing";
			// 
			// moduleInfoOrderDownButton
			// 
			moduleInfoOrderDownButton.Enabled = false;
			moduleInfoOrderDownButton.Location = new System.Drawing.Point(130, 80);
			moduleInfoOrderDownButton.Name = "moduleInfoOrderDownButton";
			controlResource.SetResourceKey(moduleInfoOrderDownButton, "IDS_SETTINGS_MODULES_SHOWING_MODULEINFO_DOWN");
			moduleInfoOrderDownButton.Size = new System.Drawing.Size(60, 25);
			moduleInfoOrderDownButton.TabIndex = 3;
			moduleInfoOrderDownButton.Text = "Down";
			moduleInfoOrderDownButton.Click += ModuleInfoOrderDownButton_Click;
			// 
			// moduleInfoOrderUpButton
			// 
			moduleInfoOrderUpButton.Enabled = false;
			moduleInfoOrderUpButton.Location = new System.Drawing.Point(130, 51);
			moduleInfoOrderUpButton.Name = "moduleInfoOrderUpButton";
			controlResource.SetResourceKey(moduleInfoOrderUpButton, "IDS_SETTINGS_MODULES_SHOWING_MODULEINFO_UP");
			moduleInfoOrderUpButton.Size = new System.Drawing.Size(60, 25);
			moduleInfoOrderUpButton.TabIndex = 2;
			moduleInfoOrderUpButton.Text = "Up";
			moduleInfoOrderUpButton.Click += ModuleInfoOrderUpButton_Click;
			// 
			// moduleInfoOrderLabel
			// 
			moduleInfoOrderLabel.Location = new System.Drawing.Point(6, 23);
			moduleInfoOrderLabel.Name = "moduleInfoOrderLabel";
			controlResource.SetResourceKey(moduleInfoOrderLabel, "IDS_SETTINGS_MODULES_SHOWING_MODULEINFO_ORDER");
			moduleInfoOrderLabel.Size = new System.Drawing.Size(150, 26);
			moduleInfoOrderLabel.TabIndex = 0;
			moduleInfoOrderLabel.Text = "In which order to activate tabs\r\nin Module Information window";
			// 
			// moduleInfoOrderListBox
			// 
			moduleInfoOrderListBox.Location = new System.Drawing.Point(6, 51);
			moduleInfoOrderListBox.Name = "moduleInfoOrderListBox";
			moduleInfoOrderListBox.Size = new System.Drawing.Size(120, 89);
			moduleInfoOrderListBox.TabIndex = 1;
			moduleInfoOrderListBox.SelectedIndexChanged += ModuleInfoOrderListBox_SelectedIndexChanged;
			// 
			// ModulesPageControl
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(showingGroupBox);
			Controls.Add(playingGroupBox);
			Controls.Add(loadingGroupBox);
			Name = "ModulesPageControl";
			Size = new System.Drawing.Size(608, 356);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			loadingGroupBox.ResumeLayout(false);
			loadingGroupBox.PerformLayout();
			doubleBufferingPanel.ResumeLayout(false);
			doubleBufferingPanel.PerformLayout();
			playingGroupBox.ResumeLayout(false);
			playingGroupBox.PerformLayout();
			showingGroupBox.ResumeLayout(false);
			showingGroupBox.PerformLayout();
			ResumeLayout(false);
		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox loadingGroupBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox doubleBufferingCheckBox;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel doubleBufferingPanel;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel earlyLoadLabel;
		private Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar doubleBufferingTrackBar;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel moduleErrorLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox moduleErrorComboBox;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox playingGroupBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox neverEndingCheckBox;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicNumberTextBox neverEndingNumberTextBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel neverEndingLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox moduleListEndComboBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel moduleListEndLabel;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox showingGroupBox;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicListBox moduleInfoOrderListBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel moduleInfoOrderLabel;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton moduleInfoOrderUpButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton moduleInfoOrderDownButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel moduleEndLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox moduleEndComboBox;
	}
}
