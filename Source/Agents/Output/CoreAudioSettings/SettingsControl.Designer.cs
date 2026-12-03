
namespace Polycode.NostalgicPlayer.Agent.Output.CoreAudioSettings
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
			deviceLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			controlResource = new Polycode.NostalgicPlayer.Controls.Components.ControlResource();
			deviceComboBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			SuspendLayout();
			// 
			// deviceLabel
			// 
			deviceLabel.Location = new System.Drawing.Point(0, 9);
			deviceLabel.Name = "deviceLabel";
			controlResource.SetResourceKey(deviceLabel, "IDS_SETTINGS_DEVICE");
			deviceLabel.Size = new System.Drawing.Size(74, 13);
			deviceLabel.TabIndex = 0;
			deviceLabel.Text = "Output device";
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Agent.Output.CoreAudioSettings.Resources";
			// 
			// deviceComboBox
			// 
			deviceComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			deviceComboBox.DropDownWidth = 305;
			deviceComboBox.IntegralHeight = false;
			deviceComboBox.Location = new System.Drawing.Point(87, 6);
			deviceComboBox.Name = "deviceComboBox";
			deviceComboBox.Size = new System.Drawing.Size(305, 21);
			deviceComboBox.TabIndex = 1;
			// 
			// SettingsControl
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(deviceComboBox);
			Controls.Add(deviceLabel);
			MinimumSize = new System.Drawing.Size(400, 35);
			Name = "SettingsControl";
			Size = new System.Drawing.Size(400, 35);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel deviceLabel;
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicComboBox deviceComboBox;
	}
}
