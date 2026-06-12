using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.Extensions
{
	public static class DateTimeHelper
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="d"></param>
		/// <returns></returns>
		public static string Recency(this DateTime d)
		{
			TimeSpan laps = DateTime.UtcNow.Subtract(d);
			if ((int)laps.TotalDays > 1)
				return string.Format("{0} days ago", (int)laps.TotalDays);
			if ((int)laps.TotalDays == 1)
				return "1 day ago";
			if ((int)laps.TotalHours > 1)
				return string.Format("{0} hours ago", (int)laps.TotalHours);
			if ((int)laps.TotalHours == 1)
				return "1 hour ago";
			if ((int)laps.TotalMinutes > 1)
				return string.Format("{0} minutes ago", (int)laps.TotalMinutes);
			if ((int)laps.TotalMinutes == 1)
				return "1 minute ago";
			if ((int)laps.TotalSeconds > 1)
				return string.Format("{0} seconds ago", (int)laps.TotalSeconds);
			if ((int)laps.TotalSeconds == 1)
				return "1 second ago";
			return "0 seconds ago";
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="d"></param>
		/// <returns></returns>
		public static DateTime ToPST(this DateTime d)
		{
			try
			{
				return TimeZoneInfo.ConvertTimeFromUtc(d, TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"));
			}
			catch (TimeZoneNotFoundException)
			{
				return TimeZoneInfo.ConvertTimeFromUtc(d, TimeZoneInfo.FindSystemTimeZoneById("America/Los_Angeles"));
			}
		}

		public static string TimestampPST
		{
			get
			{
				return DateTime.UtcNow.ToPST().ToString("yyyy-MM-ddTHH:mm");
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="d"></param>
		/// <returns></returns>
		public static int WeekOfYear(this DateTime d)
		{
			if (d.Month == 12 && d.Day > 28)
				return 1;
			DateTime firstMonday = new DateTime(d.Year, 1, 4);
			while (firstMonday.DayOfWeek != DayOfWeek.Sunday)
			{
				firstMonday = firstMonday.AddDays(-1);
			}
			if (d < firstMonday)
				return 52;
			int days = d.Date.Subtract(firstMonday).Days + 1;
			return days / 7 + 1;
		}
	}
}
