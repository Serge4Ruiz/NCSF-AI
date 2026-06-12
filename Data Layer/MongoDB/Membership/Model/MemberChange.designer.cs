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
	public partial class MemberChange : BaseDocument
	{
		#region Variables
		private List<MemberChangeReviewer> _MemberChangeReviewers;

		#endregion

		#region Properties
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string ObjectName { set; get; }
		public string RecordSoid { set; get; }
		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }
		public List<MemberChangeReviewer> MemberChangeReviewers { set { _MemberChangeReviewers = value; } get { return _MemberChangeReviewers ?? (_MemberChangeReviewers = new List<MemberChangeReviewer>()); } }

		#endregion

		public MemberChange()
			: base()
		{
		}

		public MemberChange(CommonLayer.Data.Model.Membership.MemberChange memberChange, string userSoid, string userName) : base(memberChange)
		{
			if (memberChange == null)
				return;
			if (memberChange.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberChange.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberSoid = memberChange.MemberSoid;
			MemberName = memberChange.MemberName;
			ObjectName = memberChange.ObjectName;
			RecordSoid = memberChange.RecordSoid;
			FieldName = memberChange.FieldName;
			OldValue = memberChange.OldValue;
			NewValue = memberChange.NewValue;
			foreach (var memberChangeReviewer in memberChange.MemberChangeReviewers)
				MemberChangeReviewers.Add(new MemberChangeReviewer(memberChangeReviewer, userSoid, userName));

		}

		public CommonLayer.Data.Model.Membership.MemberChange ToModel()
		{
			var memberChange = new CommonLayer.Data.Model.Membership.MemberChange();
			memberChange.Soid = Id.ToString();
			foreach (var update in Updates)
				memberChange.Updates.Add(update.ToModel());
			memberChange.CreatedAt = CreatedAt;
			memberChange.CreatedBy = CreatedBy;
			memberChange.CreatedID = CreatedID;
			memberChange.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberChange.Modifications.Add(update.ToModel());
			memberChange.MemberSoid = MemberSoid;
			memberChange.MemberName = MemberName;
			memberChange.ObjectName = ObjectName;
			memberChange.RecordSoid = RecordSoid;
			memberChange.FieldName = FieldName;
			memberChange.OldValue = OldValue;
			memberChange.NewValue = NewValue;
			foreach (var memberChangeReviewer in MemberChangeReviewers)
				memberChange.MemberChangeReviewers.Add(memberChangeReviewer.ToModel());

			return memberChange;
		}
	}
}
