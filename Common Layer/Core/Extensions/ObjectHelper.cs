using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class ObjectHelper
	{
		/// <summary>
		/// Performs the provided action if this object is not null.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="action"></param>
		public static void WhenNotNull<TSource>(this TSource source, Action<TSource> action)
			where TSource : class
		{
			if (source != null)
				action(source);
		}

		/// <summary>
		/// Returns the provided transformation if this object is not null.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <typeparam name="TResult"></typeparam>
		/// <param name="source"></param>
		/// <param name="selector"></param>
		/// <returns></returns>
		public static TResult WhenNotNull<TSource, TResult>(this TSource source, Func<TSource, TResult> selector)
			where TSource : class
			where TResult : class
		{
			return (source == null) ? null : selector(source);
		}

		/// <summary>
		/// Returns the provided transformation if this object is not null.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <typeparam name="TResult"></typeparam>
		/// <param name="source"></param>
		/// <param name="selector"></param>
		/// <returns></returns>
		public static TResult? WhenNotNullStruct<TSource, TResult>(this TSource source, Func<TSource, TResult> selector)
			where TSource : class
			where TResult : struct
		{
			return (source == null) ? null : (TResult?)selector(source);
		}

		/// <summary>
		/// Wraps this object in an IEnumerable.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <returns></returns>
		public static IEnumerable<TSource> ToEnumerable<TSource>(this TSource source)
		{
			List<TSource> list = new List<TSource>();
			list.Add(source);
			return list;
		}

		/// <summary>
		/// Converts this object to the primitive type provided.
		/// </summary>
		/// <param name="source"></param>
		/// <param name="type"></param>
		/// <returns></returns>
		public static object ConvertTo(this object source, Type type)
		{
			return Convert.ChangeType(source, Nullable.GetUnderlyingType(type) ?? type);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static long? GetLongValue(string s)
		{
			if (string.IsNullOrEmpty(s.Trim()))
				return null;
			long l = 0;
			if (long.TryParse(s, out l))
				return l;
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static int? GetIntValue(string s)
		{
			if (string.IsNullOrEmpty(s.Trim()))
				return null;
			int l = 0;
			if (int.TryParse(s, out l))
				return l;
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static short? GetShortValue(string s)
		{
			if (string.IsNullOrEmpty(s.Trim()))
				return null;
			short l = 0;
			if (short.TryParse(s, out l))
				return l;
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static Decimal? GetDecimalValue(string s)
		{
			if (string.IsNullOrEmpty(s.Trim()))
				return null;
			Decimal l = 0;
			if (Decimal.TryParse(s, out l))
				return l;
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static double? GetDoubleValue(string s)
		{
			if (string.IsNullOrEmpty(s.Trim()))
				return null;
			double l = 0;
			if (double.TryParse(s, out l))
				return l;
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static DateTime? GetDateTimeValue(string s)
		{
			if (string.IsNullOrEmpty(s.Trim()))
				return null;
			DateTime l = DateTime.MinValue;
			if (DateTime.TryParse(s, out l))
				return l;
			return null;
		}
	}
}
