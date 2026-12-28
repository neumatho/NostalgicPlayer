/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// The different FX opcodes
	/// </summary>
	internal enum FxOpcode
	{
		Stop = 0,
		VibratoLevel,
		VibratoSpeed,
		TremoloLevel,
		TremoloSpeed,
		SpecialLevel,
		SpecialSpeed,
		Delay,
		Goto
	}
}
