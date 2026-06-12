using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication.Model
{
	[BsonIgnoreExtraElements]
	public partial class DocumentBatch : BaseObject
	{
		#region Variables
		private List<Document> _Documents;

		#endregion

		#region Properties
		public string DocumentTypeSoid { set; get; }
		public int Year { set; get; }
		public string BatchName { set; get; }
		public DateTime ScheduledOn { set; get; }
		public DateTime? HandledOn { set; get; }
		public string Notes { set; get; }
		public List<Document> Documents { set { _Documents = value; } get { return _Documents ?? (_Documents = new List<Document>()); } }

		#endregion

		public DocumentBatch()
			: base()
		{
		}

		public DocumentBatch(CommonLayer.Data.Model.Communication.DocumentBatch documentBatch, string userSoid, string userName) : base(documentBatch)
		{
			if (documentBatch == null)
				return;
			if (documentBatch.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(documentBatch.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentTypeSoid = documentBatch.DocumentTypeSoid;
			Year = documentBatch.Year;
			BatchName = documentBatch.BatchName;
			ScheduledOn = documentBatch.ScheduledOn;
			HandledOn = documentBatch.HandledOn;
			Notes = documentBatch.Notes;
			foreach (var document in documentBatch.Documents)
				Documents.Add(new Document(document, userSoid, userName));

		}

		public CommonLayer.Data.Model.Communication.DocumentBatch ToModel()
		{
			var documentBatch = new CommonLayer.Data.Model.Communication.DocumentBatch();
			documentBatch.Soid = Id.ToString();
			foreach (var update in Updates)
				documentBatch.Updates.Add(update.ToModel());
			documentBatch.CreatedAt = CreatedAt;
			documentBatch.CreatedBy = CreatedBy;
			documentBatch.CreatedID = CreatedID;
			documentBatch.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				documentBatch.Modifications.Add(update.ToModel());
			documentBatch.DocumentTypeSoid = DocumentTypeSoid;
			documentBatch.Year = Year;
			documentBatch.BatchName = BatchName;
			documentBatch.ScheduledOn = ScheduledOn;
			documentBatch.HandledOn = HandledOn;
			documentBatch.Notes = Notes;
			foreach (var document in Documents)
				documentBatch.Documents.Add(document.ToModel());

			return documentBatch;
		}
	}
}
