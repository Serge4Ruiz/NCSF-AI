using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Membership;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class MemberReportManager
	{
		public IEnumerable<MemberReport> GetMemberReportList()
		{
			var db = new MemberReportDB();
			foreach (var memberReport in db.GetDocuments())
				yield return memberReport.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new MemberReportDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<MemberReport> GetMemberReportList(int pageSize, int pageNumber)
		{
			var db = new MemberReportDB();
			foreach (var memberReport in db.GetDocuments(pageSize, pageNumber))
				yield return memberReport.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberReport> Search(CommonLayer.Data.Filter.Membership.MemberReport filter)
		{
			var db = new MemberReportDB();
			return db.Search(filter);
		}

		public MemberReport GetMemberReport(string soid)
		{
			var db = new MemberReportDB();
			return db.GetMemberReport(soid);
		}

		public string SaveMemberReport(MemberReport memberReport, string userSoid, string userName)
		{
			var db = new MemberReportDB();
			return db.SaveMemberReport(memberReport, userSoid, userName);
		}

		public void DeleteMemberReport(string soid)
		{
			var db = new MemberReportDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Membership.MemberReportDB();
			mgr.Clear();
		}
	}
}
