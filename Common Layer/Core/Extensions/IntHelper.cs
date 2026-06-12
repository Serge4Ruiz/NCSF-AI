using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class IntHelper
	{
		/// <summary>
		/// Returns an IEnumerable of int values ranging from this number to the range end provided.
		/// </summary>
		/// <param name="source"></param>
		/// <param name="rangeEnd">The final value in the range of int values.</param>
		/// <returns></returns>
		public static IEnumerable<int> To(this int source, int rangeEnd)
		{
			List<int> range = new List<int>();
			if (rangeEnd >= source)
				for (int i = source; i <= rangeEnd; i++)
					range.Add(i);
			else
				for (int i = source; i >= rangeEnd; i--)
					range.Add(i);
			return range;
		}
	}
}
