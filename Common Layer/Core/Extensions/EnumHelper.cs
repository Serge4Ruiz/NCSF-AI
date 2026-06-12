using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class EnumHelper
	{
		/// <summary>
		/// Determines whether this flag based Enum contains the given flag.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="type"></param>
		/// <param name="value">The flag to check.</param>
		/// <returns></returns>
		public static bool HasFlag<T>(this Enum type, T value)
		{
			try { return (((int)(object)type & (int)(object)value) == (int)(object)value); }
			catch { return false; }
		}

		/// <summary>
		/// Determines whether this flag based Enum contains only the given flag.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="type"></param>
		/// <param name="flag">The flag to check.</param>
		/// <returns></returns>
		public static bool IsFlag<T>(this Enum type, T flag)
		{
			try { return (int)(object)type == (int)(object)flag; }
			catch { return false; }
		}

		/// <summary>
		/// Adds the given flag to this flag based Enum.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="type"></param>
		/// <param name="flag">The flag to add.</param>
		/// <returns></returns>
		public static T AddFlag<T>(this Enum type, T flag)
		{
			try { return (T)(object)(((int)(object)type | (int)(object)flag)); }
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("Could not append value from enumerated type '{0}'.", typeof(T).Name), ex);
			}
		}

		/// <summary>
		/// Removes the given flag from this flag based Enum.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="type"></param>
		/// <param name="flag">The flag to remove.</param>
		/// <returns></returns>
		public static T RemoveFlag<T>(this Enum type, T flag)
		{
			try { return (T)(object)(((int)(object)type & ~(int)(object)flag)); }
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("Could not remove value from enumerated type '{0}'.", typeof(T).Name), ex);
			}
		}
	}
}
