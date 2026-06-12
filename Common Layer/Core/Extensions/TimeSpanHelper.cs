using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.Extensions
{
	public static class TimeSpanHelper
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="timeSpan"></param>
		/// <returns></returns>
		public static Decimal GetDecimalHours(this TimeSpan timeSpan)
		{
			int totalMinutes = (int)timeSpan.TotalMinutes + 3;
			int hours = totalMinutes / 60;
			int hourFraction = (totalMinutes % 60) / 6;
			return (Decimal)hours + (Decimal)(hourFraction / 10);
		}
	}
}
