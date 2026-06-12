using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.Extensions
{
	public static class DecimalHelper
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="d"></param>
		/// <param name="precision"></param>
		/// <returns></returns>
		public static Double ToDouble(this Decimal d, int precision)
		{
			return Convert.ToDouble(Math.Round(d, precision));
		}
	}
}
