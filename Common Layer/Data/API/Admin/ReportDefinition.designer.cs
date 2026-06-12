using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public partial class ReportDefinition : Model
	{
		public string Name { set; get; }
		public string Path { set; get; }
		public DateTime? LastRunOn { set; get; }
		public DateTime? NextRunOn { set; get; }


		public ReportDefinition() { }

		public ReportDefinition(Data.Model.Admin.ReportDefinition reportDefinition)
		{
			Soid = reportDefinition.Soid;
			CreatedOn = reportDefinition.CreatedOn;
			CreatedBy = reportDefinition.CreatedBy;
			CreatedID = reportDefinition.CreatedID;
			CreatedAt = reportDefinition.CreatedAt;
			Name = reportDefinition.Name;
			Path = reportDefinition.Path;
			LastRunOn = reportDefinition.LastRunOn;
			NextRunOn = reportDefinition.NextRunOn;

		}
	}
}
