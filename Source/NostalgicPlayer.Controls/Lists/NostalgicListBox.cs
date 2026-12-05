/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Controls.Components;
using Polycode.NostalgicPlayer.Controls.Designer;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;

namespace Polycode.NostalgicPlayer.Controls.Lists
{
	/// <summary>
	/// Themed list box. It uses a real list box inside, so it behaves
	/// like a normal Windows list box, but with themed rendering and
	/// themed scroll bars
	/// </summary>
	[DefaultEvent(nameof(SelectedIndexChanged))]
	[DefaultProperty(nameof(Items))]
	public partial class NostalgicListBox : UserControl, IThemeControl, IFontConfiguration
	{
		private bool vScrollBarVisible;
		private bool hScrollBarVisible;

		private bool updatingScrollBars;
		private bool syncingTopIndex;
		private bool updatePending;

		private int maxItemWidth;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public NostalgicListBox()
		{
			InitializeComponent();

			maxItemWidth = -1;

			nostalgicListBoxInternal.ItemsChanged += ListBox_ItemsChanged;
			nostalgicListBoxInternal.TopIndexChanged += ListBox_TopIndexChanged;
			nostalgicListBoxInternal.MouseWheelScrolled += ListBox_MouseWheelScrolled;
			nostalgicListBoxInternal.ItemFontChanged += ListBox_ItemTextChanged;
			nostalgicListBoxInternal.DisplayMemberChanged += ListBox_ItemTextChanged;
			nostalgicListBoxInternal.FormatStringChanged += ListBox_ItemTextChanged;
			nostalgicListBoxInternal.FormattingEnabledChanged += ListBox_ItemTextChanged;

			nostalgicVScrollBar.ValueChanged += VScrollBar_ValueChanged;
			nostalgicHScrollBar.ValueChanged += HScrollBar_ValueChanged;
		}

