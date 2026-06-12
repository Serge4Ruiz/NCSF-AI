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
	public partial class MemberReportFilter : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string FieldName { set; get; }
		public string FieldValue { set; get; }
		public string RanBy { set; get; }
		public string FileName { set; get; }

		#endregion

		public MemberReportFilter()
			: base()
		{
		}

		public MemberReportFilter(CommonLayer.Data.Model.Membership.MemberReportFilter memberReportFilter, string userSoid, string userName) : base(memberReportFilter)
		{
			if (memberReportFilter == null)
				return;
			if (memberReportFilter.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberReportFilter.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			FieldName = memberReportFilter.FieldName;
			FieldValue = memberReportFilter.FieldValue;
			RanBy = memberReportFilter.RanBy;
			FileName = memberReportFilter.FileName;

		}

		public CommonLayer.Data.Model.Membership.MemberReportFilter ToModel()
		{
			var memberReportFilter = new CommonLayer.Data.Model.Membership.MemberReportFilter();
			memberReportFilter.Soid = Id.ToString();
			foreach (var update in Updates)
				memberReportFilter.Updates.Add(update.ToModel());
			memberReportFilter.CreatedAt = CreatedAt;
			memberReportFilter.CreatedBy = CreatedBy;
			memberReportFilter.CreatedID = CreatedID;
			memberReportFilter.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberReportFilter.Modifications.Add(update.ToModel());
			memberReportFilter.FieldName = FieldName;
			memberReportFilter.FieldValue = FieldValue;
			memberReportFilter.RanBy = RanBy;
			memberReportFilter.FileName = FileName;

			return memberReportFilter;
		}
	}
}
