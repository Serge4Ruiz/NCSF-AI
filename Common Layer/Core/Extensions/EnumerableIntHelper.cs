using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class EnumberableIntHelper
	{
		/// <summary>
		/// Returns the maximum value in a sequence of System.Int32 values or the default (0) if the sequence is empty.
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public static int MaxOrDefault(this IEnumerable<int> source)
		{
			return source.Any() ? source.Max() : 0;
		}
	}
}
