/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Controls.Forms;
using Polycode.NostalgicPlayer.Controls.Images;
using Polycode.NostalgicPlayer.Controls.Theme;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using SimpleInjector;

namespace Polycode.NostalgicPlayer.Controls.Composition
{
	/// <summary>
	/// Register all classes/interfaces into the dependency injection container
	/// </summary>
	public static class CompositionRoot
	{
		/********************************************************************/
		/// <summary>
		/// Register all client specific classes into the container
		/// </summary>
		/********************************************************************/
		public static void RegisterControls(this Container container)
		{
			container.RegisterSingleton<IThemeManager, ThemeManager>();
			container.RegisterSingleton<IThemeFileService, ThemeFileService>();
			container.RegisterSingleton<INostalgicImageBank, NostalgicImageBank>();

			container.RegisterSingleton<IFormCreatorService, FormCreatorService>();
			container.RegisterSingleton<IControlCreatorService, ControlCreatorService>();
			container.RegisterSingleton<IControlInitializerService, ControlInitializerService>();
		}
	}
}
