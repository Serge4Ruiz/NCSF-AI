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
	public partial class Transcript : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberSoid { set; get; }
		public string University { set; get; }
		public float GPA { set; get; }
		public DateTime PeriodStart { set; get; }
		public DateTime PeriodEnd { set; get; }
		public DateTime ReportedOn { set; get; }
		public string Comment { set; get; }
		public string FileMakerProSoid { set; get; }
		public string Error { set; get; }
		public string PeriodStartDate { set; get; }
		public string PeriodEndDate { set; get; }
		public string ReportedOnDate { set; get; }

		#endregion

		public Transcript()
			: base()
		{
		}

		public Transcript(CommonLayer.Data.Model.Membership.Transcript transcript, string userSoid, string userName) : base(transcript)
		{
			if (transcript == null)
				return;
			if (transcript.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(transcript.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberSoid = transcript.MemberSoid;
			University = transcript.University;
			GPA = transcript.GPA;
			PeriodStart = transcript.PeriodStart;
			PeriodEnd = transcript.PeriodEnd;
			ReportedOn = transcript.ReportedOn;
			Comment = transcript.Comment;
			FileMakerProSoid = transcript.FileMakerProSoid;
			Error = transcript.Error;
			PeriodStartDate = transcript.PeriodStartDate;
			PeriodEndDate = transcript.PeriodEndDate;
			ReportedOnDate = transcript.ReportedOnDate;

		}

		public CommonLayer.Data.Model.Membership.Transcript ToModel()
		{
			var transcript = new CommonLayer.Data.Model.Membership.Transcript();
			transcript.Soid = Id.ToString();
			foreach (var update in Updates)
				transcript.Updates.Add(update.ToModel());
			transcript.CreatedAt = CreatedAt;
			transcript.CreatedBy = CreatedBy;
			transcript.CreatedID = CreatedID;
			transcript.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				transcript.Modifications.Add(update.ToModel());
			transcript.MemberSoid = MemberSoid;
			transcript.University = University;
			transcript.GPA = GPA;
			transcript.PeriodStart = PeriodStart;
			transcript.PeriodEnd = PeriodEnd;
			transcript.ReportedOn = ReportedOn;
			transcript.Comment = Comment;
			transcript.FileMakerProSoid = FileMakerProSoid;
			transcript.Error = Error;
			transcript.PeriodStartDate = PeriodStartDate;
			transcript.PeriodEndDate = PeriodEndDate;
			transcript.ReportedOnDate = ReportedOnDate;

			return transcript;
		}
	}
}
