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
using Polycode.NostalgicPlayer.Platform.Windows.Native;

namespace Polycode.NostalgicPlayer.Controls.Lists
{
	/// <summary>
	/// The real list box used inside NostalgicListBox. It is owner drawn
	/// and has no native scroll bars, since the owner shows its own
	/// themed scroll bars instead
	/// </summary>
	internal class NostalgicListBoxInternal : ListBox, IThemeControl
	{
		private const int TextPadding = 2;

		private struct ItemStateColors
		{
			public Color BackgroundStartColor { get; init; }
			public Color BackgroundMiddleColor { get; init; }
			public Color BackgroundStopColor { get; init; }
			public Color TextColor { get; init; }
		}

		private IListBoxColors colors;
		private IFonts fonts;

		private FontConfiguration fontConfiguration;

		private int horizontalOffset;

		private bool handleReady;
		private int lastTopIndex;
		private bool checkingTopIndex;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public NostalgicListBoxInternal()
		{
			SetStyle(ControlStyles.ResizeRedraw, true);

			DrawMode = DrawMode.OwnerDrawFixed;
			IntegralHeight = false;
			BorderStyle = BorderStyle.None;

			if (DesignerHelper.IsInDesignMode())
				SetTheme(new StandardTheme());
		}

		#region Properties
		/********************************************************************/
		/// <summary>
		/// Indicate if the list box is rebuilding its items internally,
		/// e.g. because the font changed. The selection is restored
		/// afterwards, so selection events sent meanwhile should be
		/// ignored
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsRefreshingItems { get; private set; }



