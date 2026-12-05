/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Interfaces
{
	/// <summary>
	/// Different themes implement this interface
	/// </summary>
	public interface ITheme
	{
		/// <summary>
		/// Returns a unique ID for the theme
		/// </summary>
		Guid Id { get; }

		/// <summary>
		/// Indicate if this theme is internal or external
		/// </summary>
		bool IsInternal { get; }

		/// <summary>
		/// Returns the name for the theme
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Returns a description for the theme
		/// </summary>
		string Description { get; }

		/// <summary>
		/// Return a collection of standard fonts
		/// </summary>
		IFonts StandardFonts { get; }

		/// <summary>
		/// Return a collection of colors used by images
		/// </summary>
		internal IImageColors ImageColors { get; }

		/// <summary>
		/// Return a collection of colors used by forms
		/// </summary>
		IFormColors FormColors { get; }

		/// <summary>
		/// Return a collection of colors used by box
		/// </summary>
		IBoxColors BoxColors { get; }

		/// <summary>
		/// Return a collection of colors used by group box
		/// </summary>
		IGroupBoxColors GroupBoxColors { get; }

		/// <summary>
		/// Return a collection of colors used by buttons
		/// </summary>
		IButtonColors ButtonColors { get; }

		/// <summary>
		/// Return a collection of colors used by check boxes
		/// </summary>
		ICheckBoxColors CheckBoxColors { get; }

		/// <summary>
		/// Return a collection of colors used by radio buttons
		/// </summary>
		IRadioButtonColors RadioButtonColors { get; }

		/// <summary>
		/// Return a collection of colors used by combo boxes
		/// </summary>
		IComboBoxColors ComboBoxColors { get; }

		/// <summary>
		/// Return a collection of colors used by list boxes
		/// </summary>
		IListBoxColors ListBoxColors { get; }

		/// <summary>
		/// Return a collection of colors used by text boxes
		/// </summary>
		ITextBoxColors TextBoxColors { get; }

		/// <summary>
		/// Return a collection of colors used by RichText views
		/// </summary>
		IRichTextViewColors RichTextViewColors { get; }

		/// <summary>
		/// Return a collection of colors used by DataGridView
		/// </summary>
		IDataGridViewColors DataGridViewColors { get; }

		/// <summary>
		/// Return a collection of colors used by scroll bars
		/// </summary>
		IScrollBarColors ScrollBarColors { get; }

		/// <summary>
		/// Return a collection of colors used by tab controls
		/// </summary>
		ITabColors TabColors { get; }

		/// <summary>
		/// Return a collection of colors used by label controls
		/// </summary>
		ILabelColors LabelColors { get; }

		/// <summary>
		/// Return a collection of colors used by separator controls
		/// </summary>
		ISeparatorColors SeparatorColors { get; }

		/// <summary>
		/// Return a collection of colors used by module list control
		/// </summary>
		IModuleListColors ModuleListColors { get; }

		/// <summary>
		/// Return a collection of colors used by track bars
		/// </summary>
		ITrackBarColors TrackBarColors { get; }

		/// <summary>
		/// Return a collection of colors used by progress bars
		/// </summary>
		IProgressBarColors ProgressBarColors { get; }

		/// <summary>
		/// Return a collection of colors used by menu strips
		/// </summary>
		IMenuStripColors MenuStripColors { get; }

		/// <summary>
		/// Return a collection of colors used by breadcrumb controls
		/// </summary>
		IBreadcrumbColors BreadcrumbColors { get; }
	}
}
