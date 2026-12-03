
namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.AgentWindow
{
	partial class AgentDisplayWindowForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgentDisplayWindowForm));
			SuspendLayout();
			// 
			// AgentDisplayWindowForm
			// 
			ClientSize = new System.Drawing.Size(256, 61);
			Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			MinimizeBox = false;
			MinimumSize = new System.Drawing.Size(50, 50);
			Name = "AgentDisplayWindowForm";
			FormClosed += AgentDisplayWindowForm_FormClosed;
			ResumeLayout(false);

		}

		#endregion
	}
}