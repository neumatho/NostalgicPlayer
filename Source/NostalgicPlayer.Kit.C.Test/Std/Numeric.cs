/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Polycode.NostalgicPlayer.Kit.C.Std;
using Polycode.NostalgicPlayer.Kit.C.Std.Iterators;

namespace Polycode.NostalgicPlayer.Kit.C.Test.Std
{
	/// <summary>
	///
	/// </summary>
	[TestClass]
	public class Numeric_ : TestStdBase
	{
		/********************************************************************/
		/// <summary>
		/// accumulate must return the initial value plus the sum of all
		/// the elements
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Accumulate_Sums_Elements()
		{
			CPointer<int> data = new int[] { 1, 2, 3, 4, 5 };
			forward_iterator<int> begin = new forward_iterator<int>(data);
			forward_iterator<int> end = new forward_iterator<int>(data.End());

			Assert.AreEqual(15, Numeric.accumulate(begin, end, 0));
			Assert.AreEqual(115, Numeric.accumulate(begin, end, 100));
		}



		/********************************************************************/
		/// <summary>
		/// accumulate on an empty range must return the initial value
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Accumulate_Empty_Range_Returns_Init()
		{
			CPointer<int> data = new int[] { 1, 2, 3 };
			forward_iterator<int> first = new forward_iterator<int>(data);

			Assert.AreEqual(42, Numeric.accumulate(first, first, 42));
			Assert.AreEqual(42, Numeric.accumulate(first, first, 42, (int acc, int x) => acc * x));
		}



		/********************************************************************/
		/// <summary>
		/// accumulate must work on a sub range and on the [begin(), end())
		/// range of a vector
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Accumulate_On_Sub_Range_And_Vector()
		{
			CPointer<double> data = new double[] { 0.5, 1.5, 2.5, 3.5 };
			forward_iterator<double> begin = new forward_iterator<double>(data);

			Assert.AreEqual(4.0, Numeric.accumulate(begin + 1, begin + 3, 0.0));

			vector<int> v = new vector<int>([ 10, 20, 30, 40 ]);

			Assert.AreEqual(100, Numeric.accumulate(v.begin(), v.end(), 0));
		}



		/********************************************************************/
		/// <summary>
		/// accumulate must be able to sum integer elements into a wider
		/// integer type without overflowing, like C++ does
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Accumulate_Into_Wider_Integer()
		{
			vector<int> v = new vector<int>([ int.MaxValue, int.MaxValue, -3 ]);

			Assert.AreEqual((2L * int.MaxValue) - 3, Numeric.accumulate(v.begin(), v.end(), 0L));

			vector<uint8_t> b = new vector<uint8_t>([ 200, 100 ]);

			Assert.AreEqual(310, Numeric.accumulate(b.begin(), b.end(), 10));
		}



		/********************************************************************/
		/// <summary>
		/// accumulate with an operation must call it with the accumulated
		/// value first and the elements from first to last
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Accumulate_With_Op_Folds_Left_In_Order()
		{
			CPointer<int> data = new int[] { 1, 2, 3, 4 };
			forward_iterator<int> begin = new forward_iterator<int>(data);
			forward_iterator<int> end = new forward_iterator<int>(data.End());

			Assert.AreEqual(24, Numeric.accumulate(begin, end, 1, (int acc, int x) => acc * x));

			// Subtraction is not commutative, so this shows the order: ((((100 - 1) - 2) - 3) - 4)
			Assert.AreEqual(90, Numeric.accumulate(begin, end, 100, (int acc, int x) => acc - x));

			List<int> order = new List<int>();
			Numeric.accumulate(begin, end, 0, (int acc, int x) => { order.Add(x); return acc; });

			CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, order);
		}



		/********************************************************************/
		/// <summary>
		/// accumulate with an operation may use another type for the
		/// accumulated value than the elements
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Accumulate_With_Op_Different_Result_Type()
		{
			CPointer<int> data = new int[] { int.MaxValue, int.MaxValue, 2 };
			forward_iterator<int> begin = new forward_iterator<int>(data);
			forward_iterator<int> end = new forward_iterator<int>(data.End());

			Assert.AreEqual((2L * int.MaxValue) + 2, Numeric.accumulate(begin, end, 0L, (long acc, int x) => acc + x));

			CPointer<string> words = new string[] { "a", "b", "c" };
			forward_iterator<string> wBegin = new forward_iterator<string>(words);
			forward_iterator<string> wEnd = new forward_iterator<string>(words.End());

			Assert.AreEqual(3, Numeric.accumulate(wBegin, wEnd, 0, (int acc, string s) => acc + s.Length));
		}



		/********************************************************************/
		/// <summary>
		/// accumulate must work with reverse iterators
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Accumulate_Reverse_Iterator()
		{
			CPointer<int> data = new int[] { 1, 2, 3 };
			reverse_iterator<int> rBegin = new reverse_iterator<int>(new forward_iterator<int>(data.End()));
			reverse_iterator<int> rEnd = new reverse_iterator<int>(new forward_iterator<int>(data));

			// Builds the number 321 from the digits taken in reverse order
			Assert.AreEqual(321, Numeric.accumulate(rBegin, rEnd, 0, (int acc, int x) => (acc * 10) + x));
		}



