using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Membership;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class MemberChangeManager
	{
		public IEnumerable<MemberChange> GetMemberChangeList()
		{
			var db = new MemberChangeDB();
			foreach (var memberChange in db.GetDocuments())
				yield return memberChange.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new MemberChangeDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<MemberChange> GetMemberChangeList(int pageSize, int pageNumber)
		{
			var db = new MemberChangeDB();
			foreach (var memberChange in db.GetDocuments(pageSize, pageNumber))
				yield return memberChange.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberChange> Search(CommonLayer.Data.Filter.Membership.MemberChange filter)
		{
			var db = new MemberChangeDB();
			return db.Search(filter);
		}

		public MemberChange GetMemberChange(string soid)
		{
			var db = new MemberChangeDB();
			return db.GetMemberChange(soid);
		}

		public string SaveMemberChange(MemberChange memberChange, string userSoid, string userName)
		{
			var db = new MemberChangeDB();
			return db.SaveMemberChange(memberChange, userSoid, userName);
		}

		public void DeleteMemberChange(string soid)
		{
			var db = new MemberChangeDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Membership.MemberChangeDB();
			mgr.Clear();
		}
	}
}
