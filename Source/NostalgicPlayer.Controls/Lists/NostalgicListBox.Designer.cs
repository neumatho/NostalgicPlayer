namespace Polycode.NostalgicPlayer.Controls.Lists
{
	partial class NostalgicListBox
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
			nostalgicListBoxInternal = new NostalgicListBoxInternal();
			nostalgicVScrollBar = new NostalgicVScrollBar();
			nostalgicHScrollBar = new NostalgicHScrollBar();
			cornerPanel = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel();
			nostalgicBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox();
			nostalgicBox.SuspendLayout();
			SuspendLayout();
			// 
			// nostalgicListBoxInternal
			// 
			nostalgicListBoxInternal.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
			nostalgicListBoxInternal.BorderStyle = System.Windows.Forms.BorderStyle.None;
			nostalgicListBoxInternal.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			nostalgicListBoxInternal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
			nostalgicListBoxInternal.IntegralHeight = false;
			nostalgicListBoxInternal.ItemHeight = 15;
			nostalgicListBoxInternal.Location = new System.Drawing.Point(0, 0);
			nostalgicListBoxInternal.Name = "nostalgicListBoxInternal";
			nostalgicListBoxInternal.Size = new System.Drawing.Size(148, 148);
			nostalgicListBoxInternal.TabIndex = 0;
			nostalgicListBoxInternal.Click += ClickHandler;
			nostalgicListBoxInternal.MouseClick += MouseClickHandler;
			nostalgicListBoxInternal.SelectedIndexChanged += SelectedIndexChangedHandler;
			nostalgicListBoxInternal.SelectedValueChanged += SelectedValueChangedHandler;
			nostalgicListBoxInternal.DoubleClick += DoubleClickHandler;
			nostalgicListBoxInternal.KeyDown += KeyDownHandler;
			nostalgicListBoxInternal.KeyPress += KeyPressHandler;
			nostalgicListBoxInternal.KeyUp += KeyUpHandler;
			nostalgicListBoxInternal.MouseDoubleClick += MouseDoubleClickHandler;
			nostalgicListBoxInternal.MouseDown += MouseDownHandler;
			nostalgicListBoxInternal.MouseMove += MouseMoveHandler;
			nostalgicListBoxInternal.MouseUp += MouseUpHandler;
			// 
			// nostalgicVScrollBar
			// 
			nostalgicVScrollBar.Location = new System.Drawing.Point(131, 0);
			nostalgicVScrollBar.Name = "nostalgicVScrollBar";
			nostalgicVScrollBar.Size = new System.Drawing.Size(17, 131);
			nostalgicVScrollBar.TabIndex = 1;
			nostalgicVScrollBar.TabStop = false;
			nostalgicVScrollBar.Visible = false;
			// 
			// nostalgicHScrollBar
			// 
			nostalgicHScrollBar.Location = new System.Drawing.Point(0, 131);
			nostalgicHScrollBar.Name = "nostalgicHScrollBar";
			nostalgicHScrollBar.Size = new System.Drawing.Size(131, 17);
			nostalgicHScrollBar.TabIndex = 2;
			nostalgicHScrollBar.TabStop = false;
			nostalgicHScrollBar.Visible = false;
			// 
			// cornerPanel
			// 
			cornerPanel.Location = new System.Drawing.Point(131, 131);
			cornerPanel.Name = "cornerPanel";
			cornerPanel.Size = new System.Drawing.Size(17, 17);
			cornerPanel.TabIndex = 3;
			cornerPanel.Visible = false;
			// 
			// nostalgicBox
			// 
			nostalgicBox.Controls.Add(cornerPanel);
			nostalgicBox.Controls.Add(nostalgicHScrollBar);
			nostalgicBox.Controls.Add(nostalgicVScrollBar);
			nostalgicBox.Controls.Add(nostalgicListBoxInternal);
			nostalgicBox.Dock = System.Windows.Forms.DockStyle.Fill;
			nostalgicBox.Location = new System.Drawing.Point(0, 0);
			nostalgicBox.Name = "nostalgicBox";
			nostalgicBox.Size = new System.Drawing.Size(150, 150);
			nostalgicBox.TabIndex = 0;
			nostalgicBox.SizeChanged += NostalgicBox_SizeChanged;
			// 
			// NostalgicListBox
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			Controls.Add(nostalgicBox);
			Name = "NostalgicListBox";
			nostalgicBox.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private NostalgicListBoxInternal nostalgicListBoxInternal;
		private NostalgicVScrollBar nostalgicVScrollBar;
		private NostalgicHScrollBar nostalgicHScrollBar;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel cornerPanel;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox nostalgicBox;
	}
}
