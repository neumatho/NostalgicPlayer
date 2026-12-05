
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages
{
	partial class AgentsPageControl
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
			tabControl = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTab();
			navigatorFormatsPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			formatsListControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.FormatsListUserControl();
			navigatorPlayersPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			playersListControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.PlayersListUserControl();
			navigatorOutputPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			outputListControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.OutputListUserControl();
			navigatorSampleConvertersPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			sampleConvertersListControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.SampleConvertersListUserControl();
			navigatorVisualsPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			visualsListControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.VisualsListUserControl();
			navigatorDecrunchersPage = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage();
			decrunchersListUserControl = new Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.DecrunchersListUserControl();
			((System.ComponentModel.ISupportInitialize)tabControl).BeginInit();
			tabControl.SuspendLayout();
			navigatorFormatsPage.SuspendLayout();
			navigatorPlayersPage.SuspendLayout();
			navigatorOutputPage.SuspendLayout();
			navigatorSampleConvertersPage.SuspendLayout();
			navigatorVisualsPage.SuspendLayout();
			navigatorDecrunchersPage.SuspendLayout();
			SuspendLayout();
			// 
			// tabControl
			// 
			tabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			tabControl.Controls.Add(navigatorFormatsPage);
			tabControl.Controls.Add(navigatorPlayersPage);
			tabControl.Controls.Add(navigatorOutputPage);
			tabControl.Controls.Add(navigatorSampleConvertersPage);
			tabControl.Controls.Add(navigatorVisualsPage);
			tabControl.Controls.Add(navigatorDecrunchersPage);
			tabControl.Location = new System.Drawing.Point(8, 8);
			tabControl.Name = "tabControl";
			tabControl.SelectedIndex = 0;
			tabControl.Size = new System.Drawing.Size(592, 340);
			tabControl.TabIndex = 0;
			tabControl.TabPlacement = NostalgicPlayer.Controls.Types.TabPlacement.BottomCenter;
			// 
			// navigatorFormatsPage
			// 
			navigatorFormatsPage.Controls.Add(formatsListControl);
			navigatorFormatsPage.Location = new System.Drawing.Point(1, 3);
			navigatorFormatsPage.MinimumSize = new System.Drawing.Size(50, 50);
			navigatorFormatsPage.Name = "navigatorFormatsPage";
			navigatorFormatsPage.Size = new System.Drawing.Size(590, 313);
			navigatorFormatsPage.TabIndex = 0;
			// 
			// navigatorPlayersPage
			// 
			navigatorPlayersPage.Controls.Add(playersListControl);
			navigatorPlayersPage.Location = new System.Drawing.Point(1, 3);
			navigatorPlayersPage.MinimumSize = new System.Drawing.Size(50, 50);
			navigatorPlayersPage.Name = "navigatorPlayersPage";
			navigatorPlayersPage.Size = new System.Drawing.Size(590, 313);
			navigatorPlayersPage.TabIndex = 1;
			// 
			// navigatorOutputPage
			// 
			navigatorOutputPage.Controls.Add(outputListControl);
			navigatorOutputPage.Location = new System.Drawing.Point(1, 3);
			navigatorOutputPage.MinimumSize = new System.Drawing.Size(50, 50);
			navigatorOutputPage.Name = "navigatorOutputPage";
			navigatorOutputPage.Size = new System.Drawing.Size(590, 313);
			navigatorOutputPage.TabIndex = 2;
			// 
			// navigatorSampleConvertersPage
			// 
			navigatorSampleConvertersPage.Controls.Add(sampleConvertersListControl);
			navigatorSampleConvertersPage.Location = new System.Drawing.Point(1, 3);
			navigatorSampleConvertersPage.MinimumSize = new System.Drawing.Size(50, 50);
			navigatorSampleConvertersPage.Name = "navigatorSampleConvertersPage";
			navigatorSampleConvertersPage.Size = new System.Drawing.Size(590, 313);
			navigatorSampleConvertersPage.TabIndex = 3;
			// 
			// navigatorVisualsPage
			// 
			navigatorVisualsPage.Controls.Add(visualsListControl);
			navigatorVisualsPage.Location = new System.Drawing.Point(1, 3);
			navigatorVisualsPage.MinimumSize = new System.Drawing.Size(50, 50);
			navigatorVisualsPage.Name = "navigatorVisualsPage";
			navigatorVisualsPage.Size = new System.Drawing.Size(590, 313);
			navigatorVisualsPage.TabIndex = 4;
			// 
			// navigatorDecrunchersPage
			// 
			navigatorDecrunchersPage.Controls.Add(decrunchersListUserControl);
			navigatorDecrunchersPage.Location = new System.Drawing.Point(1, 3);
			navigatorDecrunchersPage.MinimumSize = new System.Drawing.Size(50, 50);
			navigatorDecrunchersPage.Name = "navigatorDecrunchersPage";
			navigatorDecrunchersPage.Size = new System.Drawing.Size(590, 313);
			navigatorDecrunchersPage.TabIndex = 5;
			// 
			// AgentsPageControl
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			BackColor = System.Drawing.Color.Transparent;
			Controls.Add(tabControl);
			Name = "AgentsPageControl";
			Size = new System.Drawing.Size(608, 356);
			((System.ComponentModel.ISupportInitialize)tabControl).EndInit();
			tabControl.ResumeLayout(false);
			navigatorFormatsPage.ResumeLayout(false);
			navigatorPlayersPage.ResumeLayout(false);
			navigatorOutputPage.ResumeLayout(false);
			navigatorSampleConvertersPage.ResumeLayout(false);
			navigatorVisualsPage.ResumeLayout(false);
			navigatorDecrunchersPage.ResumeLayout(false);
			ResumeLayout(false);

		}

		#endregion
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTab tabControl;
		private Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.PlayersListUserControl playersListControl;
		private Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.OutputListUserControl outputListControl;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage navigatorPlayersPage;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage navigatorOutputPage;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage navigatorSampleConvertersPage;
		private Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.SampleConvertersListUserControl sampleConvertersListControl;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage navigatorVisualsPage;
		private Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.VisualsListUserControl visualsListControl;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage navigatorFormatsPage;
		private Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow.Pages.AgentLists.FormatsListUserControl formatsListControl;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicTabPage navigatorDecrunchersPage;
		private AgentLists.DecrunchersListUserControl decrunchersListUserControl;
	}
}
