/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Containers;
using Polycode.NostalgicPlayer.Ports.Tests.FFmpeg.FFmpegTest;

namespace Polycode.NostalgicPlayer.Ports.Tests.FFmpeg.LibAvUtil.Test
{
	/// <summary>
	/// 
	/// </summary>
	[TestClass]
	public class Test_Rational : TestBase
	{
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Rational_()
		{
			RunTest(null);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override c_int DoTest()
		{
			AvRational a, b, r;
			c_int ret = 0;
			int64_t[] numList = [ int64_t.MinValue, int64_t.MinValue + 1, int64_t.MaxValue, int32_t.MinValue, int32_t.MaxValue, 1, 0, -1, 123456789, int32_t.MaxValue - 1, int32_t.MaxValue + 1L, uint32_t.MaxValue - 1, uint32_t.MaxValue, uint32_t.MaxValue + 1L ];

			for (a.Num = -2; a.Num <= 2; a.Num++)
			{
				for (a.Den = -2; a.Den <= 2; a.Den++)
				{
					for (b.Num = -2; b.Num <= 2; b.Num++)
					{
						for (b.Den = -2; b.Den <= 2; b.Den++)
						{
							c_int c = Rational.Av_Cmp_Q(a, b);
							c_double d = Rational.Av_Q2D(a) == Rational.Av_Q2D(b) ? 0 : (Rational.Av_Q2D(a) - Rational.Av_Q2D(b));

							if (d > 0)
								d = 1;
							else if (d < 0)
								d = -1;
							else if (CMath.isnan(d))
								d = c_int.MinValue;

							if (c != d)
							{
								Log.Av_Log(null, Log.Av_Log_Error, "%d/%d %d/%d, %d %f\n", a.Num, a.Den, b.Num, b.Den, c, d);
								ret = 1;
							}

							r = Rational.Av_Sub_Q(Rational.Av_Add_Q(b, a), b);

							if ((b.Den != 0) && (((r.Num * a.Den) != (a.Num * r.Den)) || ((r.Num == 0) != (a.Num == 0)) || ((r.Den == 0) != (a.Den == 0))))
							{
								Log.Av_Log(null, Log.Av_Log_Error, "%d/%d ", r.Num, r.Den);
								ret = 1;
							}
						}
					}
				}
			}

			// Check overflow behavior and edge cases
			AvRational[][] unit_Mul_Q =
			[
				[ new AvRational(c_int.MaxValue, 2), new AvRational(2, 1), new AvRational(c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MaxValue, 2), new AvRational(-2, 1), new AvRational(-c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MaxValue, 2), new AvRational(0, 1), new AvRational(0, 1) ],
				[ new AvRational(c_int.MinValue, 2), new AvRational(2, 1), new AvRational(-c_int.MaxValue, 1) ],	// Not INT_MIN
				[ new AvRational(c_int.MinValue, 2), new AvRational(-2, 1), new AvRational(c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MinValue, 2), new AvRational(0, 1), new AvRational(0, 1) ],
				[ new AvRational(c_int.MaxValue >> 8, 1), new AvRational(c_int.MaxValue >> 8, 1), new AvRational(c_int.MaxValue, 1) ],
				[ new AvRational(1, c_int.MaxValue >> 8), new AvRational(1, c_int.MaxValue >> 8), new AvRational(0, 1) ],
				[ new AvRational(1, 1), new AvRational(0, 0), new AvRational(0, 0) ],
				[ new AvRational(0, 1), new AvRational(0, 0), new AvRational(0, 0) ]
			];

			for (c_int i = 0; i < unit_Mul_Q.Length; i++)
			{
				for (c_int c = 0; c < 2; c++)	// Test commutativity
				{
					AvRational a1 = unit_Mul_Q[i][c != 0 ? 1 : 0];
					AvRational b1 = unit_Mul_Q[i][c != 0 ? 0 : 1];
					AvRational c1 = unit_Mul_Q[i][2];
					AvRational r1 = Rational.Av_Mul_Q(a1, b1);

					if ((r1.Num != c1.Num) || (r1.Den != c1.Den))
					{
						Log.Av_Log(null, Log.Av_Log_Error, "%d/%d * %d/%d = %d/%d, expected %d/%d\n", a1.Num, a1.Den, b1.Num, b1.Den, r1.Num, r1.Den, c1.Num, c1.Den);
						ret = 1;
					}
				}
			}

			AvRational[][] unit_Add_Q =
			[
				[ new AvRational(c_int.MaxValue, 1), new AvRational(2, 2), new AvRational(c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MaxValue, 1), new AvRational(-2, 2), new AvRational(c_int.MaxValue - 1, 1) ],
				[ new AvRational(c_int.MaxValue, 1), new AvRational(0, 2), new AvRational(c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MinValue, 1), new AvRational(2, 2), new AvRational(-c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MinValue, 1), new AvRational(-2, 2), new AvRational(-c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MinValue, 1), new AvRational(0, 2), new AvRational(-c_int.MaxValue, 1) ],
				[ new AvRational(c_int.MaxValue - 10, 1), new AvRational(20, 1), new AvRational(c_int.MaxValue, 1) ],
				[ new AvRational(2, c_int.MaxValue), new AvRational(2, c_int.MaxValue), new AvRational(4, c_int.MaxValue) ],
				[ new AvRational(1, 1), new AvRational(0, 0), new AvRational(0, 0) ],
				[ new AvRational(0, 1), new AvRational(0, 0), new AvRational(0, 0) ]
			];

			for (c_int i = 0; i < unit_Add_Q.Length; i++)
			{
				for (c_int c = 0; c < 2; c++)	// Test commutativity
				{
					AvRational a1 = unit_Add_Q[i][c != 0 ? 1 : 0];
					AvRational b1 = unit_Add_Q[i][c != 0 ? 0 : 1];
					AvRational c1 = unit_Add_Q[i][2];
					AvRational r1 = Rational.Av_Add_Q(a1, b1);

					if ((r1.Num != c1.Num) || (r1.Den != c1.Den))
					{
						Log.Av_Log(null, Log.Av_Log_Error, "%d/%d + %d/%d = %d/%d, expected %d/%d\n", a1.Num, a1.Den, b1.Num, b1.Den, r1.Num, r1.Den, c1.Num, c1.Den);
						ret = 1;
					}
				}
			}

			for (c_int i = 0; i < (c_int)Macros.FF_Array_Elems(numList); i++)
			{
				int64_t a1 = numList[i];

				for (c_int j = 0; j < (c_int)Macros.FF_Array_Elems(numList); j++)
				{
					int64_t b1 = numList[j];

					if (b1 <= 0)
						continue;

					for (c_int k = 0; k < (c_int)Macros.FF_Array_Elems(numList); k++)
					{
						int64_t c = numList[k];
						AvInteger ai;

						if (c <= 0)
							continue;

						int64_t res = Mathematics.Av_Rescale_Rnd(a1, b1, c, AvRounding.Zero);

						ai = Integer.Av_Mul_I(Integer.Av_Int2I(a1), Integer.Av_Int2I(b1));
						ai = Integer.Av_Div_I(ai, Integer.Av_Int2I(c));

						if ((Integer.Av_Cmp_I(ai, Integer.Av_Int2I(int64_t.MaxValue)) > 0) && (res == int64_t.MinValue))
							continue;

						if ((Integer.Av_Cmp_I(ai, Integer.Av_Int2I(int64_t.MinValue)) < 0) && (res == int64_t.MinValue))
							continue;

						if (Integer.Av_Cmp_I(ai, Integer.Av_Int2I(res)) == 0)
							continue;

						// Special exception for INT64_MIN, remove this in case INT64_MIN is handled without off by 1 error
						if ((Integer.Av_Cmp_I(ai, Integer.Av_Int2I(res - 1)) == 0) && (a1 == int64_t.MinValue))
							continue;

						Log.Av_Log(null, Log.Av_Log_Error, "%lld * %lld / %lld = %lld or %lld\n", a1, b1, c, res, Integer.Av_I2Int(ai));
						ret = 1;
					}
				}
			}

			for (a.Num = 1; a.Num <= 10; a.Num++)
			{
				for (a.Den = 1; a.Den <= 10; a.Den++)
				{
					if (Mathematics.Av_Gcd(a.Num, a.Den) > 1)
						continue;

					for (b.Num = 1; b.Num <= 10; b.Num++)
					{
						for (b.Den = 1; b.Den <= 10; b.Den++)
						{
							if (Mathematics.Av_Gcd(b.Num, b.Den) > 1)
								continue;

							if (Rational.Av_Cmp_Q(b, a) < 0)
								continue;

							for (c_int start = 0; start < 10; start++)
							{
								c_int acc = start;

								for (c_int i = 0; i < 100; i++)
								{
									c_int exact = (c_int)(start + Mathematics.Av_Rescale_Q(i + 1, b, a));
									acc = (c_int)Mathematics.Av_Add_Stable(a, acc, b, 1);

									if (Common.FFAbs(acc - exact) > 2)
									{
										Log.Av_Log(null, Log.Av_Log_Error, "%d/%d %d/%d, %d %d\n", a.Num, a.Den, b.Num, b.Den, acc, exact);

										return 1;
									}
								}
							}
						}
					}
				}
			}

			for (int64_t den = 1; den <= c_int.MaxValue; den *= 3)
			{
				a.Den = (c_int)den;

				for (a.Num = -1; a.Num < (1 << 27); a.Num += 1 + (a.Num / 100))
				{
					if (Check_Q2IntFloat(a) != 0)
						return 1;
				}
			}

			AvRational[] q2IntFloat_List =
			[
				new AvRational(c_int.MinValue, 1), new AvRational(1, c_int.MinValue), new AvRational(c_int.MinValue, c_int.MinValue), new AvRational(c_int.MinValue, -1), new AvRational(-1, c_int.MinValue),
				new AvRational(c_int.MaxValue, c_int.MinValue), new AvRational(c_int.MinValue, c_int.MaxValue), new AvRational(-3, -7), new AvRational(3, -7),
				new AvRational(1, 0), new AvRational(-1, 0), new AvRational(c_int.MinValue, 0), new AvRational(0, 0), new AvRational(0, 1), new AvRational(0, c_int.MinValue)
			];

			for (c_int i = 0; i < q2IntFloat_List.Length; i++)
				ret |= Check_Q2IntFloat(q2IntFloat_List[i]);

			return ret;
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private c_int Check_Q2IntFloat(AvRational q)
		{
			c_float f = IntFloat.Av_Int2Float(Rational.Av_Q2IntFloat(q));
			c_float f2 = (c_float)Rational.Av_Q2D(q);
			c_int fail;

			if (CMath.isnan(f) || CMath.isnan(f2))
				fail = !CMath.isnan(f) || !CMath.isnan(f2) ? 1 : 0;
			else if (CMath.isinf(f) || CMath.isinf(f2))
				fail = f != f2 ? 1 : 0;
			else
				fail = CMath.fabs(f - f2) > (CMath.fabs(f) / 5000000) ? 1 : 0;

			if (fail != 0)
				Log.Av_Log(null, Log.Av_Log_Error, "%d/%d %f %f\n", q.Num, q.Den, f, f2);

			return fail;
		}
		#endregion
	}
}
