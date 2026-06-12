using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Data.Model.Banquets
{
	public partial class Banquet
	{
		public DateTime EventDate
		{
			get
			{
				if (BanquetDate > DateTime.MinValue)
					return BanquetDate;
				if (BanquetDateTime != null)
					return Convert.ToDateTime(BanquetDateTime);
				return DateTime.MinValue;
			}
		}

		public string Address
		{
			get
			{
				return $"{AddrStreet} - {AddrCity}, {AddrState} {AddrZipCode}";
			}
		}

		public string RSVPTimestamp
		{
			get
			{
				if (RSVPBy.HasValue)
					return RSVPBy.Value.ToString("MM/dd/yyyy HH:mm");
				return "";
			}
		}

		public int CountStudents
		{
			get { return RollCall.Count(g => g.IsStudent); }
		}

		public int CountAdvisors
		{
			get { return RollCall.Count(g => g.IsAdvisor); }
		}

		public int CountTrustees
		{
			get { return RollCall.Count(g => g.IsTrustee); }
		}

		public int CountOther
		{
			get { return RollCall.Count(g => !g.IsStudent && !g.IsAdvisor && !g.IsTrustee); }
		}

		public int CountGuests
		{
			get { return RollCall.Sum(g => g.Guests.Count); }
		}

		public int CountTotal
		{
			get { return RollCall.Count() + CountGuests; }
		}

		public int CountRSVP
		{
			get { return RollCall.Count(g => g.RSVP) + RollCall.Where(g => g.RSVP).Sum(g => g.Guests.Count()); }
		}

		public int CountAttending
		{
			get { return RollCall.Count(g => g.Attending) + RollCall.Where(g => g.Attending).Sum(g => g.Guests.Count()); }
		}

		public string ValidationIssues
		{
			get
			{
				var issues = new List<string>();
				if (BanquetDateTime.IsNullOrEmpty())
					issues.Add("The Date/Time of the Banquet is missing");
				if (BanquetAreaName.IsNullOrEmpty())
					issues.Add("The Area of the Banquet is missing");
				if (Venue.IsNullOrEmpty())
					issues.Add("The Venue of the Banquet is missing");
				if (AddrStreet.IsNullOrEmpty())
					issues.Add("The Address of the Venue of the Banquet is missing");
				if (AddrCity.IsNullOrEmpty())
					issues.Add("The City of the Venue of the Banquet is missing");
				if (AddrZipCode.IsNullOrEmpty())
					issues.Add("The Zip Code of the Venue of the Banquet is missing");
				if (RSVPDate.IsNullOrEmpty())
					issues.Add("The RSVP Date of the Banquet is missing");
				if (issues.Any())
					return string.Join("|", issues);
				return null;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public Dictionary<string, int> MealsCount()
		{
			Dictionary<string, int> counts = new Dictionary<string, int>();
			if (MealChoices != null)
			{
				foreach (string meal in MealChoices.Split(','))
				{
					counts.Add(meal, 0);
				}
				foreach (var member in RollCall)
				{
					if (member.Preference != null)
					{
						if (counts.ContainsKey(member.Preference))
							counts[member.Preference]++;
					}
					foreach (var guest in member.Guests)
					{
						if (guest.MealChoice != null)
						{
							if (counts.ContainsKey(guest.MealChoice))
								counts[guest.MealChoice]++;
						}
					}
				}
			}
			return counts;
		}

		public string MealStatus
		{
			get
			{
				string status = "";
				var counts = MealsCount();
				List<string> mealsCount = new List<string>();
				foreach (string choice in counts.Keys)
				{
					int count = counts[choice];
					if (count == 0)
						mealsCount.Add("no " + choice);
					else
						mealsCount.Add(count + " " + choice);
				}
				return string.Join(", ", mealsCount);
			}
		}

	}
}
