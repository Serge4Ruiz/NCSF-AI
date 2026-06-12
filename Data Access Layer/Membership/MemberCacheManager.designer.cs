using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Membership;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class MemberCacheManager
	{
		public IEnumerable<MemberCache> GetMemberCacheList()
		{
			var db = new MemberCacheDB();
			foreach (var memberCache in db.GetDocuments())
				yield return memberCache.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new MemberCacheDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<MemberCache> GetMemberCacheList(int pageSize, int pageNumber)
		{
			var db = new MemberCacheDB();
			foreach (var memberCache in db.GetDocuments(pageSize, pageNumber))
				yield return memberCache.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberCache> Search(CommonLayer.Data.Filter.Membership.MemberCache filter)
		{
			var db = new MemberCacheDB();
			return db.Search(filter);
		}

		public MemberCache GetMemberCache(string soid)
		{
			var db = new MemberCacheDB();
			return db.GetMemberCache(soid);
		}

		public string SaveMemberCache(MemberCache memberCache, string userSoid, string userName)
		{
			var db = new MemberCacheDB();
			return db.SaveMemberCache(memberCache, userSoid, userName);
		}

		public void DeleteMemberCache(string soid)
		{
			var db = new MemberCacheDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Membership.MemberCacheDB();
			mgr.Clear();
		}
	}
}
