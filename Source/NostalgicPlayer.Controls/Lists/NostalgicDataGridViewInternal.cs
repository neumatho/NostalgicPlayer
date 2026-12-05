/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Controls.Components;
using Polycode.NostalgicPlayer.Controls.Designer;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.Standard;

namespace Polycode.NostalgicPlayer.Controls.Lists
{
	/// <summary>
	/// Custom DataGridView with theme support and custom rendering
	/// </summary>
	internal class NostalgicDataGridViewInternal : DataGridView, IThemeControl
	{
		private const int GlyphWidthSize = 8;
		private const int GlyphHeightSize = 5;

		private IDataGridViewColors colors;
		private IFonts fonts;

		private FontConfiguration fontConfiguration;

		private int pressedHeaderColumnIndex = -1;

		private Panel corner;
		private NostalgicVScrollBar vScrollBar;
		private NostalgicHScrollBar hScrollBar;
		private NostalgicDataGridView parentControl;

		private bool updatingScrollBars;
		private bool resizingRows;

		private struct HeaderStateColors
		{
			public Color BorderColor { get; init; }
			public Color BackgroundStartColor { get; init; }
			public Color BackgroundStopColor { get; init; }
			public Color TextColor { get; init; }
		}

		private struct CellStateColors
		{
			public Color BackgroundStartColor { get; init; }
			public Color BackgroundMiddleColor { get; init; }
			public Color BackgroundStopColor { get; init; }
			public Color TextColor { get; init; }
			public Color LinkColor { get; init; }
		}

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public NostalgicDataGridViewInternal()
		{
			SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

			BorderStyle = BorderStyle.None;
			CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
			ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
			EnableHeadersVisualStyles = false;
			RowHeadersVisible = false;
			ShowCellErrors = false;
			ShowEditingIcon = false;
			ShowRowErrors = false;
			AllowUserToAddRows = false;
			AllowUserToDeleteRows = false;
			AllowUserToResizeRows = false;
			ReadOnly = true;
			SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			ScrollBars = ScrollBars.None;
		}

