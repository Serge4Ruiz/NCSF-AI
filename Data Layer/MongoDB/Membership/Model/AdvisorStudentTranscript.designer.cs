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
	public partial class AdvisorStudentTranscript : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string GPA { set; get; }
		public string PeriodStart { set; get; }
		public string PeriodEnd { set; get; }
		public string ReportedOn { set; get; }
		public string Comment { set; get; }

		#endregion

		public AdvisorStudentTranscript()
			: base()
		{
		}

		public AdvisorStudentTranscript(CommonLayer.Data.Model.Membership.AdvisorStudentTranscript advisorStudentTranscript, string userSoid, string userName) : base(advisorStudentTranscript)
		{
			if (advisorStudentTranscript == null)
				return;
			if (advisorStudentTranscript.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(advisorStudentTranscript.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			GPA = advisorStudentTranscript.GPA;
			PeriodStart = advisorStudentTranscript.PeriodStart;
			PeriodEnd = advisorStudentTranscript.PeriodEnd;
			ReportedOn = advisorStudentTranscript.ReportedOn;
			Comment = advisorStudentTranscript.Comment;

		}

		public CommonLayer.Data.Model.Membership.AdvisorStudentTranscript ToModel()
		{
			var advisorStudentTranscript = new CommonLayer.Data.Model.Membership.AdvisorStudentTranscript();
			advisorStudentTranscript.Soid = Id.ToString();
			foreach (var update in Updates)
				advisorStudentTranscript.Updates.Add(update.ToModel());
			advisorStudentTranscript.CreatedAt = CreatedAt;
			advisorStudentTranscript.CreatedBy = CreatedBy;
			advisorStudentTranscript.CreatedID = CreatedID;
			advisorStudentTranscript.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				advisorStudentTranscript.Modifications.Add(update.ToModel());
			advisorStudentTranscript.GPA = GPA;
			advisorStudentTranscript.PeriodStart = PeriodStart;
			advisorStudentTranscript.PeriodEnd = PeriodEnd;
			advisorStudentTranscript.ReportedOn = ReportedOn;
			advisorStudentTranscript.Comment = Comment;

			return advisorStudentTranscript;
		}
	}
}
