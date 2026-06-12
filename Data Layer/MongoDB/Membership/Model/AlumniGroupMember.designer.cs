using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class AlumniGroupMember : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }

		#endregion

		public AlumniGroupMember()
			: base()
		{
		}

		public AlumniGroupMember(CommonLayer.Data.Model.Membership.AlumniGroupMember alumniGroupMember, string userSoid, string userName) : base(alumniGroupMember)
		{
			if (alumniGroupMember == null)
				return;
			if (alumniGroupMember.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(alumniGroupMember.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberSoid = alumniGroupMember.MemberSoid;
			MemberName = alumniGroupMember.MemberName;

		}

		public CommonLayer.Data.Model.Membership.AlumniGroupMember ToModel()
		{
			var alumniGroupMember = new CommonLayer.Data.Model.Membership.AlumniGroupMember();
			alumniGroupMember.Soid = Id.ToString();
			foreach (var update in Updates)
				alumniGroupMember.Updates.Add(update.ToModel());
			alumniGroupMember.CreatedAt = CreatedAt;
			alumniGroupMember.CreatedBy = CreatedBy;
			alumniGroupMember.CreatedID = CreatedID;
			alumniGroupMember.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				alumniGroupMember.Modifications.Add(update.ToModel());
			alumniGroupMember.MemberSoid = MemberSoid;
			alumniGroupMember.MemberName = MemberName;

			return alumniGroupMember;
		}
	}
}
