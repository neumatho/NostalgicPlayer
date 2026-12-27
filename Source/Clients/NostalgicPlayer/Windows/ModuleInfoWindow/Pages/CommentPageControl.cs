/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Controls;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Library.Containers;
using Polycode.NostalgicPlayer.Platform.Windows;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.ModuleInfoWindow.Pages
{
	/// <summary>
	/// 
	/// </summary>
	public partial class CommentPageControl : UserControl, IDependencyInjectionControl
	{
		private IThemeManager themeManager;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public CommentPageControl()
		{
			InitializeComponent();
		}



		/********************************************************************/
		/// <summary>
		/// Initialize control.
		///
		/// Called from ControlFactory
		/// </summary>
		/********************************************************************/
		public void InitializeControl(IThemeManager themeManager)
		{
			this.themeManager = themeManager;
		}



		/********************************************************************/
		/// <summary>
		/// Will refresh the control with new data
		/// </summary>
		/********************************************************************/
		public bool RefreshControl(bool isPlaying, ModuleInfoStatic staticInfo)
		{
			bool visible = false;

			commentText.Lines = null;

			// Check to see if there are any module loaded at the moment
			if (isPlaying)
			{
				// Add comment
				if (staticInfo.Comment?.Length > 0)
				{
					visible = true;

					// Switch font
					commentText.Font = staticInfo.CommentFont != null ? ((WindowsFont)staticInfo.CommentFont).RealFont : themeManager.CurrentTheme.StandardFonts.MonospaceFont;

					// Set text
					commentText.Lines = staticInfo.Comment;
				}
			}
			else
				commentText.Font = themeManager.CurrentTheme.StandardFonts.MonospaceFont;

			return visible;
		}
	}
}
