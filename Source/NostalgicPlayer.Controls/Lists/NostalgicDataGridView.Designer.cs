namespace Polycode.NostalgicPlayer.Controls.Lists
{
	partial class NostalgicDataGridView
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
			nostalgicDataGridViewInternal = new NostalgicDataGridViewInternal();
			nostalgicVScrollBar = new NostalgicVScrollBar();
			nostalgicHScrollBar = new NostalgicHScrollBar();
			cornerPanel = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel();
			nostalgicBox = new Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox();
			((System.ComponentModel.ISupportInitialize)nostalgicDataGridViewInternal).BeginInit();
			nostalgicBox.SuspendLayout();
			SuspendLayout();
			// 
			// nostalgicDataGridViewInternal
			// 
			nostalgicDataGridViewInternal.AllowUserToAddRows = false;
			nostalgicDataGridViewInternal.AllowUserToDeleteRows = false;
			nostalgicDataGridViewInternal.AllowUserToResizeRows = false;
			nostalgicDataGridViewInternal.BorderStyle = System.Windows.Forms.BorderStyle.None;
			nostalgicDataGridViewInternal.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
			nostalgicDataGridViewInternal.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			nostalgicDataGridViewInternal.EnableHeadersVisualStyles = false;
			nostalgicDataGridViewInternal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
			nostalgicDataGridViewInternal.Location = new System.Drawing.Point(0, 0);
			nostalgicDataGridViewInternal.Name = "nostalgicDataGridViewInternal";
			nostalgicDataGridViewInternal.ReadOnly = true;
			nostalgicDataGridViewInternal.RowHeadersVisible = false;
			nostalgicDataGridViewInternal.ScrollBars = System.Windows.Forms.ScrollBars.None;
			nostalgicDataGridViewInternal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			nostalgicDataGridViewInternal.ShowCellErrors = false;
			nostalgicDataGridViewInternal.ShowEditingIcon = false;
			nostalgicDataGridViewInternal.ShowRowErrors = false;
			nostalgicDataGridViewInternal.Size = new System.Drawing.Size(148, 148);
			nostalgicDataGridViewInternal.TabIndex = 0;
			nostalgicDataGridViewInternal.CellContentClick += CellContentClickHandler;
			nostalgicDataGridViewInternal.CellContentDoubleClick += CellContentDoubleClickHandler;
			nostalgicDataGridViewInternal.CellFormatting += CellFormattingHandler;
			nostalgicDataGridViewInternal.CellToolTipTextNeeded += CellToolTipTextNeededHandler;
			nostalgicDataGridViewInternal.CellValueNeeded += CellValueNeededHandler;
			nostalgicDataGridViewInternal.ColumnHeaderMouseClick += ColumnHeaderMouseClickHandler;
			nostalgicDataGridViewInternal.ColumnWidthChanged += ColumnWidthChangedHandler;
			nostalgicDataGridViewInternal.SelectionChanged += SelectionChangedHandler;
			nostalgicDataGridViewInternal.KeyDown += KeyDownHandler;
			nostalgicDataGridViewInternal.KeyPress += KeyPressHandler;
			nostalgicDataGridViewInternal.KeyUp += KeyUpHandler;
			nostalgicDataGridViewInternal.MouseClick += MouseClickHandler;
			nostalgicDataGridViewInternal.MouseDoubleClick += MouseDoubleClickHandler;
			// 
			// nostalgicVScrollBar
			// 
			nostalgicVScrollBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			nostalgicVScrollBar.Location = new System.Drawing.Point(131, 0);
			nostalgicVScrollBar.Name = "nostalgicVScrollBar";
			nostalgicVScrollBar.Size = new System.Drawing.Size(17, 131);
			nostalgicVScrollBar.TabIndex = 1;
			// 
			// nostalgicHScrollBar
			// 
			nostalgicHScrollBar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			nostalgicHScrollBar.Location = new System.Drawing.Point(0, 131);
			nostalgicHScrollBar.Name = "nostalgicHScrollBar";
			nostalgicHScrollBar.Size = new System.Drawing.Size(131, 17);
			nostalgicHScrollBar.TabIndex = 2;
			// 
			// cornerPanel
			// 
			cornerPanel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			cornerPanel.Location = new System.Drawing.Point(131, 131);
			cornerPanel.Name = "cornerPanel";
			cornerPanel.Size = new System.Drawing.Size(17, 17);
			cornerPanel.TabIndex = 3;
			// 
			// nostalgicBox
			// 
			nostalgicBox.Controls.Add(cornerPanel);
			nostalgicBox.Controls.Add(nostalgicHScrollBar);
			nostalgicBox.Controls.Add(nostalgicVScrollBar);
			nostalgicBox.Controls.Add(nostalgicDataGridViewInternal);
			nostalgicBox.Dock = System.Windows.Forms.DockStyle.Fill;
			nostalgicBox.Location = new System.Drawing.Point(0, 0);
			nostalgicBox.Name = "nostalgicBox";
			nostalgicBox.Size = new System.Drawing.Size(150, 150);
			nostalgicBox.TabIndex = 0;
			// 
			// NostalgicDataGridView
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			Controls.Add(nostalgicBox);
			Name = "NostalgicDataGridView";
			((System.ComponentModel.ISupportInitialize)nostalgicDataGridViewInternal).EndInit();
			nostalgicBox.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private NostalgicDataGridViewInternal nostalgicDataGridViewInternal;
		private NostalgicVScrollBar nostalgicVScrollBar;
		private NostalgicHScrollBar nostalgicHScrollBar;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicPanel cornerPanel;
		private Polycode.NostalgicPlayer.Controls.Containers.NostalgicBox nostalgicBox;
	}
}
