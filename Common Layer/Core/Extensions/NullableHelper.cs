using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class NullableUtils
	{
		/// <summary>
		/// Returns true if the bool? has a value and it is true.
		/// </summary>
		/// <param name="nullableBool"></param>
		/// <returns></returns>
		public static bool IsTrue(this bool? nullableBool)
		{
			return nullableBool.HasValue && nullableBool.Value == true;
		}

		/// <summary>
		/// Returns true if the bool? has a value and it is false.
		/// </summary>
		/// <param name="nullableBool"></param>
		/// <returns></returns>
		public static bool IsFalse(this bool? nullableBool)
		{
			return nullableBool.HasValue && nullableBool.Value == false;
		}

		/// <summary>
		/// Returns true if the bool? doesn't have a value or that value is false.
		/// </summary>
		/// <param name="nullableBool"></param>
		/// <returns></returns>
		public static bool IsNullOrFalse(this bool? nullableBool)
		{
			return !nullableBool.HasValue || nullableBool.Value == false;
		}

		/// <summary>
		/// Returns true if the int? has a value and is equal to the provided value.
		/// </summary>
		/// <param name="nullableInt"></param>
		/// <param name="value"></param>
		/// <returns></returns>
		public static bool Is(this int? nullableInt, int value)
		{
			return nullableInt.HasValue && nullableInt.Value == value;
		}

		/// <summary>
		/// Returns true if the int? is null or its value is equal to the provided value.
		/// </summary>
		/// <param name="nullableInt"></param>
		/// <param name="value"></param>
		/// <returns></returns>
		public static bool IsNullOr(this int? nullableInt, int value)
		{
			return !nullableInt.HasValue || nullableInt.Value == value;
		}

		/// <summary>
		/// Returns the value or '0' if null.
		/// </summary>
		/// <param name="nullableInt"></param>
		/// <returns></returns>
		public static int GetValueOrDefault(this int? nullableInt)
		{
			return GetValueOrDefault(0);
		}

		/// <summary>
		/// Return the value or the given default value if null.
		/// </summary>
		/// <param name="nullableInt"></param>
		/// <param name="defaultValue"></param>
		/// <returns></returns>
		public static int GetValueOrDefault(this int? nullableInt, int defaultValue)
		{
			return nullableInt.HasValue ? nullableInt.Value : defaultValue;
		}

		/// <summary>
		/// Returns true if the long? has a value and is equal to the provided value.
		/// </summary>
		/// <param name="nullableLong"></param>
		/// <param name="value"></param>
		/// <returns></returns>
		public static bool Is(this long? nullableLong, int value)
		{
			return nullableLong.HasValue && nullableLong.Value == value;
		}

		/// <summary>
		/// Returns true if the long? is null or its value is equal to the provided value.
		/// </summary>
		/// <param name="nullableLong"></param>
		/// <param name="value"></param>
		/// <returns></returns>
		public static bool IsNullOr(this long? nullableLong, long value)
		{
			return !nullableLong.HasValue || nullableLong.Value == value;
		}

		/// <summary>
		/// Returns the value or '0' if null.
		/// </summary>
		/// <param name="nullableLong"></param>
		/// <returns></returns>
		public static long GetValueOrDefault(this long? nullableLong)
		{
			return GetValueOrDefault(0);
		}

		/// <summary>
		/// Return the value or the given default value if null.
		/// </summary>
		/// <param name="nullableLong"></param>
		/// <param name="defaultValue"></param>
		/// <returns></returns>
		public static long GetValueOrDefault(this long? nullableLong, long defaultValue)
		{
			return nullableLong.HasValue ? nullableLong.Value : defaultValue;
		}

		/// <summary>
		/// Returns the value or 'new DateTime()' if null.
		/// </summary>
		/// <param name="nullableDateTime"></param>
		/// <returns></returns>
		public static DateTime GetValueOrDefault(this DateTime? nullableDateTime)
		{
			return GetValueOrDefault(new DateTime());
		}

		/// <summary>
		/// Return the value or the given default value if null.
		/// </summary>
		/// <param name="nullableDateTime"></param>
		/// <param name="defaultValue"></param>
		/// <returns></returns>
		public static DateTime GetValueOrDefault(this DateTime? nullableDateTime, DateTime defaultValue)
		{
			return nullableDateTime.HasValue ? nullableDateTime.Value : defaultValue;
		}
	}
}
