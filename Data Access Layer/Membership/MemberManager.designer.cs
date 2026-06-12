using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Membership;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class MemberManager
	{
		public IEnumerable<Member> GetMemberList()
		{
			var db = new MemberDB();
			foreach (var member in db.GetDocuments())
				yield return member.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new MemberDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Member> GetMemberList(int pageSize, int pageNumber)
		{
			var db = new MemberDB();
			foreach (var member in db.GetDocuments(pageSize, pageNumber))
				yield return member.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Member> Search(CommonLayer.Data.Filter.Membership.Member filter)
		{
			var db = new MemberDB();
			return db.Search(filter);
		}

		public Member GetMember(string soid)
		{
			var db = new MemberDB();
			return db.GetMember(soid);
		}

		public string SaveMember(Member member, string userSoid, string userName)
		{
			var db = new MemberDB();
			return db.SaveMember(member, userSoid, userName);
		}

		public void DeleteMember(string soid)
		{
			var db = new MemberDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Membership.MemberDB();
			mgr.Clear();
		}
	}
}
