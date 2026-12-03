
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	partial class AgentsListUserControl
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
			components = new System.ComponentModel.Container();
			controlResource = new Polycode.NostalgicPlayer.Controls.Components.ControlResource();
			settingsButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			bigFontConfiguration = new Polycode.NostalgicPlayer.Controls.Components.FontConfiguration(components);
			displayButton = new Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton();
			agentsDataGridView = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicDataGridView();
			descriptionDataGridView = new Polycode.NostalgicPlayer.Controls.Lists.NostalgicDataGridView();
			((System.ComponentModel.ISupportInitialize)controlResource).BeginInit();
			((System.ComponentModel.ISupportInitialize)agentsDataGridView).BeginInit();
			((System.ComponentModel.ISupportInitialize)descriptionDataGridView).BeginInit();
			SuspendLayout();
			// 
			// controlResource
			// 
			controlResource.ResourceClassName = "Polycode.NostalgicPlayer.Client.GuiPlayer.Resources";
			// 
			// settingsButton
			// 
			settingsButton.Enabled = false;
			settingsButton.Location = new System.Drawing.Point(4, 282);
			settingsButton.Name = "settingsButton";
			controlResource.SetResourceKey(settingsButton, "IDS_SETTINGS_AGENTS_SETTINGS");
			settingsButton.Size = new System.Drawing.Size(138, 25);
			settingsButton.TabIndex = 2;
			settingsButton.Text = "Settings";
			settingsButton.UseFont = bigFontConfiguration;
			settingsButton.Click += SettingsButton_Click;
			// 
			// bigFontConfiguration
			// 
			bigFontConfiguration.FontSize = 1;
			// 
			// displayButton
			// 
			displayButton.Enabled = false;
			displayButton.Location = new System.Drawing.Point(153, 282);
			displayButton.Name = "displayButton";
			controlResource.SetResourceKey(displayButton, "IDS_SETTINGS_AGENTS_DISPLAY");
			displayButton.Size = new System.Drawing.Size(138, 25);
			displayButton.TabIndex = 3;
			displayButton.Text = "Display";
			displayButton.UseFont = bigFontConfiguration;
			displayButton.Click += DisplayButton_Click;
			// 
			// agentsDataGridView
			// 
			agentsDataGridView.AllowUserToOrderColumns = true;
			agentsDataGridView.Location = new System.Drawing.Point(4, 8);
			agentsDataGridView.Name = "agentsDataGridView";
			agentsDataGridView.Size = new System.Drawing.Size(285, 264);
			agentsDataGridView.TabIndex = 0;
			agentsDataGridView.SelectionChanged += AgentsDataGridView_SelectionChanged;
			agentsDataGridView.CellContentDoubleClick += AgentsDataGridView_CellContentDoubleClick;
			agentsDataGridView.CellFormatting += AgentsDataGridView_CellFormatting;
			// 
			// descriptionDataGridView
			// 
			descriptionDataGridView.AllowUserToSelectRows = false;
			descriptionDataGridView.Location = new System.Drawing.Point(299, 8);
			descriptionDataGridView.Name = "descriptionDataGridView";
			descriptionDataGridView.Size = new System.Drawing.Size(287, 299);
			descriptionDataGridView.TabIndex = 0;
			descriptionDataGridView.ColumnWidthChanged += DescriptionDataGridView_ColumnWidthChanged;
			// 
			// AgentsListUserControl
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(descriptionDataGridView);
			Controls.Add(agentsDataGridView);
			Controls.Add(displayButton);
			Controls.Add(settingsButton);
			Name = "AgentsListUserControl";
			Size = new System.Drawing.Size(590, 315);
			((System.ComponentModel.ISupportInitialize)controlResource).EndInit();
			((System.ComponentModel.ISupportInitialize)agentsDataGridView).EndInit();
			((System.ComponentModel.ISupportInitialize)descriptionDataGridView).EndInit();
			ResumeLayout(false);

		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Components.ControlResource controlResource;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicDataGridView agentsDataGridView;
		private Polycode.NostalgicPlayer.Controls.Lists.NostalgicDataGridView descriptionDataGridView;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton settingsButton;
		private Polycode.NostalgicPlayer.Controls.Buttons.NostalgicButton displayButton;
		private NostalgicPlayer.Controls.Components.FontConfiguration bigFontConfiguration;
	}
}
