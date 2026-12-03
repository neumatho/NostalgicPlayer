
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	partial class MixerPageControl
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
			stereoSeparationPercentLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			stereoSeparationTrackBar = new Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar();
			stereoSeparationLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			visualsLatencyLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			visualsLatencyTrackBar = new Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar();
			visualsLatencyMsLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			amigaFilterCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			interpolationModeLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			interpolationModeComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			swapSpeakersCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			surroundModeLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			surroundModeComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			disableCenterSpeakerCheckBox = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox();
			outputGroupBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox();
			outputAgentSettingsButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			outputAgentComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			outputAgentLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			channelsGroupBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox();
			channels48_63Button = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			channels32_47Button = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			channels0_15Button = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			channels16_31Button = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			generalGroupBox.SuspendLayout();
			outputGroupBox.SuspendLayout();
			channelsGroupBox.SuspendLayout();
			SuspendLayout();
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// generalGroupBox
			// 
			generalGroupBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			generalGroupBox.Controls.Add(stereoSeparationPercentLabel);
			generalGroupBox.Controls.Add(stereoSeparationTrackBar);
			generalGroupBox.Controls.Add(stereoSeparationLabel);
			generalGroupBox.Controls.Add(visualsLatencyLabel);
			generalGroupBox.Controls.Add(visualsLatencyTrackBar);
			generalGroupBox.Controls.Add(visualsLatencyMsLabel);
			generalGroupBox.Controls.Add(amigaFilterCheckBox);
			generalGroupBox.Controls.Add(interpolationModeLabel);
			generalGroupBox.Controls.Add(interpolationModeComboBox);
			generalGroupBox.Controls.Add(swapSpeakersCheckBox);
			generalGroupBox.Controls.Add(surroundModeLabel);
			generalGroupBox.Controls.Add(surroundModeComboBox);
			generalGroupBox.Controls.Add(disableCenterSpeakerCheckBox);
			generalGroupBox.Location = new System.Drawing.Point(8, 4);
			generalGroupBox.Name = "generalGroupBox";
			controlResource.SetResourceKey(generalGroupBox, "IDS_SETTINGS_MIXER_GENERAL");
			generalGroupBox.Size = new System.Drawing.Size(592, 135);
			generalGroupBox.TabIndex = 0;
			generalGroupBox.Text = "General";
			// 
			// stereoSeparationPercentLabel
			// 
			stereoSeparationPercentLabel.Location = new System.Drawing.Point(546, 24);
			stereoSeparationPercentLabel.Name = "stereoSeparationPercentLabel";
			stereoSeparationPercentLabel.Size = new System.Drawing.Size(33, 13);
			stereoSeparationPercentLabel.TabIndex = 2;
			stereoSeparationPercentLabel.Text = "100%";
			// 
			// stereoSeparationTrackBar
			// 
			stereoSeparationTrackBar.Location = new System.Drawing.Point(108, 18);
			stereoSeparationTrackBar.Maximum = 100;
			stereoSeparationTrackBar.Name = "stereoSeparationTrackBar";
			stereoSeparationTrackBar.Size = new System.Drawing.Size(434, 27);
			stereoSeparationTrackBar.TabIndex = 1;
			stereoSeparationTrackBar.TickFrequency = 10;
			stereoSeparationTrackBar.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
			stereoSeparationTrackBar.ValueChanged += StereoSeparationTrackBar_ValueChanged;
			// 
			// stereoSeparationLabel
			// 
			stereoSeparationLabel.Location = new System.Drawing.Point(6, 24);
			stereoSeparationLabel.Name = "stereoSeparationLabel";
			controlResource.SetResourceKey(stereoSeparationLabel, "IDS_SETTINGS_MIXER_GENERAL_STEREOSEPARATION");
			stereoSeparationLabel.Size = new System.Drawing.Size(90, 13);
			stereoSeparationLabel.TabIndex = 0;
			stereoSeparationLabel.Text = "Stereo separation";
			// 
			// visualsLatencyLabel
			// 
			visualsLatencyLabel.Location = new System.Drawing.Point(6, 59);
			visualsLatencyLabel.Name = "visualsLatencyLabel";
			controlResource.SetResourceKey(visualsLatencyLabel, "IDS_SETTINGS_MIXER_GENERAL_VISUALSLATENCY");
			visualsLatencyLabel.Size = new System.Drawing.Size(77, 13);
			visualsLatencyLabel.TabIndex = 3;
			visualsLatencyLabel.Text = "Visuals latency";
			// 
			// visualsLatencyTrackBar
			// 
			visualsLatencyTrackBar.Location = new System.Drawing.Point(108, 53);
			visualsLatencyTrackBar.Maximum = 49;
			visualsLatencyTrackBar.Name = "visualsLatencyTrackBar";
			visualsLatencyTrackBar.Size = new System.Drawing.Size(434, 27);
			visualsLatencyTrackBar.TabIndex = 4;
			visualsLatencyTrackBar.TickFrequency = 2;
			visualsLatencyTrackBar.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
			visualsLatencyTrackBar.ValueChanged += VisualsLatencyTrackBar_ValueChanged;
			// 
			// visualsLatencyMsLabel
			// 
			visualsLatencyMsLabel.Location = new System.Drawing.Point(546, 59);
			visualsLatencyMsLabel.Name = "visualsLatencyMsLabel";
			visualsLatencyMsLabel.Size = new System.Drawing.Size(29, 13);
			visualsLatencyMsLabel.TabIndex = 5;
			visualsLatencyMsLabel.Text = "0 ms";
			// 
			// amigaFilterCheckBox
			// 
			amigaFilterCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			amigaFilterCheckBox.Location = new System.Drawing.Point(440, 89);
			amigaFilterCheckBox.Name = "amigaFilterCheckBox";
			controlResource.SetResourceKey(amigaFilterCheckBox, "IDS_SETTINGS_MIXER_GENERAL_AMIGALED");
			amigaFilterCheckBox.Size = new System.Drawing.Size(146, 16);
			amigaFilterCheckBox.TabIndex = 12;
			amigaFilterCheckBox.Text = "Emulate Amiga LED filter";
			amigaFilterCheckBox.CheckedChanged += AmigaFilterCheckBox_CheckedChanged;
			// 
			// interpolationModeLabel
			// 
			interpolationModeLabel.Location = new System.Drawing.Point(2, 91);
			interpolationModeLabel.Name = "interpolationModeLabel";
			controlResource.SetResourceKey(interpolationModeLabel, "IDS_SETTINGS_MIXER_GENERAL_INTERPOLATION");
			interpolationModeLabel.Size = new System.Drawing.Size(94, 13);
			interpolationModeLabel.TabIndex = 6;
			interpolationModeLabel.Text = "Interpolation mode";
			// 
			// interpolationModeComboBox
			// 
			interpolationModeComboBox.DropDownWidth = 120;
			interpolationModeComboBox.IntegralHeight = false;
			interpolationModeComboBox.Location = new System.Drawing.Point(108, 87);
			interpolationModeComboBox.Name = "interpolationModeComboBox";
			interpolationModeComboBox.Size = new System.Drawing.Size(112, 21);
			interpolationModeComboBox.TabIndex = 7;
			interpolationModeComboBox.SelectedIndexChanged += InterpolationMode_SelectedIndexChanged;
			// 
			// swapSpeakersCheckBox
			// 
			swapSpeakersCheckBox.Location = new System.Drawing.Point(6, 110);
			swapSpeakersCheckBox.Name = "swapSpeakersCheckBox";
			controlResource.SetResourceKey(swapSpeakersCheckBox, "IDS_SETTINGS_MIXER_GENERAL_SWAPSPEAKERS");
			swapSpeakersCheckBox.Size = new System.Drawing.Size(161, 16);
			swapSpeakersCheckBox.TabIndex = 8;
			swapSpeakersCheckBox.Text = "Swap left and right speakers";
			swapSpeakersCheckBox.CheckedChanged += SwapSpeakersCheckBox_CheckedChanged;
			// 
			// surroundModeLabel
			// 
			surroundModeLabel.Location = new System.Drawing.Point(228, 91);
			surroundModeLabel.Name = "surroundModeLabel";
			controlResource.SetResourceKey(surroundModeLabel, "IDS_SETTINGS_MIXER_GENERAL_SURROUND");
			surroundModeLabel.Size = new System.Drawing.Size(79, 13);
			surroundModeLabel.TabIndex = 9;
			surroundModeLabel.Text = "Surround mode";
			// 
			// surroundModeComboBox
			// 
			surroundModeComboBox.DropDownWidth = 120;
			surroundModeComboBox.IntegralHeight = false;
			surroundModeComboBox.Location = new System.Drawing.Point(319, 87);
			surroundModeComboBox.Name = "surroundModeComboBox";
			surroundModeComboBox.Size = new System.Drawing.Size(112, 21);
			surroundModeComboBox.TabIndex = 10;
			// 
			// disableCenterSpeakerCheckBox
			// 
			disableCenterSpeakerCheckBox.Location = new System.Drawing.Point(232, 110);
			disableCenterSpeakerCheckBox.Name = "disableCenterSpeakerCheckBox";
			controlResource.SetResourceKey(disableCenterSpeakerCheckBox, "IDS_SETTINGS_MIXER_GENERAL_DISABLECENTERSPEAKER");
			disableCenterSpeakerCheckBox.Size = new System.Drawing.Size(135, 16);
			disableCenterSpeakerCheckBox.TabIndex = 11;
			disableCenterSpeakerCheckBox.Text = "Disable center speaker";
			// 
			// outputGroupBox
			// 
			outputGroupBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			outputGroupBox.Controls.Add(outputAgentSettingsButton);
			outputGroupBox.Controls.Add(outputAgentComboBox);
			outputGroupBox.Controls.Add(outputAgentLabel);
			outputGroupBox.Location = new System.Drawing.Point(8, 143);
			outputGroupBox.Name = "outputGroupBox";
			controlResource.SetResourceKey(outputGroupBox, "IDS_SETTINGS_MIXER_OUPUT");
			outputGroupBox.Size = new System.Drawing.Size(592, 50);
			outputGroupBox.TabIndex = 1;
			outputGroupBox.Text = "Mixer output";
			// 
			// outputAgentSettingsButton
			// 
			outputAgentSettingsButton.Enabled = false;
			outputAgentSettingsButton.Location = new System.Drawing.Point(224, 18);
			outputAgentSettingsButton.Name = "outputAgentSettingsButton";
			controlResource.SetResourceKey(outputAgentSettingsButton, "IDS_SETTINGS_MIXER_OUPUT_SETTINGS");
			outputAgentSettingsButton.Size = new System.Drawing.Size(60, 21);
			outputAgentSettingsButton.TabIndex = 2;
			outputAgentSettingsButton.Text = "Settings";
			outputAgentSettingsButton.Click += OutputAgentSettingsButton_Click;
			// 
			// outputAgentComboBox
			// 
			outputAgentComboBox.DropDownWidth = 120;
			outputAgentComboBox.IntegralHeight = false;
			outputAgentComboBox.Location = new System.Drawing.Point(108, 18);
			outputAgentComboBox.Name = "outputAgentComboBox";
			outputAgentComboBox.Size = new System.Drawing.Size(112, 21);
			outputAgentComboBox.Sorted = true;
			outputAgentComboBox.TabIndex = 1;
			outputAgentComboBox.SelectedIndexChanged += OutputAgentComboBox_SelectedIndexChanged;
			// 
			// outputAgentLabel
			// 
			outputAgentLabel.Location = new System.Drawing.Point(6, 22);
			outputAgentLabel.Name = "outputAgentLabel";
			controlResource.SetResourceKey(outputAgentLabel, "IDS_SETTINGS_MIXER_OUPUT_AGENT");
			outputAgentLabel.Size = new System.Drawing.Size(69, 13);
			outputAgentLabel.TabIndex = 0;
			outputAgentLabel.Text = "Output agent";
			// 
			// channelsGroupBox
			// 
			channelsGroupBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			channelsGroupBox.Controls.Add(channels48_63Button);
			channelsGroupBox.Controls.Add(channels32_47Button);
			channelsGroupBox.Controls.Add(channels0_15Button);
			channelsGroupBox.Controls.Add(channels16_31Button);
			channelsGroupBox.Location = new System.Drawing.Point(8, 207);
			channelsGroupBox.Name = "channelsGroupBox";
			controlResource.SetResourceKey(channelsGroupBox, "IDS_SETTINGS_MIXER_CHANNELS");
			channelsGroupBox.Size = new System.Drawing.Size(592, 141);
			channelsGroupBox.TabIndex = 2;
			channelsGroupBox.Text = "Channels";
			// 
			// channels48_63Button
			// 
			channels48_63Button.Location = new System.Drawing.Point(10, 105);
			channels48_63Button.Name = "channels48_63Button";
			controlResource.SetResourceKey(channels48_63Button, "IDS_SETTINGS_MIXER_CHANNELS_48_63");
			channels48_63Button.Size = new System.Drawing.Size(70, 25);
			channels48_63Button.TabIndex = 3;
			channels48_63Button.Text = "48 - 63";
			channels48_63Button.Click += Channels48_63Button_Click;
			// 
			// channels32_47Button
			// 
			channels32_47Button.Location = new System.Drawing.Point(10, 76);
			channels32_47Button.Name = "channels32_47Button";
			controlResource.SetResourceKey(channels32_47Button, "IDS_SETTINGS_MIXER_CHANNELS_32_47");
			channels32_47Button.Size = new System.Drawing.Size(70, 25);
			channels32_47Button.TabIndex = 2;
			channels32_47Button.Text = "32 - 47";
			channels32_47Button.Click += Channels32_47Button_Click;
			// 
			// channels0_15Button
			// 
			channels0_15Button.Location = new System.Drawing.Point(10, 18);
			channels0_15Button.Name = "channels0_15Button";
			controlResource.SetResourceKey(channels0_15Button, "IDS_SETTINGS_MIXER_CHANNELS_0_15");
			channels0_15Button.Size = new System.Drawing.Size(70, 25);
			channels0_15Button.TabIndex = 0;
			channels0_15Button.Text = "0 - 15";
			channels0_15Button.Click += Channels0_15Button_Click;
			// 
			// channels16_31Button
			// 
			channels16_31Button.Location = new System.Drawing.Point(10, 47);
			channels16_31Button.Name = "channels16_31Button";
			controlResource.SetResourceKey(channels16_31Button, "IDS_SETTINGS_MIXER_CHANNELS_16_31");
			channels16_31Button.Size = new System.Drawing.Size(70, 25);
			channels16_31Button.TabIndex = 1;
			channels16_31Button.Text = "16 - 31";
			channels16_31Button.Click += Channels16_31Button_Click;
			// 
			// MixerPageControl
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(channelsGroupBox);
			Controls.Add(outputGroupBox);
			Controls.Add(generalGroupBox);
			Name = "MixerPageControl";
			Size = new System.Drawing.Size(608, 356);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			generalGroupBox.ResumeLayout(false);
			generalGroupBox.PerformLayout();
			outputGroupBox.ResumeLayout(false);
			outputGroupBox.PerformLayout();
			channelsGroupBox.ResumeLayout(false);
			ResumeLayout(false);

		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox generalGroupBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel stereoSeparationLabel;
		private Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar stereoSeparationTrackBar;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel stereoSeparationPercentLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox interpolationModeComboBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox amigaFilterCheckBox;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox outputGroupBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel outputAgentLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox outputAgentComboBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton outputAgentSettingsButton;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox channelsGroupBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton channels16_31Button;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton channels0_15Button;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton channels32_47Button;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton channels48_63Button;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox swapSpeakersCheckBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel visualsLatencyLabel;
		private Polycode.NostalgicPlayer.Controls.Sliders.NostalgicTrackBar visualsLatencyTrackBar;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel visualsLatencyMsLabel;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox surroundModeComboBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel surroundModeLabel;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicCheckBox disableCenterSpeakerCheckBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel interpolationModeLabel;
	}
}
