using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership.Filters
{
	public class FilterMembers
	{
		public string NameFull;
		public string Type;
		public string AdvisorName;
		public string Foundation;
		public string BanquetAreaName;
		public string University;
		public string YearInCollege;
		public int AwardedYearAfter;
		public int AwardedYearBefore;
		public bool? IsCandidate;
		public bool? IsStudent;
		public bool? IsGraduated;
		public bool? IsAdvisor;
		public bool? IsTrustee;
		public bool? IsDonor;
		public bool? IsStaff;
		public bool? IsInactive;

		/// <summary>
		/// 
		/// </summary>
		/// <param name="criteria"></param>
		public void SetFilters(Dictionary<string, string> criteria)
		{
			foreach (string fieldName in criteria.Keys)
			{
				string data = criteria[fieldName];
				switch (fieldName)
				{
					case "advisorName": AdvisorName = data; break;
					case "type": Type = data; break;
					case "nameFull": NameFull = data; break;
					case "foundation": Foundation = data; break;
					case "banquetAreaName": BanquetAreaName = data; break;
					case "yearInCollege": YearInCollege = data; break;
					case "university": University = data; break;
					case "awardedYearAfter": AwardedYearAfter = int.Parse(data); break;
					case "awardedYearBefore": AwardedYearBefore = int.Parse(data); break;
					case "isCandidate": IsCandidate = bool.Parse(data); break;
					case "isStudent": IsStudent = bool.Parse(data); break;
					case "isGraduated": IsGraduated = bool.Parse(data); break;
					case "isAdvisor": IsAdvisor = bool.Parse(data); break;
					case "isTrustee": IsTrustee = bool.Parse(data); break;
					case "isDonor": IsDonor = bool.Parse(data); break;
					case "isStaff": IsStaff = bool.Parse(data); break;
					case "isInactive": IsInactive = bool.Parse(data); break;
					case "clear":
						string clear = data;
						if (data != null)
							data = data.SubstringTo(":");
						switch (data)
						{
							case "Advisor": AdvisorName = null; break;
							case "Type":
								Type = null;
								IsCandidate = null;
								IsStudent = null;
								IsGraduated = null;
								IsAdvisor = null;
								IsTrustee = null;
								IsDonor = null;
								IsStaff = null;
								IsInactive = null;
								break;
							case "Name": NameFull = null; break;
							case "Foundation": Foundation = null; break;
							case "Banquet Area": BanquetAreaName = null; break;
							case "College Year": YearInCollege = null; break;
							case "University": University = null; break;
							case "Awarded After": AwardedYearAfter = 0; break;
							case "Awarded Before": AwardedYearBefore = 0; break;
							default:
								AdvisorName = null;
								Type = null;
								NameFull = null;
								Foundation = null;
								BanquetAreaName = null;
								YearInCollege = null;
								University = null;
								AwardedYearAfter = 0;
								AwardedYearBefore = 0;
								IsCandidate = null;
								IsStudent = null;
								IsGraduated = null;
								IsAdvisor = null;
								IsTrustee = null;
								IsDonor = null;
								IsStaff = null;
								IsInactive = null;
								break;
						}
						break;
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<string> GetFilters()
		{
			List<string> filters = new List<string>();
			if (!AdvisorName.IsNullOrEmpty())
				filters.Add("Advisor: " + AdvisorName);
			if (!Type.IsNullOrEmpty())
				filters.Add("Type: " + Type);
			if (!NameFull.IsNullOrEmpty())
				filters.Add("Name: " + NameFull);
			if (!Foundation.IsNullOrEmpty())
				filters.Add("Foundation: " + Foundation);
			if (!BanquetAreaName.IsNullOrEmpty())
				filters.Add("Banquet Area: " + BanquetAreaName);
			if (!YearInCollege.IsNullOrEmpty())
				filters.Add("College Year: " + YearInCollege);
			if (!University.IsNullOrEmpty())
				filters.Add("University: " + University);
			if (AwardedYearAfter > 0)
				filters.Add("Awarded Since: " + AwardedYearAfter);
			if (AwardedYearBefore > 0)
				filters.Add("Awarded Before: " + AwardedYearBefore);
			//if (IsCandidate.HasValue)
			//    filters.Add("Candidate: " + (IsCandidate.Value ? "YES" : "NO"));
			//if (IsStudent.HasValue)
			//    filters.Add("Student: " + (IsStudent.Value ? "YES" : "NO"));
			//if (IsGraduated.HasValue)
			//    filters.Add("Graduated: " + (IsGraduated.Value ? "YES" : "NO"));
			//if (IsAdvisor.HasValue)
			//    filters.Add("Advisor: " + (IsAdvisor.Value ? "YES" : "NO"));
			//if (IsTrustee.HasValue)
			//    filters.Add("Trustee: " + (IsTrustee.Value ? "YES" : "NO"));
			//if (IsDonor.HasValue)
			//    filters.Add("Donor: " + (IsDonor.Value ? "YES" : "NO"));
			//if (IsStaff.HasValue)
			//    filters.Add("Staff: " + (IsStaff.Value ? "YES" : "NO"));
			//if (IsInactive.HasValue)
			//    filters.Add("Inactive: " + (IsInactive.Value ? "YES" : "NO"));
			return filters;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string GetFilter()
		{
			return string.Join("; ", GetFilters());
		}
	}
}
