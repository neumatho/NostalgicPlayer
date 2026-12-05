/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Polycode.NostalgicPlayer.Controls.Lists
{
	/// <summary>
	///
	/// </summary>
	public partial class NostalgicText : UserControl
	{
		private const TextFormatFlags MeasureFlags = TextFormatFlags.NoPrefix;

		private string[] lines;
		private bool wordWrap;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public NostalgicText()
		{
			InitializeComponent();

			textControl.SetControls(this, textVScrollBar, textHScrollBar);
		}

		#region Properties
		/********************************************************************/
		/// <summary>
		/// Get or set the text as individual lines. These are the lines as
		/// given, not as shown when word wrapping is enabled
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string[] Lines
		{
			get => lines;

			set
			{
				lines = value;

				textVScrollBar.Value = 0;
				textHScrollBar.Value = 0;

				FixScrollbars();

				OnTextChanged(EventArgs.Empty);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Get or set the whole text. Lines are separated by newlines
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get => lines == null ? string.Empty : string.Join(Environment.NewLine, lines);

			set => Lines = string.IsNullOrEmpty(value) ? null : value.Replace("\r\n", "\n").Split('\n');
		}



		/********************************************************************/
		/// <summary>
		/// Indicates if lines are automatically word-wrapped to the width
		/// of the control. When enabled, no horizontal scrollbar is shown
		/// </summary>
		/********************************************************************/
		[Category("Behavior")]
		[Description("Indicates if lines are automatically word-wrapped to the width of the control.")]
		[DefaultValue(false)]
		public bool WordWrap
		{
			get => wordWrap;

			set
			{
				if (value != wordWrap)
				{
					wordWrap = value;

					textHScrollBar.Value = 0;

					FixScrollbars();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Return the height of a single line
		/// </summary>
		/********************************************************************/
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int LineHeight => (int)Math.Round(Font.GetHeight(), MidpointRounding.AwayFromZero);
		#endregion

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Is called when the control resizes
		/// </summary>
		/********************************************************************/
		protected override void OnResize(EventArgs e)
		{
			// Let the base layout the docked box first, so its size is
			// up to date when calculating the scrollbars
			base.OnResize(e);

			FixScrollbars();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the font changes
		/// </summary>
		/********************************************************************/
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);

			FixScrollbars();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when a mouse wheel message arrives
		/// </summary>
		/********************************************************************/
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (textVScrollBar.Visible)
				textVScrollBar.CalculateValueForMouseWheel(e);

			base.OnMouseWheel(e);
		}
		#endregion

		#region Event handlers
		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void TextVScrollBar_ValueChanged(object sender, EventArgs e)
		{
			textControl.Invalidate();
		}



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void TextHScrollBar_ValueChanged(object sender, EventArgs e)
		{
			textControl.Invalidate();
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Find out which lines to show and calculate both scrollbar values
		/// </summary>
		/********************************************************************/
		private void FixScrollbars()
		{
			if (lines == null)
			{
				textControl.Lines = null;

				AdjustControls(false, false);

				textVScrollBar.Visible = false;
				textHScrollBar.Visible = false;
				return;
			}

			Size clientSize = controlBox.DisplayRectangle.Size;
			int lineHeight = LineHeight;
			int marginWidth = textControl.Margin.Horizontal;
			int marginHeight = textControl.Margin.Vertical;

			string[] displayLines;
			int maxWidth = 0;
			bool vScrollBarVisible;
			bool hScrollBarVisible = false;

			if (wordWrap)
			{
				// First try to wrap without a vertical scrollbar. If the
				// lines then do not fit, wrap again with room for it
				displayLines = WrapLines(clientSize.Width - marginWidth);
				vScrollBarVisible = ((clientSize.Height - marginHeight) / lineHeight) < displayLines.Length;

				if (vScrollBarVisible)
					displayLines = WrapLines(clientSize.Width - textVScrollBar.Width - marginWidth);
			}
			else
			{
				displayLines = lines;

				string longestString = lines.Aggregate(string.Empty, (max, cur) => cur.Length > max.Length ? cur : max);
				maxWidth = GetStringWidth(longestString);

				// Showing one scrollbar takes space from the other direction,
				// so it may cause the other scrollbar to be needed as well
				vScrollBarVisible = false;

				for (int i = 0; i < 2; i++)
				{
					int widthVisible = clientSize.Width - (vScrollBarVisible ? textVScrollBar.Width : 0) - marginWidth;
					int heightVisible = clientSize.Height - (hScrollBarVisible ? textHScrollBar.Height : 0) - marginHeight;

					vScrollBarVisible = (heightVisible / lineHeight) < displayLines.Length;
					hScrollBarVisible = widthVisible < maxWidth;
				}
			}

			AdjustControls(vScrollBarVisible, hScrollBarVisible);

			textControl.Lines = displayLines;

			if (vScrollBarVisible)
				AdjustScrollBar(textVScrollBar, displayLines.Length, (textControl.Height - marginHeight) / lineHeight);

			if (hScrollBarVisible)
				AdjustScrollBar(textHScrollBar, maxWidth, textControl.Width - marginWidth);

			textVScrollBar.Visible = vScrollBarVisible;
			textHScrollBar.Visible = hScrollBarVisible;
		}



		/********************************************************************/
		/// <summary>
		/// Resize the text and scrollbars to fit inside the box
		/// </summary>
		/********************************************************************/
		private void AdjustControls(bool vScrollBarVisible, bool hScrollBarVisible)
		{
			Size clientSize = controlBox.DisplayRectangle.Size;

			textControl.Width = clientSize.Width - (vScrollBarVisible ? textVScrollBar.Width : 0);
			textControl.Height = clientSize.Height - (hScrollBarVisible ? textHScrollBar.Height : 0);

			textVScrollBar.Location = new Point(textControl.Width, 0);
			textVScrollBar.Height = textControl.Height;

			textHScrollBar.Location = new Point(0, textControl.Height);
			textHScrollBar.Width = textControl.Width;
		}



		/********************************************************************/
		/// <summary>
		/// Calculate the size of the scrollbar thumb
		/// </summary>
		/********************************************************************/
		private void AdjustScrollBar(NostalgicScrollBar scrollBar, int max, int visible)
		{
			scrollBar.Maximum = Math.Max(max - 1 - 1, 0);
			scrollBar.LargeChange = Math.Max(visible - 1, 1);

			int maxValue = scrollBar.Maximum - scrollBar.LargeChange + 1;
			if (scrollBar.Value > maxValue)
				scrollBar.Value = maxValue;
		}



		/********************************************************************/
		/// <summary>
		/// Word-wrap all the lines to the width given
		/// </summary>
		/********************************************************************/
		private string[] WrapLines(int maxWidth)
		{
			List<string> result = new List<string>();

			foreach (string line in lines)
				result.AddRange(WrapLine(line, maxWidth));

			return result.ToArray();
		}



		/********************************************************************/
		/// <summary>
		/// Word-wrap a single line to the width given. Lines are broken at
		/// spaces. A single word wider than the width is kept on its own
		/// line
		/// </summary>
		/********************************************************************/
		private IEnumerable<string> WrapLine(string line, int maxWidth)
		{
			if ((line.Length == 0) || (GetStringWidth(line) <= maxWidth))
			{
				yield return line;
				yield break;
			}

			int start = 0;

			while (start < line.Length)
			{
				// Find the longest part, ending at a word boundary, that fits
				int end = start;
				int searchFrom = start;

				for (;;)
				{
					int space = line.IndexOf(' ', searchFrom);
					int wordEnd = space == -1 ? line.Length : space;

					if ((wordEnd > start) && (GetStringWidth(line.Substring(start, wordEnd - start)) > maxWidth))
						break;

					end = wordEnd;

					if (space == -1)
						break;

					searchFrom = space + 1;
				}

				if (end <= start)
				{
					// Not even the first word fits, so take it anyway
					int wordStart = start;
					while ((wordStart < line.Length) && (line[wordStart] == ' '))
						wordStart++;

					int space = line.IndexOf(' ', wordStart);
					end = space == -1 ? line.Length : space;
				}

				yield return line.Substring(start, end - start).TrimEnd();

				// Skip the spaces where the line was broken
				start = end;
				while ((start < line.Length) && (line[start] == ' '))
					start++;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Return the width of the string given, measured the same way as
		/// it is drawn
		/// </summary>
		/********************************************************************/
		private int GetStringWidth(string str)
		{
			return TextRenderer.MeasureText(str, Font, Size.Empty, MeasureFlags).Width;
		}
		#endregion
	}
}
