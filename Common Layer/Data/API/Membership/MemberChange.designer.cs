using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberChange : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string ObjectName { set; get; }
		public string RecordSoid { set; get; }
		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }
		public int MemberChangeReviewersCount { set; get; }


		public MemberChange() { }

		public MemberChange(Data.Model.Membership.MemberChange memberChange)
		{
			Soid = memberChange.Soid;
			CreatedOn = memberChange.CreatedOn;
			CreatedBy = memberChange.CreatedBy;
			CreatedID = memberChange.CreatedID;
			CreatedAt = memberChange.CreatedAt;
			MemberSoid = memberChange.MemberSoid;
			MemberName = memberChange.MemberName;
			ObjectName = memberChange.ObjectName;
			RecordSoid = memberChange.RecordSoid;
			FieldName = memberChange.FieldName;
			OldValue = memberChange.OldValue;
			NewValue = memberChange.NewValue;
			MemberChangeReviewersCount = memberChange.MemberChangeReviewers.Count();

		}
	}
}
