using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.ServiceLayer.Membership
{
	public partial class MemberChangeManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		public void AddPicture(string memberSoid, string pictureSoid)
		{
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			var picture = member.Pictures.FirstOrDefault(p => p.Soid == pictureSoid);
			var change = new CommonLayer.Data.Model.Membership.MemberChange();
			change.FieldName = "Picture";
			change.MemberName = member.NameFull;
			change.MemberSoid = member.Soid;
			change.NewValue = picture.Reference.ToString();
			change.OldValue = "";
			change.ObjectName = picture.Reference.ToString();
			SaveMemberChange(change);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="updateResult"></param>
		/// <param name="oldValue"></param>
		public void RecordChange(UpdateResult updateResult, string oldValue)
		{
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(updateResult.Soid);
			var change = new CommonLayer.Data.Model.Membership.MemberChange();
			change.FieldName = updateResult.FieldName;
			change.MemberName = member.NameFull;
			change.MemberSoid = updateResult.Soid;
			change.NewValue = string.Format("{0}", member.GetValue(updateResult.FieldName));
			change.OldValue = oldValue;
			change.RecordSoid = updateResult.Soid;
			SaveMemberChange(change);
		}

		public void RecordChange(string userSoid, string userName, string memberSoid, string memberName, string fieldName, string oldValue, string newValue)
		{
			var change = new CommonLayer.Data.Model.Membership.MemberChange();
			change.CreatedOn = DateTime.UtcNow;
			change.CreatedBy = userName;
			change.CreatedID = userSoid;
			change.FieldName = fieldName;
			change.MemberName = memberName;
			change.MemberSoid = memberSoid;
			change.NewValue = newValue;
			change.OldValue = oldValue;
			change.RecordSoid = memberSoid;
			SaveMemberChange(change);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="memberChangeSoid"></param>
		/// <exception cref="Exception"></exception>
		public void Archive(string userSoid, string userName, string memberChangeSoid)
		{
			var change = GetMemberChange(memberChangeSoid);
			var changeReviewer = new CommonLayer.Data.Model.Membership.MemberChangeReviewer();
			changeReviewer.MemberSoid = userSoid;
			changeReviewer.MemberName = userName;
			changeReviewer.ReviewedOn = DateTime.UtcNow;
			change.MemberChangeReviewers.Add(changeReviewer);
			SaveMemberChange(change);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public List<CommonLayer.Data.API.Membership.MemberChange> GetMemberChangesForUser(string userSoid, int pageSize, int pageNumber, out int totalCount)
		{
			var mgr = new DataAccessLayer.Membership.MemberChangeManager();
			var list = mgr.GetMemberChangesForUser(userSoid);
			totalCount = list.Count();
			return list.Skip(pageSize * pageNumber).Take(pageSize).ToList();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberChangePicture> GetMemberChangePicture(string userSoid)
		{
			var mgr = new DataAccessLayer.Membership.MemberChangeManager();
			return mgr.GetMemberChangePicture(userSoid);
		}
	}
}
