using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin.Model
{
	[BsonIgnoreExtraElements]
	public partial class ReportDefinition : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string Name { set; get; }
		public string Path { set; get; }
		public DateTime? LastRunOn { set; get; }
		public DateTime? NextRunOn { set; get; }

		#endregion

		public ReportDefinition()
			: base()
		{
		}

		public ReportDefinition(CommonLayer.Data.Model.Admin.ReportDefinition reportDefinition, string userSoid, string userName) : base(reportDefinition)
		{
			if (reportDefinition == null)
				return;
			if (reportDefinition.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(reportDefinition.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Name = reportDefinition.Name;
			Path = reportDefinition.Path;
			LastRunOn = reportDefinition.LastRunOn;
			NextRunOn = reportDefinition.NextRunOn;

		}

		public CommonLayer.Data.Model.Admin.ReportDefinition ToModel()
		{
			var reportDefinition = new CommonLayer.Data.Model.Admin.ReportDefinition();
			reportDefinition.Soid = Id.ToString();
			foreach (var update in Updates)
				reportDefinition.Updates.Add(update.ToModel());
			reportDefinition.CreatedAt = CreatedAt;
			reportDefinition.CreatedBy = CreatedBy;
			reportDefinition.CreatedID = CreatedID;
			reportDefinition.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				reportDefinition.Modifications.Add(update.ToModel());
			reportDefinition.Name = Name;
			reportDefinition.Path = Path;
			reportDefinition.LastRunOn = LastRunOn;
			reportDefinition.NextRunOn = NextRunOn;

			return reportDefinition;
		}
	}
}