		/********************************************************************/
		/// <summary>
		/// Set the FontConfiguration component to use for this control
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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
		/// Number of pixels the items are scrolled horizontally
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int HorizontalOffset
		{
			get => horizontalOffset;

			set
			{
				if (horizontalOffset != value)
				{
					horizontalOffset = value;
					Invalidate();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Tells whether the items can be scrolled horizontally. If so,
		/// the left and right keys will scroll instead of changing the
		/// selection, as a normal list box does
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CanScrollHorizontally
		{
			get; set;
		}
		#endregion

		#region Events
		/********************************************************************/
		/// <summary>
		/// Is called when items has been added or removed
		/// </summary>
		/********************************************************************/
		public event EventHandler ItemsChanged;



		/********************************************************************/
		/// <summary>
		/// Is called when the top index has changed, e.g. when navigating
		/// with the keyboard
		/// </summary>
		/********************************************************************/
		public event EventHandler TopIndexChanged;



		/********************************************************************/
		/// <summary>
		/// Is called when the mouse wheel is used. Delta is positive or
		/// negative depending on the direction. If the wheel is a horizontal
		/// wheel or shift is held down, the horizontal flag is set
		/// </summary>
		/********************************************************************/
		public event Action<int, bool> MouseWheelScrolled;



		/********************************************************************/
		/// <summary>
		/// Is called when the font has changed
		/// </summary>
		/********************************************************************/
		public event EventHandler ItemFontChanged;
		#endregion

		#region Public methods
		/********************************************************************/
		/// <summary>
		/// Return the width in pixels needed to show the item at the given
		/// index
		/// </summary>
		/********************************************************************/
		public int GetItemWidth(int index)
		{
			return TextRenderer.MeasureText(GetItemText(Items[index]), Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width + TextPadding * 2;
		}
		#endregion

		#region Initialize
		/********************************************************************/
		/// <summary>
		/// Remove the native scroll bars
		/// </summary>
		/********************************************************************/
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams cp = base.CreateParams;
				cp.Style &= ~(int)(WS.VSCROLL | WS.HSCROLL);

				return cp;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the control to use custom rendering
		/// </summary>
		/********************************************************************/
		protected override void OnHandleCreated(EventArgs e)
		{
			// The base method adds all items to the native list box. The theme
			// and font must be set afterwards, because changing the font before
			// that will also add the items, so they would be added twice
			base.OnHandleCreated(e);

			if (DesignerHelper.IsInDesignMode(this))
				SetTheme(new StandardTheme());

			UpdateFont();

			lastTopIndex = TopIndex;
			handleReady = true;

			// Items added before the handle was created did not send any
			// messages, so tell the owner to recalculate everything
			ItemsChanged?.Invoke(this, EventArgs.Empty);
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected override void OnHandleDestroyed(EventArgs e)
		{
			handleReady = false;

			base.OnHandleDestroyed(e);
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
			colors = theme.ListBoxColors;
			fonts = theme.StandardFonts;

			UpdateBackColor();
			UpdateFont();

			Invalidate();
		}
		#endregion

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Watch the messages sent to the list box, so the owner can be
		/// told about changes
		/// </summary>
		/********************************************************************/
		protected override void WndProc(ref Message m)
		{
			WM message = (WM)m.Msg;

			switch (message)
			{
				case WM.MOUSEWHEEL:
				case WM.MOUSEHWHEEL:
				{
					// The list box does not have any native scroll bars, so
					// let the owner scroll using its own scroll bars
					int delta = (short)((m.WParam.ToInt64() >> 16) & 0xffff);
					bool horizontal = (message == WM.MOUSEHWHEEL) || ((ModifierKeys & Keys.Shift) != 0);

					// Horizontal wheels report the opposite direction
					if (message == WM.MOUSEHWHEEL)
						delta = -delta;

					MouseWheelScrolled?.Invoke(delta, horizontal);

					m.Result = IntPtr.Zero;
					return;
				}
			}

			base.WndProc(ref m);

			if (!handleReady || (message == WM.DESTROY) || (message == WM.NCDESTROY))
				return;

			switch ((LB)m.Msg)
			{
				case LB.ADDSTRING:
				case LB.INSERTSTRING:
				case LB.DELETESTRING:
				case LB.RESETCONTENT:
				{
					ItemsChanged?.Invoke(this, EventArgs.Empty);
					break;
				}
			}

			CheckTopIndex();
		}



		/********************************************************************/
		/// <summary>
		/// Scroll horizontally when using left and right keys, as a normal
		/// list box does when it has a horizontal scroll bar
		/// </summary>
		/********************************************************************/
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);

			if (!e.Handled && CanScrollHorizontally && (e.Modifiers == Keys.None))
			{
				if (e.KeyCode == Keys.Left)
				{
					MouseWheelScrolled?.Invoke(120, true);
					e.Handled = true;
				}
				else if (e.KeyCode == Keys.Right)
				{
					MouseWheelScrolled?.Invoke(-120, true);
					e.Handled = true;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		protected override void OnEnabledChanged(EventArgs e)
		{
			UpdateBackColor();
			Invalidate();

			base.OnEnabledChanged(e);
		}



		/********************************************************************/
		/// <summary>
		/// Draw a single item
		/// </summary>
		/********************************************************************/
		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			Graphics g = e.Graphics;
			Rectangle rect = e.Bounds;

			if ((e.Index < 0) || (e.Index >= Items.Count))
			{
				using (SolidBrush brush = new SolidBrush(colors.BackgroundColor))
				{
					g.FillRectangle(brush, rect);
				}

				return;
			}

			ItemStateColors stateColors = GetItemColors(e.State);

			DrawItemBackground(g, rect, stateColors);
			DrawItemText(g, rect, stateColors, e.Index);

			if (((e.State & DrawItemState.Focus) != 0) && ((e.State & DrawItemState.NoFocusRect) == 0))
				ControlPaint.DrawFocusRectangle(g, rect, stateColors.TextColor, stateColors.BackgroundMiddleColor);
		}
		#endregion

		#region Event handlers
		/********************************************************************/
		/// <summary>
		/// React when the attached FontConfiguration recalculates its font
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
			Font font = fontConfiguration?.Font ?? fonts?.RegularFont;
			if (font == null)
				return;

			// Changing the font makes the base list box rebuild all its
			// items, which sends selection changed events, even though
			// the selection is the same afterwards
			IsRefreshingItems = true;

			try
			{
				Font = font;
				ItemHeight = Math.Min(TextRenderer.MeasureText("Xg", font).Height + 2, 255);
			}
			finally
			{
				IsRefreshingItems = false;
			}

			ItemFontChanged?.Invoke(this, EventArgs.Empty);
		}



		/********************************************************************/
		/// <summary>
		/// Set the background color used for the area without any items
		/// </summary>
		/********************************************************************/
		private void UpdateBackColor()
		{
			if (colors != null)
				BackColor = colors.BackgroundColor;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the top index has changed and tell the owner if so
		/// </summary>
		/********************************************************************/
		private void CheckTopIndex()
		{
			if (checkingTopIndex || !IsHandleCreated)
				return;

			checkingTopIndex = true;

			try
			{
				int topIndex = TopIndex;

				if (topIndex != lastTopIndex)
				{
					lastTopIndex = topIndex;
					TopIndexChanged?.Invoke(this, EventArgs.Empty);
				}
			}
			finally
			{
				checkingTopIndex = false;
			}
		}
		#endregion

		#region Drawing
		/********************************************************************/
		/// <summary>
		/// Find the colors to use for an item
		/// </summary>
		/********************************************************************/
		private ItemStateColors GetItemColors(DrawItemState state)
		{
			if (!Enabled)
			{
				return new ItemStateColors
				{
					BackgroundStartColor = colors.DisabledItemBackgroundStartColor,
					BackgroundMiddleColor = colors.DisabledItemBackgroundMiddleColor,
					BackgroundStopColor = colors.DisabledItemBackgroundStopColor,
					TextColor = colors.DisabledItemTextColor
				};
			}

			if ((state & DrawItemState.Selected) != 0)
			{
				return new ItemStateColors
				{
					BackgroundStartColor = colors.SelectedItemBackgroundStartColor,
					BackgroundMiddleColor = colors.SelectedItemBackgroundMiddleColor,
					BackgroundStopColor = colors.SelectedItemBackgroundStopColor,
					TextColor = colors.SelectedItemTextColor
				};
			}

			return new ItemStateColors
			{
				BackgroundStartColor = colors.NormalItemBackgroundStartColor,
				BackgroundMiddleColor = colors.NormalItemBackgroundMiddleColor,
				BackgroundStopColor = colors.NormalItemBackgroundStopColor,
				TextColor = colors.NormalItemTextColor
			};
		}



		/********************************************************************/
		/// <summary>
		/// Draw the background of a single item
		/// </summary>
		/********************************************************************/
		private void DrawItemBackground(Graphics g, Rectangle rect, ItemStateColors stateColors)
		{
			g.SmoothingMode = SmoothingMode.None;

			using (LinearGradientBrush brush = new LinearGradientBrush(rect, stateColors.BackgroundStartColor, stateColors.BackgroundStopColor, LinearGradientMode.Vertical))
			{
				ColorBlend blend = new ColorBlend
				{
					Colors = [ stateColors.BackgroundStartColor, stateColors.BackgroundMiddleColor, stateColors.BackgroundMiddleColor, stateColors.BackgroundStopColor ],
					Positions = [ 0.0f, 0.1f, 0.7f, 1.0f ]
				};

				brush.InterpolationColors = blend;

				g.FillRectangle(brush, rect);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Draw the text of a single item
		/// </summary>
		/********************************************************************/
		private void DrawItemText(Graphics g, Rectangle rect, ItemStateColors stateColors, int itemIndex)
		{
			string text = GetItemText(Items[itemIndex]);

			Rectangle textRect = new Rectangle(rect.X + TextPadding - horizontalOffset, rect.Y, int.MaxValue / 2, rect.Height);
			TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

			g.SetClip(rect);
			TextRenderer.DrawText(g, text, Font, textRect, stateColors.TextColor, flags);
			g.ResetClip();
		}
		#endregion
	}
}
