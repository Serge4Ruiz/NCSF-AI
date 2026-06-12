using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class ExceptionHelper
	{
		/// <summary>
		/// Returns the message and the stack trace for this exception and all of its inner exceptions.
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public static string UnpackToString(this Exception source)
		{
			return source.UnpackToString(false);
		}

		/// <summary>
		/// Returns the message and, if excludeStackTraces is set to true, the stack trace for this exception and all of 
		/// its inner exceptions.
		/// </summary>
		/// <param name="source"></param>
		/// <param name="excludeStackTraces">Determines whether the stack traces should be included in the output.</param>
		/// <returns></returns>
		public static string UnpackToString(this Exception source, bool excludeStackTraces)
		{
			IEnumerable<Exception> exceptions = source.ToEnumerable().IncludeRelatives(exception => exception.InnerException);
			StringBuilder sb = new StringBuilder();
			foreach (Exception exception in exceptions.Reverse())
			{
				sb.Append(exception.Message + Environment.NewLine);
				if (!excludeStackTraces)
					sb.Append(exception.StackTrace + Environment.NewLine);
			}
			return sb.ToString();
		}
	}
}