		/********************************************************************/
		/// <summary>
		/// inner_product must return the initial value plus the sum of the
		/// products of the element pairs
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Inner_Product_Sums_Products()
		{
			CPointer<int> a = new int[] { 1, 2, 3 };
			CPointer<int> b = new int[] { 4, 5, 6 };
			forward_iterator<int> aBegin = new forward_iterator<int>(a);
			forward_iterator<int> aEnd = new forward_iterator<int>(a.End());
			forward_iterator<int> bBegin = new forward_iterator<int>(b);

			Assert.AreEqual(32, Numeric.inner_product(aBegin, aEnd, bBegin, 0));
			Assert.AreEqual(132, Numeric.inner_product(aBegin, aEnd, bBegin, 100));
		}



		/********************************************************************/
		/// <summary>
		/// inner_product on an empty range must return the initial value
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Inner_Product_Empty_Range_Returns_Init()
		{
			CPointer<int> a = new int[] { 1, 2, 3 };
			forward_iterator<int> first = new forward_iterator<int>(a);

			Assert.AreEqual(7, Numeric.inner_product(first, first, first, 7));
			Assert.AreEqual(7, Numeric.inner_product(first, first, first, 7, (int acc, int p) => acc * p, (int x, int y) => x - y));
		}



		/********************************************************************/
		/// <summary>
		/// inner_product must only read as many elements from the second
		/// range as the first range holds, and may mix iterator types
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Inner_Product_Longer_Second_Range_And_Mixed_Iterators()
		{
			vector<double> v = new vector<double>([ 0.5, 1.5 ]);
			CPointer<double> b = new double[] { 2.0, 4.0, 1000.0 };

			Assert.AreEqual(7.0, Numeric.inner_product(v.begin(), v.end(), b, 0.0));

			// Pairs the range with itself reversed: (1 * 3) + (2 * 2) + (3 * 1)
			CPointer<int> c = new int[] { 1, 2, 3 };
			forward_iterator<int> cBegin = new forward_iterator<int>(c);
			forward_iterator<int> cEnd = new forward_iterator<int>(c.End());
			reverse_iterator<int> rBegin = new reverse_iterator<int>(cEnd);

			Assert.AreEqual(10, Numeric.inner_product(cBegin, cEnd, rBegin, 0));
		}



		/********************************************************************/
		/// <summary>
		/// inner_product must be able to sum the products of integer
		/// elements into a wider integer type without overflowing, like C++
		/// does
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Inner_Product_Into_Wider_Integer()
		{
			vector<int> samples = new vector<int>([ 32767, -32768, 32767 ]);
			vector<int> gains = new vector<int>([ 65536, 65536, 32768 ]);

			Assert.AreEqual((32767L * 65536) - (32768L * 65536) + (32767L * 32768), Numeric.inner_product(samples.begin(), samples.end(), gains.begin(), 0L));

			vector<int> big = new vector<int>([ int.MaxValue, int.MaxValue ]);
			vector<int> ones = new vector<int>([ 1, 1 ]);

			Assert.AreEqual(2L * int.MaxValue, Numeric.inner_product(big.begin(), big.end(), ones.begin(), 0L));
		}



		/********************************************************************/
		/// <summary>
		/// inner_product with operations must combine each pair with op2
		/// and fold the results with op1 from the first pair to the last
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Inner_Product_With_Ops_Folds_Left_In_Order()
		{
			CPointer<int> a = new int[] { 1, 2, 3, 4 };
			CPointer<int> b = new int[] { 1, 0, 3, 5 };
			forward_iterator<int> aBegin = new forward_iterator<int>(a);
			forward_iterator<int> aEnd = new forward_iterator<int>(a.End());
			forward_iterator<int> bBegin = new forward_iterator<int>(b);

			// Counts the pairs that are equal
			Assert.AreEqual(2, Numeric.inner_product(aBegin, aEnd, bBegin, 0, (int acc, bool eq) => acc + (eq ? 1 : 0), (int x, int y) => x == y));

			List<(int, int)> order = new List<(int, int)>();
			Numeric.inner_product(aBegin, aEnd, bBegin, 0, (int acc, int p) => acc, (int x, int y) => { order.Add((x, y)); return 0; });

			CollectionAssert.AreEqual(new[] { (1, 1), (2, 0), (3, 3), (4, 5) }, order);

			// Subtraction is not commutative, so this shows the order: (((100 - 0) - 2) - 0) - (-1)
			Assert.AreEqual(99, Numeric.inner_product(aBegin, aEnd, bBegin, 100, (int acc, int p) => acc - p, (int x, int y) => x - y));
		}



		/********************************************************************/
		/// <summary>
		/// inner_product with operations may use different types for the
		/// two ranges, the products and the accumulated value
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Inner_Product_With_Ops_Different_Types()
		{
			CPointer<int> counts = new int[] { int.MaxValue, 2 };
			CPointer<string> words = new string[] { "ab", "cde" };
			forward_iterator<int> cBegin = new forward_iterator<int>(counts);
			forward_iterator<int> cEnd = new forward_iterator<int>(counts.End());
			forward_iterator<string> wBegin = new forward_iterator<string>(words);

			Assert.AreEqual((2L * int.MaxValue) + 6, Numeric.inner_product(cBegin, cEnd, wBegin, 0L, (long acc, long p) => acc + p, (int n, string s) => (long)n * s.Length));
		}
	}
}
