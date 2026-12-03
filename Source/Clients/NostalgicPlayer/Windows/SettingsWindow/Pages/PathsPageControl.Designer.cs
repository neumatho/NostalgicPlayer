
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	partial class PathsPageControl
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
			startScanLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			moduleLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			listLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			modLibraryLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			groupBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox();
			startScanButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			startScanTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			moduleButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			moduleTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			listButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			listTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			modLibraryButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			modLibraryTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			groupBox.SuspendLayout();
			SuspendLayout();
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// startScanLabel
			// 
			startScanLabel.Location = new System.Drawing.Point(6, 46);
			startScanLabel.Name = "startScanLabel";
			controlResource.SetResourceKey(startScanLabel, "IDS_SETTINGS_PATHS_STARTSCAN");
			startScanLabel.Size = new System.Drawing.Size(55, 13);
			startScanLabel.TabIndex = 0;
			startScanLabel.Text = "Start scan";
			// 
			// moduleLabel
			// 
			moduleLabel.Location = new System.Drawing.Point(6, 78);
			moduleLabel.Name = "moduleLabel";
			controlResource.SetResourceKey(moduleLabel, "IDS_SETTINGS_PATHS_MODULE");
			moduleLabel.Size = new System.Drawing.Size(42, 13);
			moduleLabel.TabIndex = 3;
			moduleLabel.Text = "Module";
			// 
			// listLabel
			// 
			listLabel.Location = new System.Drawing.Point(6, 110);
			listLabel.Name = "listLabel";
			controlResource.SetResourceKey(listLabel, "IDS_SETTINGS_PATHS_LIST");
			listLabel.Size = new System.Drawing.Size(23, 13);
			listLabel.TabIndex = 6;
			listLabel.Text = "List";
			// 
			// modLibraryLabel
			// 
			modLibraryLabel.Location = new System.Drawing.Point(6, 141);
			modLibraryLabel.Name = "modLibraryLabel";
			controlResource.SetResourceKey(modLibraryLabel, "IDS_SETTINGS_PATHS_MODULELIBRARY");
			modLibraryLabel.Size = new System.Drawing.Size(72, 13);
			modLibraryLabel.TabIndex = 9;
			modLibraryLabel.Text = "Module library";
			// 
			// groupBox
			// 
			groupBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			groupBox.Controls.Add(startScanButton);
			groupBox.Controls.Add(startScanTextBox);
			groupBox.Controls.Add(startScanLabel);
			groupBox.Controls.Add(moduleButton);
			groupBox.Controls.Add(moduleTextBox);
			groupBox.Controls.Add(moduleLabel);
			groupBox.Controls.Add(listButton);
			groupBox.Controls.Add(listTextBox);
			groupBox.Controls.Add(listLabel);
			groupBox.Controls.Add(modLibraryButton);
			groupBox.Controls.Add(modLibraryTextBox);
			groupBox.Controls.Add(modLibraryLabel);
			groupBox.Location = new System.Drawing.Point(8, 8);
			groupBox.Name = "groupBox";
			groupBox.Size = new System.Drawing.Size(592, 340);
			groupBox.TabIndex = 0;
			// 
			// startScanButton
			// 
			startScanButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			startScanButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			startScanButton.ImageName = "Path";
			startScanButton.Location = new System.Drawing.Point(558, 41);
			startScanButton.Name = "startScanButton";
			startScanButton.Size = new System.Drawing.Size(22, 22);
			startScanButton.TabIndex = 2;
			startScanButton.Click += StartScanButton_Click;
			// 
			// startScanTextBox
			// 
			startScanTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			startScanTextBox.Location = new System.Drawing.Point(102, 42);
			startScanTextBox.Name = "startScanTextBox";
			startScanTextBox.Size = new System.Drawing.Size(452, 21);
			startScanTextBox.TabIndex = 1;
			// 
			// moduleButton
			// 
			moduleButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			moduleButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			moduleButton.ImageName = "Path";
			moduleButton.Location = new System.Drawing.Point(558, 73);
			moduleButton.Name = "moduleButton";
			moduleButton.Size = new System.Drawing.Size(22, 22);
			moduleButton.TabIndex = 5;
			moduleButton.Click += ModuleButton_Click;
			// 
			// moduleTextBox
			// 
			moduleTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			moduleTextBox.Location = new System.Drawing.Point(102, 74);
			moduleTextBox.Name = "moduleTextBox";
			moduleTextBox.Size = new System.Drawing.Size(452, 21);
			moduleTextBox.TabIndex = 4;
			// 
			// listButton
			// 
			listButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			listButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			listButton.ImageName = "Path";
			listButton.Location = new System.Drawing.Point(558, 105);
			listButton.Name = "listButton";
			listButton.Size = new System.Drawing.Size(22, 22);
			listButton.TabIndex = 8;
			listButton.Click += ListButton_Click;
			// 
			// listTextBox
			// 
			listTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			listTextBox.Location = new System.Drawing.Point(102, 106);
			listTextBox.Name = "listTextBox";
			listTextBox.Size = new System.Drawing.Size(452, 21);
			listTextBox.TabIndex = 7;
			// 
			// modLibraryButton
			// 
			modLibraryButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			modLibraryButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			modLibraryButton.ImageName = "Path";
			modLibraryButton.Location = new System.Drawing.Point(558, 137);
			modLibraryButton.Name = "modLibraryButton";
			modLibraryButton.Size = new System.Drawing.Size(22, 22);
			modLibraryButton.TabIndex = 11;
			modLibraryButton.Click += ModLibraryButton_Click;
			// 
			// modLibraryTextBox
			// 
			modLibraryTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			modLibraryTextBox.Location = new System.Drawing.Point(102, 137);
			modLibraryTextBox.Name = "modLibraryTextBox";
			modLibraryTextBox.Size = new System.Drawing.Size(452, 21);
			modLibraryTextBox.TabIndex = 10;
			// 
			// PathsPageControl
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(groupBox);
			Name = "PathsPageControl";
			Size = new System.Drawing.Size(608, 356);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			groupBox.ResumeLayout(false);
			groupBox.PerformLayout();
			ResumeLayout(false);

		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicGroupBox groupBox;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel startScanLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox startScanTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton startScanButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel moduleLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox moduleTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton moduleButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel listLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox listTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton listButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel modLibraryLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox modLibraryTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton modLibraryButton;
	}
}
