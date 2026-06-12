using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberChangeManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="pageSize"></param>
		/// <param name="pageNumber"></param>
		/// <param name="totalUserCount"></param>
		/// <param name="totalCount"></param>
		/// <returns></returns>
		public CommonLayer.Data.API.Membership.MemberChangesForUser GetMemberChangesForUser(string userSoid, int pageSize, int pageNumber)
		{
			var mgrChanges = new ServiceLayer.Membership.MemberChangeManager();
			int totalUserCount = 0;
			var list = mgrChanges.GetMemberChangesForUser(userSoid, pageSize, pageNumber, out totalUserCount);
			var changesForUser = new CommonLayer.Data.API.Membership.MemberChangesForUser();
			changesForUser.UserSoid = userSoid;
			changesForUser.MemberChanges = list;
			changesForUser.TotalUserCount = totalUserCount;
			changesForUser.TotalCount = mgrChanges.GetDocumentCount();
			return changesForUser;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		public void AddPicture(string memberSoid, string pictureSoid)
		{
			var mgrChanges = new ServiceLayer.Membership.MemberChangeManager();
			mgrChanges.AddPicture(memberSoid, pictureSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipMemberChange();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipMemberChange();
			serializer.DeserializeCollection(clearExisting);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="updateResult"></param>
		/// <param name="oldValue"></param>
		public void RecordChange(UpdateResult updateResult, string oldValue)
		{
			var mgrMemberChange = new ServiceLayer.Membership.MemberChangeManager();
			mgrMemberChange.RecordChange(updateResult, oldValue);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="soid"></param>
		public void Archive(string userSoid, string userName, string changeSoid)
		{
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			mgrMemberChanges.Archive(userSoid, userName, changeSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="soid"></param>
		public void ArchiveList(string userSoid, string userName, List<string> changeSoidList)
		{
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			foreach (string changeSoid in changeSoidList)
				mgrMemberChanges.Archive(userSoid, userName, changeSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="pageSize"></param>
		/// <param name="pageNumber"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberChange> GetMemberChanges(string userSoid, int pageSize, int pageNumber, out int totalCount)
		{
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			return mgrMemberChanges.GetMemberChangesForUser(userSoid, pageSize, pageNumber, out totalCount);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberChangePicture> GetMemberChangePicture(string userSoid)
		{
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			return mgrMemberChanges.GetMemberChangePicture(userSoid);
		}

		public void ClearAll()
		{
			var mgrMemberChanges = new ServiceLayer.Membership.MemberChangeManager();
			mgrMemberChanges.Clear();
		}
	}
}
