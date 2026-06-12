using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class DocumentBatch : Model
	{
		public string DocumentTypeSoid { set; get; }
		public int Year { set; get; }
		public string BatchName { set; get; }
		public DateTime ScheduledOn { set; get; }
		public DateTime? HandledOn { set; get; }
		public string Notes { set; get; }
		public int DocumentsCount { set; get; }


		public DocumentBatch() { }

		public DocumentBatch(Data.Model.Communication.DocumentBatch documentBatch)
		{
			Soid = documentBatch.Soid;
			CreatedOn = documentBatch.CreatedOn;
			CreatedBy = documentBatch.CreatedBy;
			CreatedID = documentBatch.CreatedID;
			CreatedAt = documentBatch.CreatedAt;
			DocumentTypeSoid = documentBatch.DocumentTypeSoid;
			Year = documentBatch.Year;
			BatchName = documentBatch.BatchName;
			ScheduledOn = documentBatch.ScheduledOn;
			HandledOn = documentBatch.HandledOn;
			Notes = documentBatch.Notes;
			DocumentsCount = documentBatch.Documents.Count();

		}
	}
}
