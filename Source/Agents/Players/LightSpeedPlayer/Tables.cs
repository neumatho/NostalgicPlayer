/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer
{
	/// <summary>
	/// Different tables needed
	/// </summary>
	internal static class Tables
	{
		/********************************************************************/
		/// <summary>
		/// Periods
		/// </summary>
		/********************************************************************/
		public static readonly ushort[] Periods =
		[
			 856,  808,  762,  720,  678,  640,  604,  570,  538,  508,  480,  453,
			 428,  404,  381,  360,  339,  320,  302,  285,  269,  254,  240,  226,
			 214,  202,  190,  180,  170,  160,  151,  143,  135,  127,  120,  113
		];



		/********************************************************************/
		/// <summary>
		/// ADPCM table
		/// </summary>
		/********************************************************************/
		public static readonly sbyte[] Adpcm =
		[
			0, 1, 2, 4, 8, 16, 32, 64,
			-128, -64, -32, -16, -8, -4, -2, -1
		];
	}
}
