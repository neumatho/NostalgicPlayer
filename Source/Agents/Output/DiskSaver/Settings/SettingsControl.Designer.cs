
namespace Polycode.NostalgicPlayer.Agent.Output.DiskSaver.Settings
{
	partial class SettingsControl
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
			pathLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			eigthBitRadioButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton();
			sixthteenBitRadioButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton();
			thirtytwoRadioButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton();
			stereoRadioButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton();
			monoRadioButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton();
			formatLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			passThroughLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			frequencyLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			infoLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			pathTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			pathButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			bitPanel = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel();
			channelPanel = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel();
			formatComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			formatSettingsButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			passThroughComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			frequencyTrackBar = new Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar();
			frequencyValueLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			frequencyPanel = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			bitPanel.SuspendLayout();
			channelPanel.SuspendLayout();
			frequencyPanel.SuspendLayout();
			SuspendLayout();
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Agent.Output.DiskSaver.Resources";
			// 
			// pathLabel
			// 
			pathLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			pathLabel.Location = new System.Drawing.Point(4, 40);
			pathLabel.Name = "pathLabel";
			controlResource.SetResourceKey(pathLabel, "IDS_SETTINGS_PATH");
			pathLabel.Size = new System.Drawing.Size(33, 16);
			pathLabel.TabIndex = 1;
			pathLabel.Text = "Path";
			// 
			// eigthBitRadioButton
			// 
			eigthBitRadioButton.Location = new System.Drawing.Point(0, 0);
			eigthBitRadioButton.Name = "eigthBitRadioButton";
			controlResource.SetResourceKey(eigthBitRadioButton, "IDS_SETTINGS_8BIT");
			eigthBitRadioButton.Size = new System.Drawing.Size(43, 16);
			eigthBitRadioButton.TabIndex = 0;
			eigthBitRadioButton.Text = "8 bit";
			// 
			// sixthteenBitRadioButton
			// 
			sixthteenBitRadioButton.Location = new System.Drawing.Point(0, 20);
			sixthteenBitRadioButton.Name = "sixthteenBitRadioButton";
			controlResource.SetResourceKey(sixthteenBitRadioButton, "IDS_SETTINGS_16BIT");
			sixthteenBitRadioButton.Size = new System.Drawing.Size(49, 16);
			sixthteenBitRadioButton.TabIndex = 1;
			sixthteenBitRadioButton.Text = "16 bit";
			// 
			// thirtytwoRadioButton
			// 
			thirtytwoRadioButton.Location = new System.Drawing.Point(0, 40);
			thirtytwoRadioButton.Name = "thirtytwoRadioButton";
			controlResource.SetResourceKey(thirtytwoRadioButton, "IDS_SETTINGS_32BIT");
			thirtytwoRadioButton.Size = new System.Drawing.Size(49, 16);
			thirtytwoRadioButton.TabIndex = 2;
			thirtytwoRadioButton.Text = "32 bit";
			// 
			// stereoRadioButton
			// 
			stereoRadioButton.Location = new System.Drawing.Point(0, 20);
			stereoRadioButton.Name = "stereoRadioButton";
			controlResource.SetResourceKey(stereoRadioButton, "IDS_SETTINGS_STEREO");
			stereoRadioButton.Size = new System.Drawing.Size(54, 16);
			stereoRadioButton.TabIndex = 1;
			stereoRadioButton.Text = "Stereo";
			// 
			// monoRadioButton
			// 
			monoRadioButton.Location = new System.Drawing.Point(0, 0);
			monoRadioButton.Name = "monoRadioButton";
			controlResource.SetResourceKey(monoRadioButton, "IDS_SETTINGS_MONO");
			monoRadioButton.Size = new System.Drawing.Size(50, 16);
			monoRadioButton.TabIndex = 0;
			monoRadioButton.Text = "Mono";
			// 
			// formatLabel
			// 
			formatLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			formatLabel.Location = new System.Drawing.Point(171, 67);
			formatLabel.Name = "formatLabel";
			controlResource.SetResourceKey(formatLabel, "IDS_SETTINGS_FORMAT");
			formatLabel.Size = new System.Drawing.Size(77, 16);
			formatLabel.TabIndex = 6;
			formatLabel.Text = "Output format";
			// 
			// passThroughLabel
			// 
			passThroughLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			passThroughLabel.Location = new System.Drawing.Point(370, 67);
			passThroughLabel.Name = "passThroughLabel";
			controlResource.SetResourceKey(passThroughLabel, "IDS_SETTINGS_PASSTHROUGH");
			passThroughLabel.Size = new System.Drawing.Size(139, 16);
			passThroughLabel.TabIndex = 9;
			passThroughLabel.Text = "Pass through output agent";
			// 
			// frequencyLabel
			// 
			frequencyLabel.Location = new System.Drawing.Point(9, 6);
			frequencyLabel.Name = "frequencyLabel";
			controlResource.SetResourceKey(frequencyLabel, "IDS_SETTINGS_FREQUENCY");
			frequencyLabel.Size = new System.Drawing.Size(57, 13);
			frequencyLabel.TabIndex = 0;
			frequencyLabel.Text = "Frequency";
			// 
			// infoLabel
			// 
			infoLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			infoLabel.Location = new System.Drawing.Point(4, 8);
			infoLabel.Name = "infoLabel";
			controlResource.SetResourceKey(infoLabel, "IDS_SETTINGS_INFO");
			infoLabel.Size = new System.Drawing.Size(355, 13);
			infoLabel.TabIndex = 0;
			infoLabel.Text = "Remember to switch output agent on the Mixer tab in the settings window.";
			// 
			// pathTextBox
			// 
			pathTextBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			pathTextBox.Location = new System.Drawing.Point(41, 36);
			pathTextBox.Name = "pathTextBox";
			pathTextBox.Size = new System.Drawing.Size(461, 21);
			pathTextBox.TabIndex = 2;
			// 
			// pathButton
			// 
			pathButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			pathButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			pathButton.ImageName = "Path";
			pathButton.Location = new System.Drawing.Point(506, 35);
			pathButton.Name = "pathButton";
			pathButton.Size = new System.Drawing.Size(22, 22);
			pathButton.TabIndex = 3;
			pathButton.Click += PathButton_Click;
			// 
			// bitPanel
			// 
			bitPanel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			bitPanel.Controls.Add(thirtytwoRadioButton);
			bitPanel.Controls.Add(sixthteenBitRadioButton);
			bitPanel.Controls.Add(eigthBitRadioButton);
			bitPanel.Location = new System.Drawing.Point(9, 66);
			bitPanel.Name = "bitPanel";
			bitPanel.Size = new System.Drawing.Size(75, 58);
			bitPanel.TabIndex = 4;
			// 
			// channelPanel
			// 
			channelPanel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			channelPanel.Controls.Add(stereoRadioButton);
			channelPanel.Controls.Add(monoRadioButton);
			channelPanel.Location = new System.Drawing.Point(91, 66);
			channelPanel.Name = "channelPanel";
			channelPanel.Size = new System.Drawing.Size(73, 38);
			channelPanel.TabIndex = 5;
			// 
			// formatComboBox
			// 
			formatComboBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			formatComboBox.DropDownWidth = 120;
			formatComboBox.IntegralHeight = false;
			formatComboBox.Location = new System.Drawing.Point(175, 83);
			formatComboBox.Name = "formatComboBox";
			formatComboBox.Size = new System.Drawing.Size(160, 21);
			formatComboBox.Sorted = true;
			formatComboBox.TabIndex = 7;
			formatComboBox.SelectedIndexChanged += FormatComboBox_SelectedIndexChanged;
			// 
			// formatSettingsButton
			// 
			formatSettingsButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			formatSettingsButton.Enabled = false;
			formatSettingsButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			formatSettingsButton.ImageName = "Settings";
			formatSettingsButton.Location = new System.Drawing.Point(339, 82);
			formatSettingsButton.Name = "formatSettingsButton";
			formatSettingsButton.Size = new System.Drawing.Size(22, 22);
			formatSettingsButton.TabIndex = 8;
			// 
			// passThroughComboBox
			// 
			passThroughComboBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			passThroughComboBox.DropDownWidth = 154;
			passThroughComboBox.IntegralHeight = false;
			passThroughComboBox.Location = new System.Drawing.Point(374, 83);
			passThroughComboBox.Name = "passThroughComboBox";
			passThroughComboBox.Size = new System.Drawing.Size(154, 21);
			passThroughComboBox.Sorted = true;
			passThroughComboBox.TabIndex = 10;
			passThroughComboBox.SelectedIndexChanged += PassThroughComboBox_SelectedIndexChanged;
			// 
			// frequencyTrackBar
			// 
			frequencyTrackBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			frequencyTrackBar.Location = new System.Drawing.Point(91, 0);
			frequencyTrackBar.Maximum = 5;
			frequencyTrackBar.Name = "frequencyTrackBar";
			frequencyTrackBar.Size = new System.Drawing.Size(399, 27);
			frequencyTrackBar.TabIndex = 1;
			frequencyTrackBar.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
			frequencyTrackBar.ValueChanged += FrequencyTrackBar_ValueChanged;
			// 
			// frequencyValueLabel
			// 
			frequencyValueLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			frequencyValueLabel.Location = new System.Drawing.Point(494, 6);
			frequencyValueLabel.Name = "frequencyValueLabel";
			frequencyValueLabel.Size = new System.Drawing.Size(41, 16);
			frequencyValueLabel.TabIndex = 2;
			frequencyValueLabel.Text = "44100";
			// 
			// frequencyPanel
			// 
			frequencyPanel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			frequencyPanel.Controls.Add(frequencyValueLabel);
			frequencyPanel.Controls.Add(frequencyTrackBar);
			frequencyPanel.Controls.Add(frequencyLabel);
			frequencyPanel.Location = new System.Drawing.Point(0, 125);
			frequencyPanel.Name = "frequencyPanel";
			frequencyPanel.Size = new System.Drawing.Size(538, 27);
			frequencyPanel.TabIndex = 11;
			// 
			// SettingsControl
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(infoLabel);
			Controls.Add(frequencyPanel);
			Controls.Add(passThroughComboBox);
			Controls.Add(passThroughLabel);
			Controls.Add(formatSettingsButton);
			Controls.Add(formatComboBox);
			Controls.Add(formatLabel);
			Controls.Add(channelPanel);
			Controls.Add(bitPanel);
			Controls.Add(pathButton);
			Controls.Add(pathTextBox);
			Controls.Add(pathLabel);
			MinimumSize = new System.Drawing.Size(538, 160);
			Name = "SettingsControl";
			Size = new System.Drawing.Size(538, 160);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			bitPanel.ResumeLayout(false);
			channelPanel.ResumeLayout(false);
			frequencyPanel.ResumeLayout(false);
			frequencyPanel.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel pathLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox pathTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton pathButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton eigthBitRadioButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton sixthteenBitRadioButton;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel bitPanel;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel channelPanel;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton stereoRadioButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton monoRadioButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel formatLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox formatComboBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton formatSettingsButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel passThroughLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox passThroughComboBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel frequencyLabel;
		private Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar frequencyTrackBar;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel frequencyValueLabel;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicRadioButton thirtytwoRadioButton;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel frequencyPanel;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel infoLabel;
	}
}
