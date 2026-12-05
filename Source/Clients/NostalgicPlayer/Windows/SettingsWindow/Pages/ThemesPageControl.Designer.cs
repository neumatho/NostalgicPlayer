namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	partial class ThemesPageControl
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
			descriptionText = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicText();
			exportButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			importButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			themesListBox = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicListBox();
			controlResource = new Polycode.NostalgicPlayer.Controls.Components.ControlResource();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			SuspendLayout();
			// 
			// descriptionText
			// 
			descriptionText.Location = new System.Drawing.Point(307, 8);
			descriptionText.Name = "descriptionText";
			descriptionText.Size = new System.Drawing.Size(293, 340);
			descriptionText.TabIndex = 3;
			descriptionText.WordWrap = true;
			// 
			// exportButton
			// 
			exportButton.Location = new System.Drawing.Point(161, 323);
			exportButton.Name = "exportButton";
			controlResource.SetResourceKey(exportButton, "IDS_SETTINGS_THEME_EXPORT");
			exportButton.Size = new System.Drawing.Size(142, 25);
			exportButton.TabIndex = 2;
			exportButton.Text = "Export";
			exportButton.Click += Export_Click;
			// 
			// importButton
			// 
			importButton.Location = new System.Drawing.Point(8, 323);
			importButton.Name = "importButton";
			controlResource.SetResourceKey(importButton, "IDS_SETTINGS_THEME_IMPORT");
			importButton.Size = new System.Drawing.Size(142, 25);
			importButton.TabIndex = 1;
			importButton.Text = "Import";
			importButton.Click += Import_Click;
			// 
			// themesListBox
			// 
			themesListBox.Location = new System.Drawing.Point(8, 8);
			themesListBox.Name = "themesListBox";
			themesListBox.Size = new System.Drawing.Size(293, 307);
			themesListBox.Sorted = true;
			themesListBox.TabIndex = 0;
			themesListBox.SelectedIndexChanged += Themes_SelectedIndexChanged;
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// ThemePageControl
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(descriptionText);
			Controls.Add(exportButton);
			Controls.Add(importButton);
			Controls.Add(themesListBox);
			Name = "ThemePageControl";
			Size = new System.Drawing.Size(608, 356);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			ResumeLayout(false);
		}

		#endregion
		private Controls.Buttons.NostalgicButton importButton;
		private Controls.Lists.NostalgicListBox themesListBox;
		private Controls.Components.ControlResource controlResource;
		private Controls.Buttons.NostalgicButton exportButton;
		private Controls.Lists.NostalgicText descriptionText;
	}
}
