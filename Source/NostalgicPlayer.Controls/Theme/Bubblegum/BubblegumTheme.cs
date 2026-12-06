/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum
{
	/// <summary>
	/// A sweet pastel pink implementation of ITheme
	/// </summary>
	public class BubblegumTheme : ITheme, IDisposable
	{
		private StandardFonts standardFonts;

		private static readonly BubblegumImageColors imageColors = new BubblegumImageColors();
		private static readonly BubblegumFormColors formColors = new BubblegumFormColors();
		private static readonly BubblegumBoxColors boxColors = new BubblegumBoxColors();
		private static readonly BubblegumGroupBoxColors groupBoxColors = new BubblegumGroupBoxColors();
		private static readonly BubblegumButtonColors buttonColors = new BubblegumButtonColors();
		private static readonly BubblegumCheckBoxColors checkBoxColors = new BubblegumCheckBoxColors();
		private static readonly BubblegumRadioButtonColors radioButtonColors = new BubblegumRadioButtonColors();
		private static readonly BubblegumComboBoxColors comboBoxColors = new BubblegumComboBoxColors();
		private static readonly BubblegumListBoxColors listBoxColors = new BubblegumListBoxColors();
		private static readonly BubblegumTextBoxColors textBoxColors = new BubblegumTextBoxColors();
		private static readonly BubblegumRichTextViewColors richTextViewColors = new BubblegumRichTextViewColors();
		private static readonly BubblegumDataGridViewColors dataGridViewColors = new BubblegumDataGridViewColors();
		private static readonly BubblegumScrollBarColors scrollBarColors = new BubblegumScrollBarColors();
		private static readonly BubblegumTabColors tabColors = new BubblegumTabColors();
		private static readonly BubblegumLabelColors labelColors = new BubblegumLabelColors();
		private static readonly BubblegumSeparatorColors separatorColors = new BubblegumSeparatorColors();
		private static readonly BubblegumModuleListColors moduleListColors = new BubblegumModuleListColors();
		private static readonly BubblegumTrackBarColors trackBarColors = new BubblegumTrackBarColors();
		private static readonly BubblegumProgressBarColors progressBarColors = new BubblegumProgressBarColors();
		private static readonly BubblegumMenuStripColors menuStripColors = new BubblegumMenuStripColors();
		private static readonly BubblegumBreadcrumbColors breadcrumbColors = new BubblegumBreadcrumbColors();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public BubblegumTheme()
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
		public Guid Id => new Guid("3D11BC4A-DB74-4DC1-845F-FB95FD478077");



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
		public string Name => Resources.IDS_THEME_BUBBLEGUM_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description for the theme
		/// </summary>
		/********************************************************************/
		public string Description => Resources.IDS_THEME_BUBBLEGUM_DESCRIPTION;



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
