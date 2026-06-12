using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class MemberManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberShort> GetMemberShortList()
		{
			var db = new DataLayer.MongoDB.Membership.MemberDB();
			return db.GetMemberShortList();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberYearChange> GetYearChangeMembers()
		{
			var db = new DataLayer.MongoDB.Membership.MemberDB();
			return db.GetYearChangeMembers();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberSummary> SearchSummary(CommonLayer.Data.Filter.Membership.Member filter)
		{
			var db = new DataLayer.MongoDB.Membership.MemberDB();
			return db.SearchSummary(filter);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberShort> GetExpertise()
		{
			var db = new DataLayer.MongoDB.Membership.MemberDB();
			return db.GetExpertise();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberReportItem> Filter(Dictionary<string, string> criteria)
		{
			var db = new DataLayer.MongoDB.Membership.MemberDB();
			return db.Filter(criteria);
		}
	}
}
