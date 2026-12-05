
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.AgentWindow
{
	partial class AgentSettingsWindowForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgentSettingsWindowForm));
			settingsGroup = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox();
			okButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			cancelButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			applyButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			controlResource = new Polycode.NostalgicPlayer.Controls.Components.ControlResource();
			bigFontConfiguration = new Polycode.NostalgicPlayer.Controls.Components.FontConfiguration(components);
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			SuspendLayout();
			// 
			// settingsGroup
			// 
			settingsGroup.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			settingsGroup.Location = new System.Drawing.Point(8, 8);
			settingsGroup.Name = "settingsGroup";
			settingsGroup.Size = new System.Drawing.Size(286, 62);
			settingsGroup.TabIndex = 0;
			settingsGroup.UseBackgroundColor = true;
			// 
			// okButton
			// 
			okButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			okButton.Location = new System.Drawing.Point(8, 78);
			okButton.Name = "okButton";
			controlResource.SetResourceKey(okButton, "IDS_SETTINGS_BUTTON_OK");
			okButton.Size = new System.Drawing.Size(90, 25);
			okButton.TabIndex = 1;
			okButton.Text = "Ok";
			okButton.UseFont = bigFontConfiguration;
			okButton.Click += OkButton_Click;
			// 
			// cancelButton
			// 
			cancelButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			cancelButton.Location = new System.Drawing.Point(106, 78);
			cancelButton.Name = "cancelButton";
			controlResource.SetResourceKey(cancelButton, "IDS_SETTINGS_BUTTON_CANCEL");
			cancelButton.Size = new System.Drawing.Size(90, 25);
			cancelButton.TabIndex = 2;
			cancelButton.Text = "Cancel";
			cancelButton.UseFont = bigFontConfiguration;
			cancelButton.Click += CancelButton_Click;
			// 
			// applyButton
			// 
			applyButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			applyButton.Location = new System.Drawing.Point(204, 78);
			applyButton.Name = "applyButton";
			controlResource.SetResourceKey(applyButton, "IDS_SETTINGS_BUTTON_APPLY");
			applyButton.Size = new System.Drawing.Size(90, 25);
			applyButton.TabIndex = 3;
			applyButton.Text = "Apply";
			applyButton.UseFont = bigFontConfiguration;
			applyButton.Click += ApplyButton_Click;
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// bigFontConfiguration
			// 
			bigFontConfiguration.FontSize = 1;
			// 
			// AgentSettingsWindowForm
			// 
			ClientSize = new System.Drawing.Size(302, 111);
			Controls.Add(applyButton);
			Controls.Add(cancelButton);
			Controls.Add(okButton);
			Controls.Add(settingsGroup);
			Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			MinimizeBox = false;
			MinimumSize = new System.Drawing.Size(318, 150);
			Name = "AgentSettingsWindowForm";
			FormClosed += AgentSettingsWindowForm_FormClosed;
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			ResumeLayout(false);

		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox settingsGroup;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton okButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton cancelButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton applyButton;
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private NostalgicPlayer.Controls.Components.FontConfiguration bigFontConfiguration;
	}
}