		#region Properties
		/********************************************************************/
		/// <summary>
		/// Set the FontConfiguration component to use for this control
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public FontConfiguration UseFont
		{
			get => fontConfiguration;

			set
			{
				if (fontConfiguration != null)
					fontConfiguration.FontChanged -= FontConfiguration_FontChanged;

				fontConfiguration = value;

				if (fontConfiguration != null)
					fontConfiguration.FontChanged += FontConfiguration_FontChanged;

				if (IsHandleCreated)
				{
					UpdateFont();
					Invalidate();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool AllowUserToSelectRows
		{
			get; set;
		} = true;
		#endregion

		#region Public methods
		/********************************************************************/
		/// <summary>
		/// Set the owner of this control
		/// </summary>
		/********************************************************************/
		public void SetControls(NostalgicVScrollBar nostalgicVScrollBar, NostalgicHScrollBar nostalgicHScrollBar, Panel cornerPanel, NostalgicDataGridView parent)
		{
			vScrollBar = nostalgicVScrollBar;
			hScrollBar = nostalgicHScrollBar;
			corner = cornerPanel;
			parentControl = parent;

			parentControl.Resize += ParentControl_Resize;

			InitializeScrollBars();
			UpdateScrollBars();
		}



		/********************************************************************/
		/// <summary>
		/// Resize all rows to fit their content and update the scrollbars
		/// afterwards, since the number of displayed rows may have changed
		/// </summary>
		/********************************************************************/
		public new void AutoResizeRows()
		{
			// Each row height change would otherwise update the scrollbars,
			// so do it once when all rows have been resized
			resizingRows = true;

			try
			{
				base.AutoResizeRows();
			}
			finally
			{
				resizingRows = false;
			}

			UpdateScrollBars();
		}
		#endregion

		#region Initialize
		/********************************************************************/
		/// <summary>
		/// Initialize the control to use custom rendering
		/// </summary>
		/********************************************************************/
		protected override void OnHandleCreated(EventArgs e)
		{
			if (DesignerHelper.IsInDesignMode(this))
				SetTheme(new StandardTheme());

			UpdateFont();

			if (!VirtualMode)
				AutoResizeRows();

			UpdateScrollBars();

			base.OnHandleCreated(e);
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
			colors = theme.DataGridViewColors;
			fonts = theme.StandardFonts;

			// Store the text colors in the default cell style, so they can be
			// overridden by cell, row and column styles or the CellFormatting
			// event, just like a normal DataGridView
			DefaultCellStyle = new DataGridViewCellStyle(DefaultCellStyle)
			{
				ForeColor = colors.NormalCellTextColor,
				SelectionForeColor = colors.SelectedCellTextColor
			};

			UpdateFont();

			Invalidate();
		}
		#endregion

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// This is overridden and do not call the base method, which means
		/// nothing can be selected
		/// </summary>
		/********************************************************************/
		protected override void SetSelectedRowCore(int rowIndex, bool selected)
		{
			if (!AllowUserToSelectRows)
				return;

			base.SetSelectedRowCore(rowIndex, selected);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnCellMouseDown(DataGridViewCellMouseEventArgs e)
		{
			if ((e.RowIndex == -1) && (e.ColumnIndex >= 0))
			{
				pressedHeaderColumnIndex = e.ColumnIndex;
				Invalidate(GetColumnDisplayRectangle(e.ColumnIndex, false));
			}

			if ((e.RowIndex == -1) || (e.ColumnIndex == -1))
			{
				// Need to turn off double buffering, when clicking on a row or column
				// header, else the drag'n'drop rectangle or resizing won't be painted
				DoubleBuffered = false;
			}

			base.OnCellMouseDown(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (!DoubleBuffered)
					DoubleBuffered = true;

				if (pressedHeaderColumnIndex >= 0)
				{
					int oldIndex = pressedHeaderColumnIndex;
					pressedHeaderColumnIndex = -1;
					Invalidate(GetColumnDisplayRectangle(oldIndex, false));
				}
			}

			base.OnMouseUp(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void PaintBackground(Graphics graphics, Rectangle clipBounds, Rectangle gridBounds)
		{
			using (SolidBrush brush = new SolidBrush(colors.BackgroundColor))
			{
				graphics.FillRectangle(brush, gridBounds);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
		{
			Graphics g = e.Graphics;

			if ((e.RowIndex >= 0) && (e.ColumnIndex >= 0))
			{
				// Use the shared row, so the row is not unshared just by painting it
				DataGridViewCell cell = Rows.SharedRow(e.RowIndex).Cells[e.ColumnIndex];
				CellStateColors cellColors = GetCellColors(e.State, e.CellStyle);

				if (cell is DataGridViewImageCell)
				{
					DrawColumnCellBackground(g, e.CellBounds, cellColors);
					DrawColumnCellImage(g, e.CellBounds, e.CellStyle?.Alignment ?? DataGridViewContentAlignment.MiddleCenter, e.FormattedValue);
				}
				else
				{
					bool isLink = cell is DataGridViewLinkCell;
					DrawColumnCell(g, e.CellBounds, GetFont(), cellColors, e.CellStyle?.Alignment ?? DataGridViewContentAlignment.TopLeft, e.FormattedValue, isLink);
				}

				e.Handled = true;
			}
			else if ((e.RowIndex == -1) && (e.ColumnIndex >= 0))
			{
				DrawColumnHeader(g, e.ColumnIndex, e.CellBounds, GetHeaderColors(e.ColumnIndex), e.Value);
				e.Handled = true;
			}

			base.OnCellPainting(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnScroll(ScrollEventArgs e)
		{
			UpdateScrollBars();

			base.OnScroll(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnResize(EventArgs e)
		{
			UpdateScrollBars();

			base.OnResize(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnRowsAdded(DataGridViewRowsAddedEventArgs e)
		{
			UpdateScrollBars();

			base.OnRowsAdded(e);
		}



		/********************************************************************/
		/// <summary>
		/// The number of rows that can be displayed depends on the row
		/// heights, so the scrollbars need to be updated
		/// </summary>
		/********************************************************************/
		protected override void OnRowHeightChanged(DataGridViewRowEventArgs e)
		{
			if (!resizingRows)
				UpdateScrollBars();

			base.OnRowHeightChanged(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnRowsRemoved(DataGridViewRowsRemovedEventArgs e)
		{
			UpdateScrollBars();

			base.OnRowsRemoved(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
		{
			UpdateScrollBars();

			base.OnColumnAdded(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnColumnRemoved(DataGridViewColumnEventArgs e)
		{
			UpdateScrollBars();

			base.OnColumnRemoved(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (vScrollBar.Visible)
				vScrollBar.CalculateValueForMouseWheel(e);

			base.OnMouseWheel(e);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void OnColumnWidthChanged(DataGridViewColumnEventArgs e)
		{
			base.OnColumnWidthChanged(e);

			UpdateScrollBars();
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected override void OnColumnStateChanged(DataGridViewColumnStateChangedEventArgs e)
		{
			base.OnColumnStateChanged(e);

			if (e.StateChanged == DataGridViewElementStates.Visible)
				UpdateScrollBars();
		}
		#endregion

		#region Handlers
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void ParentControl_Resize(object sender, EventArgs e)
		{
			UpdateScrollBars();
		}



		/********************************************************************/
		/// <summary>
		/// React when the attached FontConfiguration recalculates its font
		/// (e.g. theme manager just initialized, or one of FontType /
		/// FontStyle / FontSize changed at runtime)
		/// </summary>
		/********************************************************************/
		private void FontConfiguration_FontChanged(object sender, EventArgs e)
		{
			if (IsHandleCreated)
			{
				UpdateFont();
				Invalidate();
			}
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Set font to use
		/// </summary>
		/********************************************************************/
		private void UpdateFont()
		{
			Font = fontConfiguration?.Font ?? fonts.RegularFont;

			// In virtual mode, AutoResizeRows() would retrieve the values for
			// all rows, so instead the row height is set on the template,
			// which is used by all new rows
			if (VirtualMode)
				RowTemplate.Height = TextRenderer.MeasureText("Xg", Font).Height + 2;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the given row is visible without unsharing it
		/// </summary>
		/********************************************************************/
		private bool IsRowVisible(int rowIndex)
		{
			return (Rows.GetRowState(rowIndex) & DataGridViewElementStates.Visible) != 0;
		}



		/********************************************************************/
		/// <summary>
		/// Initialize custom scrollbars
		/// </summary>
		/********************************************************************/
		private void InitializeScrollBars()
		{
			vScrollBar.ValueChanged += VScrollBar_ValueChanged;
			hScrollBar.ValueChanged += HScrollBar_ValueChanged;

			vScrollBar.Visible = false;
			hScrollBar.Visible = false;
		}



		/********************************************************************/
		/// <summary>
		/// Fix sizes and positions on the controls
		/// </summary>
		/********************************************************************/
		private void FixPositionAndSizes()
		{
			int vScrollBarWidth = vScrollBar.Width;
			int hScrollBarHeight = hScrollBar.Height;

			Size availableSize = GetAvailableSize();

			int newWidth = availableSize.Width - (vScrollBar.Visible ? vScrollBarWidth : 0);
			int newHeight = availableSize.Height - (hScrollBar.Visible ? hScrollBarHeight : 0);

			SetBounds(0, 0, newWidth, newHeight);

			vScrollBar.SetBounds(vScrollBar.Left, vScrollBar.Top, vScrollBarWidth, newHeight);
			hScrollBar.SetBounds(hScrollBar.Left, hScrollBar.Top, newWidth, hScrollBarHeight);

			corner.Visible = vScrollBar.Visible && hScrollBar.Visible;
		}



		/********************************************************************/
		/// <summary>
		/// Return the size of the area the grid and scrollbars share. This
		/// is used instead of the grid's own size, because the grid is first
		/// resized after the scrollbar visibility has been calculated
		/// </summary>
		/********************************************************************/
		private Size GetAvailableSize()
		{
			return Parent?.ClientSize ?? parentControl.ClientSize;
		}



		/********************************************************************/
		/// <summary>
		/// Update scrollbar values based on DataGridView state
		/// </summary>
		/********************************************************************/
		private void UpdateScrollBars()
		{
			if (updatingScrollBars)
				return;

			if ((vScrollBar == null) || (hScrollBar == null))
				return;

			updatingScrollBars = true;

			try
			{
				// Iteratively calculate scrollbar visibility until it stabilizes
				// This handles the chicken-and-egg problem where each scrollbar's
				// visibility affects the other's calculation
				bool previousVScrollBarVisible, previousHScrollBarVisible;
				int iterations = 3;

				do
				{
					previousVScrollBarVisible = vScrollBar.Visible;
					previousHScrollBarVisible = hScrollBar.Visible;

					UpdateHScrollBar();
					UpdateVScrollBar();

					iterations--;
				}
				while ((previousVScrollBarVisible != vScrollBar.Visible || previousHScrollBarVisible != hScrollBar.Visible) && (iterations >= 0));

				FixPositionAndSizes();
			}
			finally
			{
				updatingScrollBars = false;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Update vertical scrollbar values based on DataGridView state
		/// </summary>
		/********************************************************************/
		private void UpdateVScrollBar()
		{
			// Rows are only accessed via the shared row methods, so they will not
			// be unshared, which is important when running in virtual mode
			int visibleRowCount = Rows.GetRowCount(DataGridViewElementStates.Visible);

			int visibleHeight = GetAvailableSize().Height - ColumnHeadersHeight - (hScrollBar.Visible ? hScrollBar.Height : 0);
			int displayedRows = 0;
			int heightUsed = 0;

			// Only count rows that are fully displayed. If a partially displayed
			// row is counted, the large change will be too big, and it will not
			// be possible to scroll all the way to the last row
			for (int i = 0; i < Rows.Count; i++)
			{
				if (IsRowVisible(i))
				{
					heightUsed += Rows.SharedRow(i).Height;
					if (heightUsed > visibleHeight)
						break;

					displayedRows++;
				}
			}

			bool needsVScrollBar = visibleRowCount > displayedRows;

			if (needsVScrollBar)
			{
				vScrollBar.Minimum = 0;
				vScrollBar.Maximum = visibleRowCount - 1;
				vScrollBar.LargeChange = Math.Max(1, displayedRows);
				vScrollBar.SmallChange = 1;

				if (FirstDisplayedScrollingRowIndex >= 0)
				{
					int visibleRowIndex;

					if (visibleRowCount == Rows.Count)
						visibleRowIndex = FirstDisplayedScrollingRowIndex;
					else
					{
						visibleRowIndex = 0;

						for (int i = 0; (i < FirstDisplayedScrollingRowIndex) && (i < Rows.Count); i++)
						{
							if (IsRowVisible(i))
								visibleRowIndex++;
						}
					}

					int newValue = Math.Max(vScrollBar.Minimum, Math.Min(vScrollBar.Maximum - vScrollBar.LargeChange + 1, visibleRowIndex));
					
					if (vScrollBar.Value != newValue)
						vScrollBar.Value = newValue;
				}

				vScrollBar.Visible = true;
			}
			else
				vScrollBar.Visible = false;
		}



		/********************************************************************/
		/// <summary>
		/// Update horizontal scrollbar values based on DataGridView state
		/// </summary>
		/********************************************************************/
		private void UpdateHScrollBar()
		{
			int visibleWidth = GetAvailableSize().Width - (vScrollBar.Visible ? vScrollBar.Width : 0);
			int totalColumnsWidth = 0;

			foreach (DataGridViewColumn column in Columns)
			{
				if (column.Visible)
					totalColumnsWidth += column.Width;
			}

			bool needsHScrollBar = totalColumnsWidth > visibleWidth;

			if (needsHScrollBar)
			{
				hScrollBar.Minimum = 0;
				hScrollBar.Maximum = totalColumnsWidth - 1;
				hScrollBar.LargeChange = visibleWidth;
				hScrollBar.SmallChange = Math.Max(1, visibleWidth / 10);

				if (FirstDisplayedScrollingColumnIndex >= 0)
				{
					int currentScrollPosition = 0;

					for (int i = 0; (i < FirstDisplayedScrollingColumnIndex) && (i < Columns.Count); i++)
					{
						if (Columns[i].Visible)
							currentScrollPosition += Columns[i].Width;
					}

					currentScrollPosition += HorizontalScrollingOffset;
					int newValue = Math.Max(hScrollBar.Minimum, Math.Min(hScrollBar.Maximum - hScrollBar.LargeChange + 1, currentScrollPosition));
					
					if (hScrollBar.Value != newValue)
						hScrollBar.Value = newValue;
				}

				hScrollBar.Visible = true;
			}
			else
				hScrollBar.Visible = false;
		}



		/********************************************************************/
		/// <summary>
		/// Handle vertical scrollbar value changed event
		/// </summary>
		/********************************************************************/
		private void VScrollBar_ValueChanged(object sender, EventArgs e)
		{
			if (updatingScrollBars)
				return;

			updatingScrollBars = true;

			try
			{
				int targetVisibleIndex = vScrollBar.Value;
				int targetRowIndex = 0;

				if (Rows.GetRowCount(DataGridViewElementStates.Visible) == Rows.Count)
					targetRowIndex = targetVisibleIndex;
				else
				{
					int currentVisibleIndex = 0;

					for (int i = 0; i < Rows.Count; i++)
					{
						if (!IsRowVisible(i))
							continue;

						if (currentVisibleIndex == targetVisibleIndex)
						{
							targetRowIndex = i;
							break;
						}

						currentVisibleIndex++;
					}
				}

				if (targetRowIndex < Rows.Count)
					FirstDisplayedScrollingRowIndex = targetRowIndex;
			}
			finally
			{
				updatingScrollBars = false;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Handle horizontal scrollbar value changed event
		/// </summary>
		/********************************************************************/
		private void HScrollBar_ValueChanged(object sender, EventArgs e)
		{
			if (updatingScrollBars)
				return;

			updatingScrollBars = true;

			try
			{
				int targetPixelPosition = hScrollBar.Value;
				
				// Clamp target position to valid range
				// The grid has already been resized to exclude the vertical scrollbar
				int visibleWidth = ClientSize.Width;
				int totalColumnsWidth = 0;

				foreach (DataGridViewColumn column in Columns)
				{
					if (column.Visible)
						totalColumnsWidth += column.Width;
				}
				
				int maxScroll = Math.Max(0, totalColumnsWidth - visibleWidth);
				targetPixelPosition = Math.Min(targetPixelPosition, maxScroll);

				HorizontalScrollingOffset = targetPixelPosition;
			}
			finally
			{
				updatingScrollBars = false;
			}
		}
		#endregion

		#region Drawing
		/********************************************************************/
		/// <summary>
		/// Return the font to use
		/// </summary>
		/********************************************************************/
		private Font GetFont()
		{
			return Font;
		}



		/********************************************************************/
		/// <summary>
		/// Return the colors to use for the current state
		/// </summary>
		/********************************************************************/
		private HeaderStateColors GetHeaderColors(int columnIndex)
		{
			if (columnIndex == pressedHeaderColumnIndex)
			{
				return new HeaderStateColors
				{
					BorderColor = colors.PressedHeaderBorderColor,
					BackgroundStartColor = colors.PressedHeaderBackgroundStartColor,
					BackgroundStopColor = colors.PressedHeaderBackgroundStopColor,
					TextColor = colors.PressedHeaderTextColor
				};
			}

			return new HeaderStateColors
			{
				BorderColor = colors.NormalHeaderBorderColor,
				BackgroundStartColor = colors.NormalHeaderBackgroundStartColor,
				BackgroundStopColor = colors.NormalHeaderBackgroundStopColor,
				TextColor = colors.NormalHeaderTextColor
			};
		}



		/********************************************************************/
		/// <summary>
		/// Return the colors to use for the current state. The text color
		/// is taken from the cell style, which holds the theme color unless
		/// it has been overridden
		/// </summary>
		/********************************************************************/
		private CellStateColors GetCellColors(DataGridViewElementStates state, DataGridViewCellStyle cellStyle)
		{
			if ((state & DataGridViewElementStates.Selected) != 0)
			{
				Color selectedTextColor = cellStyle?.SelectionForeColor ?? Color.Empty;

				return new CellStateColors
				{
					BackgroundStartColor = colors.SelectedCellBackgroundStartColor,
					BackgroundMiddleColor = colors.SelectedCellBackgroundMiddleColor,
					BackgroundStopColor = colors.SelectedCellBackgroundStopColor,
					TextColor = selectedTextColor.IsEmpty ? colors.SelectedCellTextColor : selectedTextColor,
					LinkColor = colors.SelectedCellLinkColor
				};
			}

			Color normalTextColor = cellStyle?.ForeColor ?? Color.Empty;

			return new CellStateColors
			{
				BackgroundStartColor = colors.NormalCellBackgroundStartColor,
				BackgroundMiddleColor = colors.NormalCellBackgroundMiddleColor,
				BackgroundStopColor = colors.NormalCellBackgroundStopColor,
				TextColor = normalTextColor.IsEmpty ? colors.NormalCellTextColor : normalTextColor,
				LinkColor = colors.NormalCellLinkColor
			};
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single column header
		/// </summary>
		/********************************************************************/
		private void DrawColumnHeader(Graphics g, int columnIndex, Rectangle rect, HeaderStateColors headerStateColors, object value)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;

			// The sort glyph is taken from the header cell, so it works both
			// when the grid sorts itself and when the owner sorts the data
			// (programmatic sort mode) and just tells which glyph to show
			SortOrder sortOrder = Columns[columnIndex].HeaderCell.SortGlyphDirection;

			DrawColumnHeaderBackground(g, rect, headerStateColors);
			DrawColumnHeaderText(g, rect, headerStateColors, value, sortOrder != SortOrder.None);
			DrawSortGlyph(g, sortOrder, rect, headerStateColors);
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single column header background
		/// </summary>
		/********************************************************************/
		private void DrawColumnHeaderBackground(Graphics g, Rectangle rect, HeaderStateColors headerStateColors)
		{
			using (LinearGradientBrush brush = new LinearGradientBrush(rect, headerStateColors.BackgroundStartColor, headerStateColors.BackgroundStopColor, LinearGradientMode.Vertical))
			{
				g.FillRectangle(brush, rect);
			}

			using (Pen borderPen = new Pen(headerStateColors.BorderColor))
			{
				g.DrawLine(borderPen, rect.X, rect.Y + rect.Height - 1, rect.X + rect.Width - 1, rect.Y + rect.Height - 1);
				g.DrawLine(borderPen, rect.X + rect.Width - 1, rect.Y + rect.Height - 1, rect.X + rect.Width - 1, rect.Y);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single column header text
		/// </summary>
		/********************************************************************/
		private void DrawColumnHeaderText(Graphics g, Rectangle rect, HeaderStateColors headerStateColors, object value, bool hasSortGlyph)
		{
			if (value != null)
			{
				string text = value.ToString();

				if (!string.IsNullOrEmpty(text))
				{
					// Make room for the sort glyph, so the text is not drawn below it
					int glyphSpace = hasSortGlyph ? GlyphWidthSize + 4 : 0;
					Rectangle textRect = new Rectangle(rect.X + 2, rect.Y, rect.Width - 4 - glyphSpace, rect.Height - 1);

					TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
					TextRenderer.DrawText(g, text, fonts.RegularFont, textRect, headerStateColors.TextColor, flags);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Draw the sort icon
		/// </summary>
		/********************************************************************/
		private void DrawSortGlyph(Graphics g, SortOrder sortOrder, Rectangle rect, HeaderStateColors headerStateColors)
		{
			if (sortOrder == SortOrder.None)
				return;

			int glyphX = rect.Right - GlyphWidthSize - 4;
			int glyphY = rect.Top + ((rect.Height - 1 - GlyphHeightSize) / 2);

			Point[] triangle;

			if (sortOrder == SortOrder.Ascending)
			{
				triangle =
				[
					new Point(glyphX, glyphY + GlyphHeightSize),
					new Point(glyphX + GlyphWidthSize, glyphY + GlyphHeightSize),
					new Point(glyphX + (GlyphWidthSize / 2), glyphY)
				];
			}
			else
			{
				triangle =
				[
					new Point(glyphX, glyphY),
					new Point(glyphX + GlyphWidthSize, glyphY),
					new Point(glyphX + (GlyphWidthSize / 2), glyphY + GlyphHeightSize)
				];
			}

			using (Brush brush = new SolidBrush(headerStateColors.TextColor))
			{
				g.FillPolygon(brush, triangle);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single column cell
		/// </summary>
		/********************************************************************/
		private void DrawColumnCell(Graphics g, Rectangle rect, Font font, CellStateColors cellStateColors, DataGridViewContentAlignment alignment, object value, bool isLink = false)
		{
			DrawColumnCellBackground(g, rect, cellStateColors);

			if (isLink)
			{
				using (Font linkFont = new Font(font, FontStyle.Underline))
				{
					DrawColumnCellText(g, rect, linkFont, cellStateColors.LinkColor, alignment, value);
				}
			}
			else
				DrawColumnCellText(g, rect, font, cellStateColors.TextColor, alignment, value);
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single column cell background
		/// </summary>
		/********************************************************************/
		private void DrawColumnCellBackground(Graphics g, Rectangle rect, CellStateColors cellStateColors)
		{
			g.SmoothingMode = SmoothingMode.None;

			using (LinearGradientBrush brush = new LinearGradientBrush(rect, cellStateColors.BackgroundStartColor, cellStateColors.BackgroundStopColor, LinearGradientMode.Vertical))
			{
				ColorBlend blend = new ColorBlend
				{
					Colors = [ cellStateColors.BackgroundStartColor, cellStateColors.BackgroundMiddleColor, cellStateColors.BackgroundMiddleColor, cellStateColors.BackgroundStopColor ],
					Positions = [ 0.0f, 0.1f, 0.7f, 1.0f ]
				};

				brush.InterpolationColors = blend;

				g.FillRectangle(brush, rect);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single column cell text
		/// </summary>
		/********************************************************************/
		private void DrawColumnCellText(Graphics g, Rectangle rect, Font font, Color textColor, DataGridViewContentAlignment alignment, object value)
		{
			if (value != null)
			{
				string text = value.ToString();

				if (!string.IsNullOrEmpty(text))
				{
					g.SmoothingMode = SmoothingMode.AntiAlias;

					Rectangle textRect = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 1, rect.Height - 1);

					TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

					switch (alignment)
					{
						case DataGridViewContentAlignment.TopLeft:
						{
							flags |= TextFormatFlags.Top | TextFormatFlags.Left;
							break;
						}

						case DataGridViewContentAlignment.TopCenter:
						{
							flags |= TextFormatFlags.Top | TextFormatFlags.HorizontalCenter;
							break;
						}

						case DataGridViewContentAlignment.TopRight:
						{
							flags |= TextFormatFlags.Top | TextFormatFlags.Right;
							break;
						}

						case DataGridViewContentAlignment.MiddleLeft:
						{
							flags |= TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
							break;
						}

						case DataGridViewContentAlignment.MiddleCenter:
						{
							flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
							break;
						}

						case DataGridViewContentAlignment.MiddleRight:
						{
							flags |= TextFormatFlags.Right | TextFormatFlags.VerticalCenter;
							break;
						}

						case DataGridViewContentAlignment.BottomLeft:
						{
							flags |= TextFormatFlags.Left | TextFormatFlags.Bottom;
							break;
						}

						case DataGridViewContentAlignment.BottomCenter:
						{
							flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom;
							break;
						}

						case DataGridViewContentAlignment.BottomRight:
						{
							flags |= TextFormatFlags.Right | TextFormatFlags.Bottom;
							break;
						}
					}

					TextRenderer.DrawText(g, text, font, textRect, textColor, flags);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single column cell image
		/// </summary>
		/********************************************************************/
		private void DrawColumnCellImage(Graphics g, Rectangle rect, DataGridViewContentAlignment alignment, object value)
		{
			if (value is not Image image)
				return;

			int x, y;

			switch (alignment)
			{
				case DataGridViewContentAlignment.TopLeft:
				{
					x = rect.X + 1;
					y = rect.Y + 1;
					break;
				}

				case DataGridViewContentAlignment.TopCenter:
				{
					x = rect.X + ((rect.Width - image.Width) / 2);
					y = rect.Y + 1;
					break;
				}

				case DataGridViewContentAlignment.TopRight:
				{
					x = rect.Right - image.Width - 1;
					y = rect.Y + 1;
					break;
				}

				case DataGridViewContentAlignment.MiddleLeft:
				{
					x = rect.X + 1;
					y = rect.Y + ((rect.Height - image.Height) / 2);
					break;
				}

				default:
				case DataGridViewContentAlignment.MiddleCenter:
				{
					x = rect.X + ((rect.Width - image.Width) / 2);
					y = rect.Y + ((rect.Height - image.Height) / 2);
					break;
				}

				case DataGridViewContentAlignment.MiddleRight:
				{
					x = rect.Right - image.Width - 1;
					y = rect.Y + ((rect.Height - image.Height) / 2);
					break;
				}

				case DataGridViewContentAlignment.BottomLeft:
				{
					x = rect.X + 1;
					y = rect.Bottom - image.Height - 1;
					break;
				}

				case DataGridViewContentAlignment.BottomCenter:
				{
					x = rect.X + ((rect.Width - image.Width) / 2);
					y = rect.Bottom - image.Height - 1;
					break;
				}

				case DataGridViewContentAlignment.BottomRight:
				{
					x = rect.Right - image.Width - 1;
					y = rect.Bottom - image.Height - 1;
					break;
				}
			}

			g.DrawImage(image, x, y, image.Width, image.Height);
		}
		#endregion
	}
}
