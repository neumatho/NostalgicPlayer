/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.ComponentModel;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Controls.Components;
using Polycode.NostalgicPlayer.Controls.Designer;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;

namespace Polycode.NostalgicPlayer.Controls.Lists
{
	/// <summary>
	/// Custom DataGridView with theme support and custom rendering
	/// </summary>
	public partial class NostalgicDataGridView : UserControl, ISupportInitialize, IThemeControl
	{
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public NostalgicDataGridView()
		{
			InitializeComponent();

			nostalgicDataGridViewInternal.SetControls(nostalgicVScrollBar, nostalgicHScrollBar, cornerPanel, this);
		}

		#region ISupportInitialize implementation
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		void ISupportInitialize.BeginInit()
		{
			((ISupportInitialize)nostalgicDataGridViewInternal).BeginInit();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		void ISupportInitialize.EndInit()
		{
			((ISupportInitialize)nostalgicDataGridViewInternal).EndInit();
		}
		#endregion

		#region Redirected properties
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("Indicates whether manual column repositioning is enabled")]
		public bool AllowUserToOrderColumns
		{
			get => nostalgicDataGridViewInternal.AllowUserToOrderColumns;

			set => nostalgicDataGridViewInternal.AllowUserToOrderColumns = value;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Indicates whether users can resize columns")]
		public bool AllowUserToResizeColumns
		{
			get => nostalgicDataGridViewInternal.AllowUserToResizeColumns;

			set => nostalgicDataGridViewInternal.AllowUserToResizeColumns = value;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Indicates whether users can select any rows")]
		public bool AllowUserToSelectRows
		{
			get => nostalgicDataGridViewInternal.AllowUserToSelectRows;

			set => nostalgicDataGridViewInternal.AllowUserToSelectRows = value;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DataGridViewColumnCollection Columns => nostalgicDataGridViewInternal.Columns;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DataGridViewRowCollection Rows => nostalgicDataGridViewInternal.Rows;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DataGridViewSelectedRowCollection SelectedRows => nostalgicDataGridViewInternal.SelectedRows;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("Indicates whether you have provided your own data-management operations for the DataGridView control")]
		public bool VirtualMode
		{
			get => nostalgicDataGridViewInternal.VirtualMode;

			set => nostalgicDataGridViewInternal.VirtualMode = value;
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int RowCount
		{
			get => nostalgicDataGridViewInternal.RowCount;

			set => nostalgicDataGridViewInternal.RowCount = value;
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int FirstDisplayedScrollingRowIndex
		{
			get => nostalgicDataGridViewInternal.FirstDisplayedScrollingRowIndex;

			set => nostalgicDataGridViewInternal.FirstDisplayedScrollingRowIndex = value;
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DataGridViewCell CurrentCell
		{
			get => nostalgicDataGridViewInternal.CurrentCell;

			set => nostalgicDataGridViewInternal.CurrentCell = value;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DataGridViewColumn SortedColumn => nostalgicDataGridViewInternal.SortedColumn;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public SortOrder SortOrder => nostalgicDataGridViewInternal.SortOrder;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataGridViewCell this[int columnIndex, int rowIndex]
		{
			get => nostalgicDataGridViewInternal[columnIndex, rowIndex];

			set => nostalgicDataGridViewInternal[columnIndex, rowIndex] = value;
		}
		#endregion

		#region Redirected events
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public event EventHandler SelectionChanged;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected virtual void OnSelectionChanged(EventArgs e)
		{
			if (SelectionChanged != null)
				SelectionChanged(this, e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public event DataGridViewCellEventHandler CellContentClick;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected virtual void OnCellContentClick(DataGridViewCellEventArgs e)
		{
			if (CellContentClick != null)
				CellContentClick(this, e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public event DataGridViewCellValueEventHandler CellValueNeeded;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnCellValueNeeded(DataGridViewCellValueEventArgs e)
		{
			if (CellValueNeeded != null)
				CellValueNeeded(this, e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public event DataGridViewCellFormattingEventHandler CellFormatting;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnCellFormatting(DataGridViewCellFormattingEventArgs e)
		{
			if (CellFormatting != null)
				CellFormatting(this, e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public event DataGridViewCellToolTipTextNeededEventHandler CellToolTipTextNeeded;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnCellToolTipTextNeeded(DataGridViewCellToolTipTextNeededEventArgs e)
		{
			if (CellToolTipTextNeeded != null)
				CellToolTipTextNeeded(this, e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public event DataGridViewCellMouseEventHandler ColumnHeaderMouseClick;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnColumnHeaderMouseClick(DataGridViewCellMouseEventArgs e)
		{
			if (ColumnHeaderMouseClick != null)
				ColumnHeaderMouseClick(this, e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public event DataGridViewCellEventHandler CellContentDoubleClick;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnCellContentDoubleClick(DataGridViewCellEventArgs e)
		{
			if (CellContentDoubleClick != null)
				CellContentDoubleClick(this, e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public event DataGridViewColumnEventHandler ColumnWidthChanged;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnColumnWidthChanged(DataGridViewColumnEventArgs e)
		{
			if (ColumnWidthChanged != null)
				ColumnWidthChanged(this, e);
		}
		#endregion

		#region Designer properties
		/********************************************************************/
		/// <summary>
		/// Set the FontConfiguration component to use for this control
		/// </summary>
		/********************************************************************/
		[Category("Appearance")]
		[Description("Which font configuration to use if you want to change the default font.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(null)]
		public FontConfiguration UseFont
		{
			get => nostalgicDataGridViewInternal.UseFont;

			set => nostalgicDataGridViewInternal.UseFont = value;
		}
		#endregion

		#region Redirected public methods
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void AutoResizeRows()
		{
			nostalgicDataGridViewInternal.AutoResizeRows();
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public void ClearSelection()
		{
			nostalgicDataGridViewInternal.ClearSelection();
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public void InvalidateColumn(int columnIndex)
		{
			nostalgicDataGridViewInternal.InvalidateColumn(columnIndex);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public void InvalidateRow(int rowIndex)
		{
			nostalgicDataGridViewInternal.InvalidateRow(rowIndex);
		}



		/********************************************************************/
		/// <summary>
		/// Returns information about the part of the DataGridView at the
		/// specified client coordinates
		/// </summary>
		/********************************************************************/
		public DataGridView.HitTestInfo HitTest(int x, int y)
		{
			return nostalgicDataGridViewInternal.HitTest(x, y);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Sort(DataGridViewColumn dataGridViewColumn, ListSortDirection direction)
		{
			nostalgicDataGridViewInternal.Sort(dataGridViewColumn, direction);
		}
		#endregion

		#region Public methods
		/********************************************************************/
		/// <summary>
		/// Place the given control on top of the grid itself, e.g. a status
		/// label. The control becomes a child of the inner grid, so a
		/// transparent background will show the grid background and the
		/// location is relative to the grid client area
		/// </summary>
		/********************************************************************/
		public void AddOverlayControl(Control control)
		{
			control.Parent = nostalgicDataGridViewInternal;
			control.BringToFront();
		}
		#endregion

		#region Theme
		/********************************************************************/
		/// <summary>
		/// Will setup the theme for the control
		/// </summary>
		/********************************************************************/
		public void SetTheme(ITheme theme)
		{
			cornerPanel.BackColor = theme.ScrollBarColors.BackgroundColor;
		}
		#endregion

		#region Handlers
		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void KeyDownHandler(object sender, KeyEventArgs e)
		{
			OnKeyDown(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void KeyUpHandler(object sender, KeyEventArgs e)
		{
			OnKeyUp(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void KeyPressHandler(object sender, KeyPressEventArgs e)
		{
			OnKeyPress(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void MouseClickHandler(object sender, MouseEventArgs e)
		{
			OnMouseClick(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void MouseDoubleClickHandler(object sender, MouseEventArgs e)
		{
			OnMouseDoubleClick(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SelectionChangedHandler(object sender, EventArgs e)
		{
			OnSelectionChanged(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void CellContentClickHandler(object sender, DataGridViewCellEventArgs e)
		{
			OnCellContentClick(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void CellValueNeededHandler(object sender, DataGridViewCellValueEventArgs e)
		{
			OnCellValueNeeded(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void CellFormattingHandler(object sender, DataGridViewCellFormattingEventArgs e)
		{
			OnCellFormatting(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void CellToolTipTextNeededHandler(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
		{
			OnCellToolTipTextNeeded(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void ColumnHeaderMouseClickHandler(object sender, DataGridViewCellMouseEventArgs e)
		{
			OnColumnHeaderMouseClick(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void CellContentDoubleClickHandler(object sender, DataGridViewCellEventArgs e)
		{
			OnCellContentDoubleClick(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void ColumnWidthChangedHandler(object sender, DataGridViewColumnEventArgs e)
		{
			OnColumnWidthChanged(e);
		}
		#endregion

		#region Designer filtering (hide properties from PropertyGrid)
		/********************************************************************/
		/// <summary>
		/// Register a provider that filters properties for the designer
		/// </summary>
		/********************************************************************/
		static NostalgicDataGridView()
		{
			TypeDescriptor.AddProvider(new NostalgicDataGridViewTypeDescriptionProvider(), typeof(NostalgicDataGridView));
		}

		/// <summary>
		/// Filter out properties we do not want to show in the designer.
		/// This is needed for properties that we cannot override, but we do
		/// it for all our hidden properties to be sure
		/// </summary>
		private sealed class NostalgicDataGridViewTypeDescriptionProvider : TypeDescriptionProvider
		{
			private static readonly TypeDescriptionProvider parent = TypeDescriptor.GetProvider(typeof(UserControl));

			private static readonly string[] propertiesToHide =
			[
				nameof(BackColor),
				nameof(BorderStyle),
				nameof(BackColor),
				nameof(BackgroundImage),
				nameof(BackgroundImageLayout),
				nameof(Font),
				nameof(ForeColor),
				nameof(RightToLeft),
			];

			/********************************************************************/
			/// <summary>
			/// Constructor
			/// </summary>
			/********************************************************************/
			public NostalgicDataGridViewTypeDescriptionProvider() : base(parent)
			{
			}



			/********************************************************************/
			/// <summary>
			/// 
			/// </summary>
			/********************************************************************/
			public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
			{
				return new HidingTypeDescriptor(base.GetTypeDescriptor(objectType, instance), propertiesToHide);
			}
		}
		#endregion
	}
}
