/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Controls.Theme.Interfaces
{
	/// <summary>
	/// Can import and export themes in JSON format
	/// </summary>
	public interface IThemeFileService
	{
		/// <summary>
		/// Create a theme from the given JSON. Colors missing in the JSON
		/// will use the colors from the standard theme
		/// </summary>
		ITheme Import(string json);

		/// <summary>
		/// Export the given theme to JSON
		/// </summary>
		string Export(ITheme theme);
	}
}
