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
	public partial class MemberReportColumn : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string FieldName { set; get; }

		#endregion

		public MemberReportColumn()
			: base()
		{
		}

		public MemberReportColumn(CommonLayer.Data.Model.Membership.MemberReportColumn memberReportColumn, string userSoid, string userName) : base(memberReportColumn)
		{
			if (memberReportColumn == null)
				return;
			if (memberReportColumn.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberReportColumn.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			FieldName = memberReportColumn.FieldName;

		}

		public CommonLayer.Data.Model.Membership.MemberReportColumn ToModel()
		{
			var memberReportColumn = new CommonLayer.Data.Model.Membership.MemberReportColumn();
			memberReportColumn.Soid = Id.ToString();
			foreach (var update in Updates)
				memberReportColumn.Updates.Add(update.ToModel());
			memberReportColumn.CreatedAt = CreatedAt;
			memberReportColumn.CreatedBy = CreatedBy;
			memberReportColumn.CreatedID = CreatedID;
			memberReportColumn.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberReportColumn.Modifications.Add(update.ToModel());
			memberReportColumn.FieldName = FieldName;

			return memberReportColumn;
		}
	}
}
