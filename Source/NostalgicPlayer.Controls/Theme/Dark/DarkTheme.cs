/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.Dark.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Dark
{
	/// <summary>
	/// A dark theme with neutral gray colors and a blue accent
	/// </summary>
	public class DarkTheme : ITheme, IDisposable
	{
		private StandardFonts standardFonts;

		private static readonly DarkImageColors imageColors = new DarkImageColors();
		private static readonly DarkFormColors formColors = new DarkFormColors();
		private static readonly DarkBoxColors boxColors = new DarkBoxColors();
		private static readonly DarkGroupBoxColors groupBoxColors = new DarkGroupBoxColors();
		private static readonly DarkButtonColors buttonColors = new DarkButtonColors();
		private static readonly DarkCheckBoxColors checkBoxColors = new DarkCheckBoxColors();
		private static readonly DarkRadioButtonColors radioButtonColors = new DarkRadioButtonColors();
		private static readonly DarkComboBoxColors comboBoxColors = new DarkComboBoxColors();
		private static readonly DarkListBoxColors listBoxColors = new DarkListBoxColors();
		private static readonly DarkTextBoxColors textBoxColors = new DarkTextBoxColors();
		private static readonly DarkRichTextViewColors richTextViewColors = new DarkRichTextViewColors();
		private static readonly DarkDataGridViewColors dataGridViewColors = new DarkDataGridViewColors();
		private static readonly DarkScrollBarColors scrollBarColors = new DarkScrollBarColors();
		private static readonly DarkTabColors tabColors = new DarkTabColors();
		private static readonly DarkLabelColors labelColors = new DarkLabelColors();
		private static readonly DarkSeparatorColors separatorColors = new DarkSeparatorColors();
		private static readonly DarkModuleListColors moduleListColors = new DarkModuleListColors();
		private static readonly DarkTrackBarColors trackBarColors = new DarkTrackBarColors();
		private static readonly DarkProgressBarColors progressBarColors = new DarkProgressBarColors();
		private static readonly DarkMenuStripColors menuStripColors = new DarkMenuStripColors();
		private static readonly DarkBreadcrumbColors breadcrumbColors = new DarkBreadcrumbColors();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public DarkTheme()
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
		public Guid Id => new Guid("DBBEA269-C589-43D8-B875-9132F3EF45BB");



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
		public string Name => Resources.IDS_THEME_DARK_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description for the theme
		/// </summary>
		/********************************************************************/
		public string Description => Resources.IDS_THEME_DARK_DESCRIPTION;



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