		#region Redirected designer properties
		/********************************************************************/
		/// <summary>
		/// Return the item collection
		/// </summary>
		/********************************************************************/
		[Category("Data")]
		[Description("The items in the list box.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[MergableProperty(false)]
		public ListBox.ObjectCollection Items => nostalgicListBoxInternal.Items;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[Category("Behavior")]
		[Description("Indicates if the list box is to be single-select, multi-select or not selectable.")]
		[DefaultValue(SelectionMode.One)]
		public SelectionMode SelectionMode
		{
			get => nostalgicListBoxInternal.SelectionMode;

			set => nostalgicListBoxInternal.SelectionMode = value;
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[Category("Behavior")]
		[Description("Controls whether the list is sorted.")]
		[DefaultValue(false)]
		public bool Sorted
		{
			get => nostalgicListBoxInternal.Sorted;

			set => nostalgicListBoxInternal.Sorted = value;
		}
		#endregion

		#region Redirected runtime properties
		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int SelectedIndex
		{
			get => nostalgicListBoxInternal.SelectedIndex;

			set => nostalgicListBoxInternal.SelectedIndex = value;
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object SelectedItem
		{
			get => nostalgicListBoxInternal.SelectedItem;

			set => nostalgicListBoxInternal.SelectedItem = value;
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ListBox.SelectedIndexCollection SelectedIndices => nostalgicListBoxInternal.SelectedIndices;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ListBox.SelectedObjectCollection SelectedItems => nostalgicListBoxInternal.SelectedItems;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object SelectedValue
		{
			get => nostalgicListBoxInternal.SelectedValue;

			set => nostalgicListBoxInternal.SelectedValue = value;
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
			get => nostalgicListBoxInternal.UseFont;

			set => nostalgicListBoxInternal.UseFont = value;
		}
		#endregion

		#region Redirected events
		/********************************************************************/
		/// <summary>
		/// Occurs when the SelectedIndex property has changed
		/// </summary>
		/********************************************************************/
		[Category("Behavior")]
		public event EventHandler SelectedIndexChanged;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			SelectedIndexChanged?.Invoke(this, e);
		}



		/********************************************************************/
		/// <summary>
		/// Occurs when the SelectedValue property has changed
		/// </summary>
		/********************************************************************/
		[Category("Property Changed")]
		public event EventHandler SelectedValueChanged;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected virtual void OnSelectedValueChanged(EventArgs e)
		{
			SelectedValueChanged?.Invoke(this, e);
		}
		#endregion

		#region Redirected public methods
		/********************************************************************/
		/// <summary>
		/// Prevent the control from drawing until EndUpdate is called
		/// </summary>
		/********************************************************************/
		public void BeginUpdate()
		{
			nostalgicListBoxInternal.BeginUpdate();
		}



		/********************************************************************/
		/// <summary>
		/// Resume drawing after BeginUpdate
		/// </summary>
		/********************************************************************/
		public void EndUpdate()
		{
			nostalgicListBoxInternal.EndUpdate();

			UpdateScrollBars();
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

		#region Overrides
		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected override void OnEnabledChanged(EventArgs e)
		{
			UpdateScrollBars();

			base.OnEnabledChanged(e);
		}
		#endregion

		#region Handlers
		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void NostalgicBox_SizeChanged(object sender, EventArgs e)
		{
			UpdateScrollBars();
		}



		/********************************************************************/
		/// <summary>
		/// Items has been added or removed. Many items can be added at once,
		/// so the scroll bars are updated when all of them has been added
		/// </summary>
		/********************************************************************/
		private void ListBox_ItemsChanged(object sender, EventArgs e)
		{
			maxItemWidth = -1;

			if (updatePending)
				return;

			if (!nostalgicListBoxInternal.IsHandleCreated)
			{
				UpdateScrollBars();
				return;
			}

			updatePending = true;

			nostalgicListBoxInternal.BeginInvoke(() =>
			{
				updatePending = false;

				if (!IsDisposed)
					UpdateScrollBars();
			});
		}



		/********************************************************************/
		/// <summary>
		/// The text of the items may have changed
		/// </summary>
		/********************************************************************/
		private void ListBox_ItemTextChanged(object sender, EventArgs e)
		{
			maxItemWidth = -1;

			UpdateScrollBars();
			nostalgicListBoxInternal.Invalidate();
		}



		/********************************************************************/
		/// <summary>
		/// The list box has scrolled by itself, e.g. via the keyboard
		/// </summary>
		/********************************************************************/
		private void ListBox_TopIndexChanged(object sender, EventArgs e)
		{
			if (syncingTopIndex || updatingScrollBars)
				return;

			syncingTopIndex = true;

			try
			{
				nostalgicVScrollBar.Value = nostalgicListBoxInternal.TopIndex;
			}
			finally
			{
				syncingTopIndex = false;
			}
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void ListBox_MouseWheelScrolled(int delta, bool horizontal)
		{
			if (horizontal)
			{
				if (hScrollBarVisible)
					nostalgicHScrollBar.Value -= delta / 120 * nostalgicHScrollBar.SmallChange;
			}
			else
			{
				if (vScrollBarVisible)
					nostalgicVScrollBar.CalculateValueForMouseWheel(new MouseEventArgs(MouseButtons.None, 0, 0, 0, delta));
			}
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void VScrollBar_ValueChanged(object sender, EventArgs e)
		{
			if (syncingTopIndex || updatingScrollBars)
				return;

			syncingTopIndex = true;

			try
			{
				nostalgicListBoxInternal.TopIndex = nostalgicVScrollBar.Value;

				// The list box may adjust the top index, so make sure the
				// scroll bar shows the real position
				int topIndex = nostalgicListBoxInternal.TopIndex;
				if (nostalgicVScrollBar.Value != topIndex)
					nostalgicVScrollBar.Value = topIndex;
			}
			finally
			{
				syncingTopIndex = false;
			}
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void HScrollBar_ValueChanged(object sender, EventArgs e)
		{
			nostalgicListBoxInternal.HorizontalOffset = hScrollBarVisible ? nostalgicHScrollBar.Value : 0;
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void SelectedIndexChangedHandler(object sender, EventArgs e)
		{
			if (nostalgicListBoxInternal.IsRefreshingItems)
				return;

			OnSelectedIndexChanged(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void SelectedValueChangedHandler(object sender, EventArgs e)
		{
			if (nostalgicListBoxInternal.IsRefreshingItems)
				return;

			OnSelectedValueChanged(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void ClickHandler(object sender, EventArgs e)
		{
			OnClick(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void DoubleClickHandler(object sender, EventArgs e)
		{
			OnDoubleClick(e);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void MouseClickHandler(object sender, MouseEventArgs e)
		{
			OnMouseClick(ToOwnerMouseEventArgs(e));
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void MouseDoubleClickHandler(object sender, MouseEventArgs e)
		{
			OnMouseDoubleClick(ToOwnerMouseEventArgs(e));
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void MouseDownHandler(object sender, MouseEventArgs e)
		{
			OnMouseDown(ToOwnerMouseEventArgs(e));
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void MouseUpHandler(object sender, MouseEventArgs e)
		{
			OnMouseUp(ToOwnerMouseEventArgs(e));
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void MouseMoveHandler(object sender, MouseEventArgs e)
		{
			OnMouseMove(ToOwnerMouseEventArgs(e));
		}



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
		private void KeyPressHandler(object sender, KeyPressEventArgs e)
		{
			OnKeyPress(e);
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
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Convert a point in the inner list box to this control
		/// </summary>
		/********************************************************************/
		private Point ToOwnerCoordinates(Point p)
		{
			return PointToClient(nostalgicListBoxInternal.PointToScreen(p));
		}



		/********************************************************************/
		/// <summary>
		/// Convert mouse event arguments from the inner list box to this
		/// control
		/// </summary>
		/********************************************************************/
		private MouseEventArgs ToOwnerMouseEventArgs(MouseEventArgs e)
		{
			Point p = ToOwnerCoordinates(e.Location);

			return new MouseEventArgs(e.Button, e.Clicks, p.X, p.Y, e.Delta);
		}



		/********************************************************************/
		/// <summary>
		/// Return the size of the area the list and scroll bars share
		/// </summary>
		/********************************************************************/
		private Size GetAvailableSize()
		{
			return nostalgicBox.DisplayRectangle.Size;
		}



		/********************************************************************/
		/// <summary>
		/// Return the width of the widest item
		/// </summary>
		/********************************************************************/
		private int GetMaxItemWidth()
		{
			if (maxItemWidth < 0)
			{
				int width = 0;
				int count = nostalgicListBoxInternal.Items.Count;

				for (int i = 0; i < count; i++)
					width = Math.Max(width, nostalgicListBoxInternal.GetItemWidth(i));

				maxItemWidth = width;
			}

			return maxItemWidth;
		}



		/********************************************************************/
		/// <summary>
		/// Calculate which scroll bars to show and their values
		/// </summary>
		/********************************************************************/
		private void UpdateScrollBars()
		{
			if (updatingScrollBars)
				return;

			updatingScrollBars = true;

			try
			{
				// Iteratively calculate scroll bar visibility until it stabilizes.
				// This handles the chicken-and-egg problem where each scroll bar's
				// visibility affects the other's calculation
				bool previousVScrollBarVisible, previousHScrollBarVisible;
				int iterations = 3;

				do
				{
					previousVScrollBarVisible = vScrollBarVisible;
					previousHScrollBarVisible = hScrollBarVisible;

					UpdateHScrollBar();
					UpdateVScrollBar();

					iterations--;
				}
				while (((previousVScrollBarVisible != vScrollBarVisible) || (previousHScrollBarVisible != hScrollBarVisible)) && (iterations >= 0));

				FixPositionAndSizes();
			}
			finally
			{
				updatingScrollBars = false;
			}

			// The list box may have adjusted its top index after being resized
			if (vScrollBarVisible && (nostalgicVScrollBar.Value != nostalgicListBoxInternal.TopIndex))
				ListBox_TopIndexChanged(this, EventArgs.Empty);

			nostalgicListBoxInternal.HorizontalOffset = hScrollBarVisible ? nostalgicHScrollBar.Value : 0;
		}



		/********************************************************************/
		/// <summary>
		/// Update vertical scroll bar values
		/// </summary>
		/********************************************************************/
		private void UpdateVScrollBar()
		{
			int count = nostalgicListBoxInternal.Items.Count;
			int itemHeight = Math.Max(1, nostalgicListBoxInternal.ItemHeight);

			int visibleHeight = GetAvailableSize().Height - (hScrollBarVisible ? nostalgicHScrollBar.Height : 0);
			int displayedItems = Math.Max(1, visibleHeight / itemHeight);

			vScrollBarVisible = count > displayedItems;

			if (vScrollBarVisible)
			{
				nostalgicVScrollBar.Minimum = 0;
				nostalgicVScrollBar.Maximum = count - 1;
				nostalgicVScrollBar.LargeChange = displayedItems;
				nostalgicVScrollBar.SmallChange = 1;
				nostalgicVScrollBar.Value = nostalgicListBoxInternal.TopIndex;
			}
			else
			{
				nostalgicVScrollBar.Value = 0;

				if (nostalgicListBoxInternal.IsHandleCreated && (nostalgicListBoxInternal.TopIndex != 0))
					nostalgicListBoxInternal.TopIndex = 0;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Update horizontal scroll bar values
		/// </summary>
		/********************************************************************/
		private void UpdateHScrollBar()
		{
			int visibleWidth = GetAvailableSize().Width - (vScrollBarVisible ? nostalgicVScrollBar.Width : 0);
			int totalWidth = GetMaxItemWidth();

			hScrollBarVisible = (visibleWidth > 0) && (totalWidth > visibleWidth);

			if (hScrollBarVisible)
			{
				int value = nostalgicHScrollBar.Value;

				nostalgicHScrollBar.Minimum = 0;
				nostalgicHScrollBar.Maximum = totalWidth - 1;
				nostalgicHScrollBar.LargeChange = visibleWidth;
				nostalgicHScrollBar.SmallChange = Math.Max(1, visibleWidth / 10);
				nostalgicHScrollBar.Value = value;
			}
			else
				nostalgicHScrollBar.Value = 0;

			nostalgicListBoxInternal.CanScrollHorizontally = hScrollBarVisible;
		}



		/********************************************************************/
		/// <summary>
		/// Fix sizes and positions on the controls
		/// </summary>
		/********************************************************************/
		private void FixPositionAndSizes()
		{
			Size availableSize = GetAvailableSize();

			int vScrollBarWidth = nostalgicVScrollBar.Width;
			int hScrollBarHeight = nostalgicHScrollBar.Height;

			int newWidth = Math.Max(0, availableSize.Width - (vScrollBarVisible ? vScrollBarWidth : 0));
			int newHeight = Math.Max(0, availableSize.Height - (hScrollBarVisible ? hScrollBarHeight : 0));

			nostalgicListBoxInternal.SetBounds(0, 0, newWidth, newHeight);
			nostalgicVScrollBar.SetBounds(newWidth, 0, vScrollBarWidth, newHeight);
			nostalgicHScrollBar.SetBounds(0, newHeight, newWidth, hScrollBarHeight);
			cornerPanel.SetBounds(newWidth, newHeight, vScrollBarWidth, hScrollBarHeight);

			nostalgicVScrollBar.Visible = vScrollBarVisible;
			nostalgicHScrollBar.Visible = hScrollBarVisible;
			cornerPanel.Visible = vScrollBarVisible && hScrollBarVisible;
		}
		#endregion

		#region Designer filtering (hide properties from PropertyGrid)
		/********************************************************************/
		/// <summary>
		/// Register a provider that filters properties for the designer
		/// </summary>
		/********************************************************************/
		static NostalgicListBox()
		{
			TypeDescriptor.AddProvider(new NostalgicListBoxTypeDescriptionProvider(), typeof(NostalgicListBox));
		}

		/// <summary>
		/// Filter out properties we do not want to show in the designer.
		/// This is needed for properties that we cannot override, but we do
		/// it for all our hidden properties to be sure
		/// </summary>
		private sealed class NostalgicListBoxTypeDescriptionProvider : TypeDescriptionProvider
		{
			private static readonly TypeDescriptionProvider parent = TypeDescriptor.GetProvider(typeof(UserControl));

			private static readonly string[] propertiesToHide =
			[
				nameof(AutoScroll),
				nameof(AutoScrollMargin),
				nameof(AutoScrollMinSize),
				nameof(BackColor),
				nameof(BackgroundImage),
				nameof(BackgroundImageLayout),
				nameof(BorderStyle),
				nameof(Font),
				nameof(ForeColor),
				nameof(RightToLeft),
			];

			/********************************************************************/
			/// <summary>
			/// Constructor
			/// </summary>
			/********************************************************************/
			public NostalgicListBoxTypeDescriptionProvider() : base(parent)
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
