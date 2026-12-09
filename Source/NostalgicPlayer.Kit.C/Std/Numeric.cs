/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Numerics;
using Polycode.NostalgicPlayer.Kit.C.Std.Iterators;

namespace Polycode.NostalgicPlayer.Kit.C.Std
{
	/// <summary>
	/// C# port of the non-member algorithms that C++ places in the
	/// ‹numeric› header (see the C++ standard, [numeric.ops]).
	///
	/// The range based algorithms operate on a half open range of elements
	/// [first, last), expressed as a pair of iterators, just like their C++
	/// counterparts. The iterators are any type implementing
	/// <see cref="Iterators.IIterator{TSelf, T}"/> (for example a
	/// CPointer‹T›, a <see cref="Iterators.forward_iterator{T}"/> or a
	/// <see cref="Iterators.reverse_iterator{T}"/>), and both must refer into
	/// the same buffer
	/// </summary>
	public static class Numeric
	{
		/********************************************************************/
		/// <summary>
		/// Returns the sum of the given initial value and every element in
		/// the range [first, last), added from the first element to the
		/// last
		/// (C++ accumulate(InputIt first, InputIt last, T init)).
		///
		/// The elements are added with the + operator of T, just as C++
		/// does. Since C# does not have the implicit arithmetic conversions
		/// of C++, the initial value must have the same type as the
		/// elements. To sum integer elements into another integer type (for
		/// example int elements into a long) on a forward_iterator range,
		/// the forward_iterator overload is used automatically. Otherwise
		/// use the overload taking an operation
		/// </summary>
		/********************************************************************/
		public static T accumulate<TIt, T>(TIt first, TIt last, T init) where TIt : IIterator<TIt, T> where T : IAdditionOperators<T, T, T>
		{
			for (; !first.Equals(last); first = first.Next())
				init = init + first.Value;

			return init;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the sum of the given initial value and every element in
		/// the range [first, last), added from the first element to the
		/// last
		/// (C++ accumulate(InputIt first, InputIt last, T init)).
		///
		/// This overload lets the initial value have another integer type
		/// than the elements, as C++ allows (for example summing int
		/// elements into a long). Each element is converted to the type of
		/// the initial value before it is added, which gives the same
		/// result as the C++ arithmetic conversions
		/// </summary>
		/********************************************************************/
		public static T accumulate<TElem, T>(forward_iterator<TElem> first, forward_iterator<TElem> last, T init) where TElem : IBinaryInteger<TElem> where T : IBinaryInteger<T>
		{
			for (; !first.Equals(last); first++)
				init = init + T.CreateTruncating(first.Value);

			return init;
		}



		/********************************************************************/
		/// <summary>
		/// Folds every element in the range [first, last) into the given
		/// initial value with the given operation, from the first element
		/// to the last, and returns the result
		/// (C++ accumulate(InputIt first, InputIt last, T init,
		/// BinaryOp op)).
		///
		/// The operation is called with the value accumulated so far as its
		/// first argument and the current element as its second, and its
		/// result becomes the new accumulated value. The accumulated value
		/// may have another type than the elements.
		///
		/// Note that the operation must have explicitly typed parameters
		/// (for example (long acc, int x) => ...) so the element type can
		/// be inferred
		/// </summary>
		/********************************************************************/
		public static T accumulate<TIt, TElem, T>(TIt first, TIt last, T init, Func<T, TElem, T> op) where TIt : IIterator<TIt, TElem>
		{
			for (; !first.Equals(last); first = first.Next())
				init = op(init, first.Value);

			return init;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the sum of the given initial value and the products of
		/// every pair of elements taken from the range [first1, last1) and
		/// the range beginning at first2 (which must be at least as long),
		/// added from the first pair to the last
		/// (C++ inner_product(InputIt1 first1, InputIt1 last1,
		/// InputIt2 first2, T init)).
		///
		/// The elements are multiplied with the * operator and added with
		/// the + operator of T, just as C++ does. The two ranges may use
		/// different iterator types, but since C# does not have the
		/// implicit arithmetic conversions of C++, both ranges and the
		/// initial value must have the same type. To use other integer
		/// types on forward_iterator ranges, the forward_iterator overload
		/// is used automatically. Otherwise use the overload taking two
		/// operations
		/// </summary>
		/********************************************************************/
		public static T inner_product<TIt1, TIt2, T>(TIt1 first1, TIt1 last1, TIt2 first2, T init) where TIt1 : IIterator<TIt1, T> where TIt2 : IIterator<TIt2, T> where T : IAdditionOperators<T, T, T>, IMultiplyOperators<T, T, T>
		{
			for (; !first1.Equals(last1); first1 = first1.Next(), first2 = first2.Next())
				init = init + (first1.Value * first2.Value);

			return init;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the sum of the given initial value and the products of
		/// every pair of elements taken from the range [first1, last1) and
		/// the range beginning at first2 (which must be at least as long),
		/// added from the first pair to the last
		/// (C++ inner_product(InputIt1 first1, InputIt1 last1,
		/// InputIt2 first2, T init)).
		///
		/// This overload lets the two ranges and the initial value have
		/// different integer types, as C++ allows (for example int elements
		/// into a long). Both elements are converted to the type of the
		/// initial value before they are multiplied, which gives the same
		/// result as the C++ arithmetic conversions as long as the C++
		/// product does not overflow (which is undefined behaviour in C++
		/// anyway)
		/// </summary>
		/********************************************************************/
		public static T inner_product<TElem1, TElem2, T>(forward_iterator<TElem1> first1, forward_iterator<TElem1> last1, forward_iterator<TElem2> first2, T init) where TElem1 : IBinaryInteger<TElem1> where TElem2 : IBinaryInteger<TElem2> where T : IBinaryInteger<T>
		{
			for (; !first1.Equals(last1); first1++, first2++)
				init = init + (T.CreateTruncating(first1.Value) * T.CreateTruncating(first2.Value));

			return init;
		}



		/********************************************************************/
		/// <summary>
		/// Combines every pair of elements taken from the range
		/// [first1, last1) and the range beginning at first2 (which must be
		/// at least as long) with op2, folds each result into the given
		/// initial value with op1, from the first pair to the last, and
		/// returns the result
		/// (C++ inner_product(InputIt1 first1, InputIt1 last1,
		/// InputIt2 first2, T init, BinaryOp1 op1, BinaryOp2 op2)).
		///
		/// op1 is called with the value accumulated so far as its first
		/// argument and the result of op2 as its second, and its result
		/// becomes the new accumulated value. The two ranges, the result of
		/// op2 and the accumulated value may all have different types.
		///
		/// Note that the operations must have explicitly typed parameters
		/// (for example (long acc, int p) => ... and (short a, byte b) => ...)
		/// so the element types can be inferred
		/// </summary>
		/********************************************************************/
		public static T inner_product<TIt1, TIt2, TElem1, TElem2, TProd, T>(TIt1 first1, TIt1 last1, TIt2 first2, T init, Func<T, TProd, T> op1, Func<TElem1, TElem2, TProd> op2) where TIt1 : IIterator<TIt1, TElem1> where TIt2 : IIterator<TIt2, TElem2>
		{
			for (; !first1.Equals(last1); first1 = first1.Next(), first2 = first2.Next())
				init = op1(init, op2(first1.Value, first2.Value));

			return init;
		}
	}
}
