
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
			modulesLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			listsLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			modLibraryLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			themesLabel = new Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel();
			box = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox();
			themesButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			themesTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			startScanButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			startScanTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			modulesButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			modulesTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			listsButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			listsTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			modLibraryButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton();
			modLibraryTextBox = new Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			box.SuspendLayout();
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
			// modulesLabel
			// 
			modulesLabel.Location = new System.Drawing.Point(6, 78);
			modulesLabel.Name = "modulesLabel";
			controlResource.SetResourceKey(modulesLabel, "IDS_SETTINGS_PATHS_MODULES");
			modulesLabel.Size = new System.Drawing.Size(47, 13);
			modulesLabel.TabIndex = 3;
			modulesLabel.Text = "Modules";
			// 
			// listsLabel
			// 
			listsLabel.Location = new System.Drawing.Point(6, 110);
			listsLabel.Name = "listsLabel";
			controlResource.SetResourceKey(listsLabel, "IDS_SETTINGS_PATHS_LISTS");
			listsLabel.Size = new System.Drawing.Size(28, 13);
			listsLabel.TabIndex = 6;
			listsLabel.Text = "Lists";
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
			// themesLabel
			// 
			themesLabel.Location = new System.Drawing.Point(6, 172);
			themesLabel.Name = "themesLabel";
			controlResource.SetResourceKey(themesLabel, "IDS_SETTINGS_PATHS_THEMES");
			themesLabel.Size = new System.Drawing.Size(45, 13);
			themesLabel.TabIndex = 12;
			themesLabel.Text = "Themes";
			// 
			// box
			// 
			box.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			box.Controls.Add(themesButton);
			box.Controls.Add(themesTextBox);
			box.Controls.Add(themesLabel);
			box.Controls.Add(startScanButton);
			box.Controls.Add(startScanTextBox);
			box.Controls.Add(startScanLabel);
			box.Controls.Add(modulesButton);
			box.Controls.Add(modulesTextBox);
			box.Controls.Add(modulesLabel);
			box.Controls.Add(listsButton);
			box.Controls.Add(listsTextBox);
			box.Controls.Add(listsLabel);
			box.Controls.Add(modLibraryButton);
			box.Controls.Add(modLibraryTextBox);
			box.Controls.Add(modLibraryLabel);
			box.Location = new System.Drawing.Point(8, 8);
			box.Name = "box";
			box.Size = new System.Drawing.Size(592, 340);
			box.TabIndex = 0;
			// 
			// themesButton
			// 
			themesButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			themesButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			themesButton.ImageName = "Path";
			themesButton.Location = new System.Drawing.Point(558, 167);
			themesButton.Name = "themesButton";
			themesButton.Size = new System.Drawing.Size(22, 22);
			themesButton.TabIndex = 14;
			themesButton.Click += Themes_Click;
			// 
			// themesTextBox
			// 
			themesTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			themesTextBox.Location = new System.Drawing.Point(102, 168);
			themesTextBox.Name = "themesTextBox";
			themesTextBox.Size = new System.Drawing.Size(452, 21);
			themesTextBox.TabIndex = 13;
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
			// modulesButton
			// 
			modulesButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			modulesButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			modulesButton.ImageName = "Path";
			modulesButton.Location = new System.Drawing.Point(558, 73);
			modulesButton.Name = "modulesButton";
			modulesButton.Size = new System.Drawing.Size(22, 22);
			modulesButton.TabIndex = 5;
			modulesButton.Click += ModulesButton_Click;
			// 
			// modulesTextBox
			// 
			modulesTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			modulesTextBox.Location = new System.Drawing.Point(102, 74);
			modulesTextBox.Name = "modulesTextBox";
			modulesTextBox.Size = new System.Drawing.Size(452, 21);
			modulesTextBox.TabIndex = 4;
			// 
			// listsButton
			// 
			listsButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			listsButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			listsButton.ImageName = "Path";
			listsButton.Location = new System.Drawing.Point(558, 105);
			listsButton.Name = "listsButton";
			listsButton.Size = new System.Drawing.Size(22, 22);
			listsButton.TabIndex = 8;
			listsButton.Click += ListsButton_Click;
			// 
			// listsTextBox
			// 
			listsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			listsTextBox.Location = new System.Drawing.Point(102, 106);
			listsTextBox.Name = "listsTextBox";
			listsTextBox.Size = new System.Drawing.Size(452, 21);
			listsTextBox.TabIndex = 7;
			// 
			// modLibraryButton
			// 
			modLibraryButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			modLibraryButton.ImageArea = NostalgicPlayer.Controls.Types.ImageBankArea.General;
			modLibraryButton.ImageName = "Path";
			modLibraryButton.Location = new System.Drawing.Point(558, 136);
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
			Controls.Add(box);
			Name = "PathsPageControl";
			Size = new System.Drawing.Size(608, 356);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			box.ResumeLayout(false);
			box.PerformLayout();
			ResumeLayout(false);

		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox box;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel startScanLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox startScanTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton startScanButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel modulesLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox modulesTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton modulesButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel listsLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox listsTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton listsButton;
		private Polycode.NostalgicPlayer.Controls.Texts.NostalgicLabel modLibraryLabel;
		private Polycode.NostalgicPlayer.Controls.Inputs.NostalgicTextBox modLibraryTextBox;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicImageButton modLibraryButton;
		private Controls.Buttons.NostalgicImageButton themesButton;
		private Controls.Inputs.NostalgicTextBox themesTextBox;
		private Controls.Texts.NostalgicLabel themesLabel;
	}
}
