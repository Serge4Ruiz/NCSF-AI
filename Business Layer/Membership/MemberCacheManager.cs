using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberCacheManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.MemberCache> GetMemberCacheList(CommonLayer.Data.Model.Membership.Filters.FilterMembers filter)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberCacheManager();
			return mgrMembers.GetMemberCacheList(filter);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Refresh()
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			mgrMembers.Refresh();
			var mgrMembersCache = new ServiceLayer.Membership.MemberCacheManager();
			mgrMembersCache.Refresh();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void Refresh(string memberSoid)
		{
			var mgrMemberCache = new ServiceLayer.Membership.MemberCacheManager();
			mgrMemberCache.Refresh(memberSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipMemberCache();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipMemberCache();
			serializer.DeserializeCollection(clearExisting);
		}

	}
}
