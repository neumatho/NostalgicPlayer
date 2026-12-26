/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.C64;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Libs.Emu8950;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp
{
	/// <summary>
	/// 
	/// </summary>
	internal sealed class OplEmu : C64Opl
	{
		private const uint32_t Opl_Clock = 3579545;

		private EventScheduler eventScheduler = null;

		private Opl opl = null;

		private event_clock_t accessClk = 0;

		// The sample buffer
		private c_short[] buffer;

		private c_float clockRatio;
		private c_float err = 0.0f;

		// Current position in buffer
		private c_int bufferPos = 0;

		/********************************************************************/
		/// <summary>
		/// Clock the OPL chip
		/// </summary>
		/********************************************************************/
		public void Clock()
		{
			event_clock_t cycles = eventScheduler.GetTime(EventScheduler.event_phase_t.EVENT_CLOCK_PHI1) - accessClk;
			accessClk += cycles;

			// Calculate the number of samples to produce
			//   n = cycles / sysfreq * outputfreq
			c_float c = (cycles * clockRatio) + err;
			c_float bytes = (c_int)CMath.ceil(c);
			err = bytes - c;
			c_int n = (c_int)bytes;

			CPointer<c_short> buf = new CPointer<c_short>(buffer, bufferPos);

			for (c_int i = 0; i < n; i++)
				buf[i] = opl.Opl_Calc();

			bufferPos += n;
		}



		/********************************************************************/
		/// <summary>
		/// Set execution environment and lock opl to it
		/// </summary>
		/********************************************************************/
		public void Lock(EventScheduler scheduler, uint32_t rate, uint8_t model)
		{
			opl = new Opl(Opl_Clock, rate);
			opl.Opl_SetChipType(model);

			eventScheduler = scheduler;
			err = 0.0f;
		}



		/********************************************************************/
		/// <summary>
		/// Unlock opl
		/// </summary>
		/********************************************************************/
		public void Unlock()
		{
			if (opl != null)
				opl.Opl_Delete();

			opl = null;
			eventScheduler = null;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public bool Locked()
		{
			return eventScheduler != null;
		}



		/********************************************************************/
		/// <summary>
		/// Set the sampling frequency
		/// </summary>
		/********************************************************************/
		public void Sampling(c_float systemFreq, c_float outputFreq)
		{
			// 20ms buffer
			c_int bufferSize = (c_int)CMath.ceil(20.0f * outputFreq / 1000.0f);
			buffer = new c_short[bufferSize];
			clockRatio = outputFreq / systemFreq;
		}



		/********************************************************************/
		/// <summary>
		/// Get the current position in buffer
		/// </summary>
		/********************************************************************/
		public c_int BufferPos()
		{
			return bufferPos;
		}



		/********************************************************************/
		/// <summary>
		/// Set the position in buffer
		/// </summary>
		/********************************************************************/
		public void BufferPos(c_int pos)
		{
			bufferPos = pos;
		}



		/********************************************************************/
		/// <summary>
		/// Get the buffer
		/// </summary>
		/********************************************************************/
		public c_short[] Buffer()
		{
			return buffer;
		}

		#region C64Opl implementation
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override void Write(uint_least8_t addr, uint8_t data)
		{
			Clock();

			if (addr == 0x40)
				opl.Opl_WriteIO(0, data);		// Register select
			else if (addr == 0x50)
				opl.Opl_WriteIO(1, data);		// Register write
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override uint8_t Read(uint_least8_t addr)
		{
			Clock();

			if (addr == 0x60)
				return opl.Opl_ReadIO();

			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public override void Reset()
		{
			opl.Opl_Reset();
			err = 0.0f;
		}
		#endregion
	}
}
