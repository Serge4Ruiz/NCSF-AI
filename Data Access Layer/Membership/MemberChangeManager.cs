using NCSF.Portal.DataLayer.MongoDB.Membership;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.DataAccessLayer.Membership
{
	public partial class MemberChangeManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberChange> GetMemberChangesForUser(string userSoid)
		{
			var db = new MemberChangeDB();
			return db.GetMemberChangesForUser(userSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Membership.MemberChangePicture> GetMemberChangePicture(string userSoid)
		{
			var db = new MemberChangeDB();
			return db.GetMemberChangePicture(userSoid);
		}
	}
}
