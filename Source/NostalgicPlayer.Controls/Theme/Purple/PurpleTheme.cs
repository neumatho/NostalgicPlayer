/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.Purple.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Purple
{
	/// <summary>
	/// A simple purple themed test implementation of ITheme
	/// </summary>
	public class PurpleTheme : ITheme, IDisposable
	{
		private StandardFonts standardFonts;

		private static readonly PurpleImageColors imageColors = new PurpleImageColors();
		private static readonly PurpleFormColors formColors = new PurpleFormColors();
		private static readonly PurpleBoxColors boxColors = new PurpleBoxColors();
		private static readonly PurpleGroupBoxColors groupBoxColors = new PurpleGroupBoxColors();
		private static readonly PurpleButtonColors buttonColors = new PurpleButtonColors();
		private static readonly PurpleCheckBoxColors checkBoxColors = new PurpleCheckBoxColors();
		private static readonly PurpleRadioButtonColors radioButtonColors = new PurpleRadioButtonColors();
		private static readonly PurpleComboBoxColors comboBoxColors = new PurpleComboBoxColors();
		private static readonly PurpleListBoxColors listBoxColors = new PurpleListBoxColors();
		private static readonly PurpleTextBoxColors textBoxColors = new PurpleTextBoxColors();
		private static readonly PurpleRichTextViewColors richTextViewColors = new PurpleRichTextViewColors();
		private static readonly PurpleDataGridViewColors dataGridViewColors = new PurpleDataGridViewColors();
		private static readonly PurpleScrollBarColors scrollBarColors = new PurpleScrollBarColors();
		private static readonly PurpleTabColors tabColors = new PurpleTabColors();
		private static readonly PurpleLabelColors labelColors = new PurpleLabelColors();
		private static readonly PurpleSeparatorColors separatorColors = new PurpleSeparatorColors();
		private static readonly PurpleModuleListColors moduleListColors = new PurpleModuleListColors();
		private static readonly PurpleTrackBarColors trackBarColors = new PurpleTrackBarColors();
		private static readonly PurpleProgressBarColors progressBarColors = new PurpleProgressBarColors();
		private static readonly PurpleMenuStripColors menuStripColors = new PurpleMenuStripColors();
		private static readonly PurpleBreadcrumbColors breadcrumbColors = new PurpleBreadcrumbColors();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public PurpleTheme()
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
		public Guid Id => new Guid("A4F0D3C0-5D2E-44A2-9CF1-8A1C6D2E0B12");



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
		public string Name => Resources.IDS_THEME_PURPLE_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description for the theme
		/// </summary>
		/********************************************************************/
		public string Description => Resources.IDS_THEME_PURPLE_DESCRIPTION;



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
