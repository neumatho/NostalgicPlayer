/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper
{
	/// <summary>
	/// A light cream and chili red implementation of ITheme
	/// </summary>
	public class RedChiliPepperTheme : ITheme, IDisposable
	{
		private StandardFonts standardFonts;

		private static readonly RedChiliPepperImageColors imageColors = new RedChiliPepperImageColors();
		private static readonly RedChiliPepperFormColors formColors = new RedChiliPepperFormColors();
		private static readonly RedChiliPepperBoxColors boxColors = new RedChiliPepperBoxColors();
		private static readonly RedChiliPepperGroupBoxColors groupBoxColors = new RedChiliPepperGroupBoxColors();
		private static readonly RedChiliPepperButtonColors buttonColors = new RedChiliPepperButtonColors();
		private static readonly RedChiliPepperCheckBoxColors checkBoxColors = new RedChiliPepperCheckBoxColors();
		private static readonly RedChiliPepperRadioButtonColors radioButtonColors = new RedChiliPepperRadioButtonColors();
		private static readonly RedChiliPepperComboBoxColors comboBoxColors = new RedChiliPepperComboBoxColors();
		private static readonly RedChiliPepperListBoxColors listBoxColors = new RedChiliPepperListBoxColors();
		private static readonly RedChiliPepperTextBoxColors textBoxColors = new RedChiliPepperTextBoxColors();
		private static readonly RedChiliPepperRichTextViewColors richTextViewColors = new RedChiliPepperRichTextViewColors();
		private static readonly RedChiliPepperDataGridViewColors dataGridViewColors = new RedChiliPepperDataGridViewColors();
		private static readonly RedChiliPepperScrollBarColors scrollBarColors = new RedChiliPepperScrollBarColors();
		private static readonly RedChiliPepperTabColors tabColors = new RedChiliPepperTabColors();
		private static readonly RedChiliPepperLabelColors labelColors = new RedChiliPepperLabelColors();
		private static readonly RedChiliPepperSeparatorColors separatorColors = new RedChiliPepperSeparatorColors();
		private static readonly RedChiliPepperModuleListColors moduleListColors = new RedChiliPepperModuleListColors();
		private static readonly RedChiliPepperTrackBarColors trackBarColors = new RedChiliPepperTrackBarColors();
		private static readonly RedChiliPepperProgressBarColors progressBarColors = new RedChiliPepperProgressBarColors();
		private static readonly RedChiliPepperMenuStripColors menuStripColors = new RedChiliPepperMenuStripColors();
		private static readonly RedChiliPepperBreadcrumbColors breadcrumbColors = new RedChiliPepperBreadcrumbColors();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public RedChiliPepperTheme()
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
		public Guid Id => new Guid("536519FE-C560-44D9-A138-23A97571C47C");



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
		public string Name => Resources.IDS_THEME_REDCHILIPEPPER_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description for the theme
		/// </summary>
		/********************************************************************/
		public string Description => Resources.IDS_THEME_REDCHILIPEPPER_DESCRIPTION;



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
