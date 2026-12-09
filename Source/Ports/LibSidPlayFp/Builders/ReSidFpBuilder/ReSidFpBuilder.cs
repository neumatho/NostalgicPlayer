/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Runtime.CompilerServices;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.SidPlayFp;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Builders.ReSidFpBuilder
{
	/// <summary>
	/// ReSidFp builder class
	/// </summary>
	public class ReSidFpBuilder : SidBuilder
	{
		private class Config
		{
			public Property<c_double> Filter8580Curve;
			public Property<c_double> Filter6581Curve;
			public Property<c_double> Filter6581Range;
			public Property<c_double> DacLeak;
			public Property<c_double> Offset6581;
			public Property<c_double> DcbRes;
			public Property<SidConfig.sid_cw_t> Cws;
			public Property<SidConfig.sid_caps_t> Caps6581;
			public Property<c_int> NoiseLevel;
			public Property<bool> StrongPS;
		}

		private readonly Config config;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ReSidFpBuilder(string name) : base(name)
		{
			config = new Config();
		}



		/********************************************************************/
		/// <summary>
		/// Set 6581 filter curve
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Filter6581Curve(double filterCurve)
		{
			config.Filter6581Curve = filterCurve;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).Filter6581Curve(filterCurve);
		}



		/********************************************************************/
		/// <summary>
		/// Set 6581 filter curve
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Filter6581Range(double filterRange)
		{
			config.Filter6581Range = filterRange;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).Filter6581Range(filterRange);
		}



		/********************************************************************/
		/// <summary>
		/// Set 8580 filter curve
		/// </summary>
		/********************************************************************/
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Filter8580Curve(double filterCurve)
		{
			config.Filter8580Curve = filterCurve;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).Filter8580Curve(filterCurve);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void CombinedWaveformsStrength(SidConfig.sid_cw_t cws)
		{
			config.Cws = cws;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).CombinedWaveforms(cws);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void EnableOld6581Caps(bool enable)
		{
			Set6581Caps(enable ? SidConfig.sid_caps_t.C2200PF : SidConfig.sid_caps_t.C470PF);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void DacLeakage(c_double level)
		{
			config.DacLeak = level;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).DacLeakage(level);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Offset6581(c_double offset)
		{
			config.Offset6581 = offset;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).Offset6581(offset);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void DcbRes(c_double res)
		{
			config.DcbRes = res;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).DcbRes(res);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void Set6581Caps(SidConfig.sid_caps_t caps)
		{
			config.Caps6581 = caps;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).Set6581Caps(caps);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void SetNoiseLevel(c_int level)
		{
			config.NoiseLevel = level;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).NoiseLevel(level);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public void EnableStrongPS(bool enable)
		{
			config.StrongPS = enable;

			foreach (SidEmu e in sidObjs)
				((ReSidFpEmu)e).StrongPS(enable);
		}

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Create a new SID emulation
		/// </summary>
		/********************************************************************/
		internal override SidEmu Create()
		{
			try
			{
				ReSidFpEmu sid = new ReSidFpEmu(this);

				if (config.Filter6581Curve.Has_Value())
					sid.Filter6581Curve(config.Filter6581Curve.Value());

				if (config.Filter8580Curve.Has_Value())
					sid.Filter8580Curve(config.Filter8580Curve.Value());

				if (config.Filter6581Range.Has_Value())
					sid.Filter6581Range(config.Filter6581Range.Value());

				if (config.DacLeak.Has_Value())
					sid.DacLeakage(config.DacLeak.Value());

				if (config.Offset6581.Has_Value())
					sid.Offset6581(config.Offset6581.Value());

				if (config.DcbRes.Has_Value())
					sid.DcbRes(config.DcbRes.Value());

				if (config.Cws.Has_Value())
					sid.CombinedWaveforms(config.Cws.Value());

				if (config.Caps6581.Has_Value())
					sid.Set6581Caps(config.Caps6581.Value());

				if (config.NoiseLevel.Has_Value())
					sid.NoiseLevel(config.NoiseLevel.Value());

				if (config.StrongPS.Has_Value())
					sid.StrongPS(config.StrongPS.Value());

				return sid;
			}
			catch (Exception)
			{
				errorBuffer = string.Format(Resources.IDS_SID_ERR_CREATE_OBJECT, Name());
				return null;
			}
		}
		#endregion
	}
}
