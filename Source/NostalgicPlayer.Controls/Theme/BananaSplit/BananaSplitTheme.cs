/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.BananaSplit.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.BananaSplit
{
	/// <summary>
	/// A sweet banana, vanilla, strawberry and chocolate implementation of ITheme
	/// </summary>
	public class BananaSplitTheme : ITheme, IDisposable
	{
		private StandardFonts standardFonts;

		private static readonly BananaSplitImageColors imageColors = new BananaSplitImageColors();
		private static readonly BananaSplitFormColors formColors = new BananaSplitFormColors();
		private static readonly BananaSplitBoxColors boxColors = new BananaSplitBoxColors();
		private static readonly BananaSplitGroupBoxColors groupBoxColors = new BananaSplitGroupBoxColors();
		private static readonly BananaSplitButtonColors buttonColors = new BananaSplitButtonColors();
		private static readonly BananaSplitCheckBoxColors checkBoxColors = new BananaSplitCheckBoxColors();
		private static readonly BananaSplitRadioButtonColors radioButtonColors = new BananaSplitRadioButtonColors();
		private static readonly BananaSplitComboBoxColors comboBoxColors = new BananaSplitComboBoxColors();
		private static readonly BananaSplitListBoxColors listBoxColors = new BananaSplitListBoxColors();
		private static readonly BananaSplitTextBoxColors textBoxColors = new BananaSplitTextBoxColors();
		private static readonly BananaSplitRichTextViewColors richTextViewColors = new BananaSplitRichTextViewColors();
		private static readonly BananaSplitDataGridViewColors dataGridViewColors = new BananaSplitDataGridViewColors();
		private static readonly BananaSplitScrollBarColors scrollBarColors = new BananaSplitScrollBarColors();
		private static readonly BananaSplitTabColors tabColors = new BananaSplitTabColors();
		private static readonly BananaSplitLabelColors labelColors = new BananaSplitLabelColors();
		private static readonly BananaSplitSeparatorColors separatorColors = new BananaSplitSeparatorColors();
		private static readonly BananaSplitModuleListColors moduleListColors = new BananaSplitModuleListColors();
		private static readonly BananaSplitTrackBarColors trackBarColors = new BananaSplitTrackBarColors();
		private static readonly BananaSplitProgressBarColors progressBarColors = new BananaSplitProgressBarColors();
		private static readonly BananaSplitMenuStripColors menuStripColors = new BananaSplitMenuStripColors();
		private static readonly BananaSplitBreadcrumbColors breadcrumbColors = new BananaSplitBreadcrumbColors();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public BananaSplitTheme()
		{
			standardFonts = new StandardFonts();
		}



		/********************************************************************/
		/// <summary>
		/// Cleanup
		/// </summary>
		/********************************************************************/
		public void Dispose()
		{
			standardFonts.Dispose();
			standardFonts = null;
		}



		/********************************************************************/
		/// <summary>
		/// Returns a unique ID for the theme
		/// </summary>
		/********************************************************************/
		public Guid Id => new Guid("DC3B6B7B-879A-4FA4-9FEA-A2E6BA67999A");



		/********************************************************************/
		/// <summary>
		/// Indicate if this theme is internal or external
		/// </summary>
		/********************************************************************/
		public bool IsInternal => true;



		/********************************************************************/
		/// <summary>
		/// Returns the name for the theme
		/// </summary>
		/********************************************************************/
		public string Name => Resources.IDS_THEME_BANANASPLIT_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description for the theme
		/// </summary>
		/********************************************************************/
		public string Description => Resources.IDS_THEME_BANANASPLIT_DESCRIPTION;



		/********************************************************************/
		/// <summary>
		/// Return a collection of standard fonts
		/// </summary>
		/********************************************************************/
		public IFonts StandardFonts => standardFonts;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by images
		/// </summary>
		/********************************************************************/
		public IImageColors ImageColors => imageColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by forms
		/// </summary>
		/********************************************************************/
		public IFormColors FormColors => formColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by boxes
		/// </summary>
		/********************************************************************/
		public IBoxColors BoxColors => boxColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by group boxes
		/// </summary>
		/********************************************************************/
		public IGroupBoxColors GroupBoxColors => groupBoxColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by buttons
		/// </summary>
		/********************************************************************/
		public IButtonColors ButtonColors => buttonColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by check boxes
		/// </summary>
		/********************************************************************/
		public ICheckBoxColors CheckBoxColors => checkBoxColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by radio buttons
		/// </summary>
		/********************************************************************/
		public IRadioButtonColors RadioButtonColors => radioButtonColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by combo boxes
		/// </summary>
		/********************************************************************/
		public IComboBoxColors ComboBoxColors => comboBoxColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by list boxes
		/// </summary>
		/********************************************************************/
		public IListBoxColors ListBoxColors => listBoxColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by text boxes
		/// </summary>
		/********************************************************************/
		public ITextBoxColors TextBoxColors => textBoxColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by RichText views
		/// </summary>
		/********************************************************************/
		public IRichTextViewColors RichTextViewColors => richTextViewColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by DataGridView
		/// </summary>
		/********************************************************************/
		public IDataGridViewColors DataGridViewColors => dataGridViewColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by scroll bars
		/// </summary>
		/********************************************************************/
		public IScrollBarColors ScrollBarColors => scrollBarColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by tab controls
		/// </summary>
		/********************************************************************/
		public ITabColors TabColors => tabColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by label controls
		/// </summary>
		/********************************************************************/
		public ILabelColors LabelColors => labelColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by separator controls
		/// </summary>
		/********************************************************************/
		public ISeparatorColors SeparatorColors => separatorColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by module list control
		/// </summary>
		/********************************************************************/
		public IModuleListColors ModuleListColors => moduleListColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by track bars
		/// </summary>
		/********************************************************************/
		public ITrackBarColors TrackBarColors => trackBarColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by progress bars
		/// </summary>
		/********************************************************************/
		public IProgressBarColors ProgressBarColors => progressBarColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by menu strips
		/// </summary>
		/********************************************************************/
		public IMenuStripColors MenuStripColors => menuStripColors;



		/********************************************************************/
		/// <summary>
		/// Return a collection of colors used by breadcrumb controls
		/// </summary>
		/********************************************************************/
		public IBreadcrumbColors BreadcrumbColors => breadcrumbColors;
	}
}
