/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel
{
	/// <summary>
	/// A dark gunmetal theme with blue steel colors and an icy cyan accent
	/// </summary>
	public class MidnightSteelTheme : ITheme, IDisposable
	{
		private StandardFonts standardFonts;

		private static readonly MidnightSteelImageColors imageColors = new MidnightSteelImageColors();
		private static readonly MidnightSteelFormColors formColors = new MidnightSteelFormColors();
		private static readonly MidnightSteelBoxColors boxColors = new MidnightSteelBoxColors();
		private static readonly MidnightSteelGroupBoxColors groupBoxColors = new MidnightSteelGroupBoxColors();
		private static readonly MidnightSteelButtonColors buttonColors = new MidnightSteelButtonColors();
		private static readonly MidnightSteelCheckBoxColors checkBoxColors = new MidnightSteelCheckBoxColors();
		private static readonly MidnightSteelRadioButtonColors radioButtonColors = new MidnightSteelRadioButtonColors();
		private static readonly MidnightSteelComboBoxColors comboBoxColors = new MidnightSteelComboBoxColors();
		private static readonly MidnightSteelListBoxColors listBoxColors = new MidnightSteelListBoxColors();
		private static readonly MidnightSteelTextBoxColors textBoxColors = new MidnightSteelTextBoxColors();
		private static readonly MidnightSteelRichTextViewColors richTextViewColors = new MidnightSteelRichTextViewColors();
		private static readonly MidnightSteelDataGridViewColors dataGridViewColors = new MidnightSteelDataGridViewColors();
		private static readonly MidnightSteelScrollBarColors scrollBarColors = new MidnightSteelScrollBarColors();
		private static readonly MidnightSteelTabColors tabColors = new MidnightSteelTabColors();
		private static readonly MidnightSteelLabelColors labelColors = new MidnightSteelLabelColors();
		private static readonly MidnightSteelSeparatorColors separatorColors = new MidnightSteelSeparatorColors();
		private static readonly MidnightSteelModuleListColors moduleListColors = new MidnightSteelModuleListColors();
		private static readonly MidnightSteelTrackBarColors trackBarColors = new MidnightSteelTrackBarColors();
		private static readonly MidnightSteelProgressBarColors progressBarColors = new MidnightSteelProgressBarColors();
		private static readonly MidnightSteelMenuStripColors menuStripColors = new MidnightSteelMenuStripColors();
		private static readonly MidnightSteelBreadcrumbColors breadcrumbColors = new MidnightSteelBreadcrumbColors();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public MidnightSteelTheme()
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
		public Guid Id => new Guid("B4DA605C-440F-47EF-B5B6-B4324DE2BDAC");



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
		public string Name => Resources.IDS_THEME_MIDNIGHTSTEEL_NAME;



		/********************************************************************/
		/// <summary>
		/// Returns a description for the theme
		/// </summary>
		/********************************************************************/
		public string Description => Resources.IDS_THEME_MIDNIGHTSTEEL_DESCRIPTION;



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
