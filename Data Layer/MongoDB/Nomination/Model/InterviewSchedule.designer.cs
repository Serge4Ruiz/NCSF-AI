using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
{
	[BsonIgnoreExtraElements]
	public partial class InterviewSchedule : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string InterviewTeamSoid { set; get; }
		public string InterviewTeamName { set; get; }
		public string CandidateSoid { set; get; }
		public string CandidateName { set; get; }
		public DateTime? Time { set; get; }
		public string Timestamp { set; get; }
		public bool Present { set; get; }
		public string Notes { set; get; }
		public int Slot { set; get; }
		public float GPA { set; get; }
		public int Rank { set; get; }
		public int Distance { set; get; }

		#endregion

		public InterviewSchedule()
			: base()
		{
		}

		public InterviewSchedule(CommonLayer.Data.Model.Nomination.InterviewSchedule interviewSchedule, string userSoid, string userName) : base(interviewSchedule)
		{
			if (interviewSchedule == null)
				return;
			if (interviewSchedule.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(interviewSchedule.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			InterviewTeamSoid = interviewSchedule.InterviewTeamSoid;
			InterviewTeamName = interviewSchedule.InterviewTeamName;
			CandidateSoid = interviewSchedule.CandidateSoid;
			CandidateName = interviewSchedule.CandidateName;
			Time = interviewSchedule.Time;
			Timestamp = interviewSchedule.Timestamp;
			Present = interviewSchedule.Present;
			Notes = interviewSchedule.Notes;
			Slot = interviewSchedule.Slot;
			GPA = interviewSchedule.GPA;
			Rank = interviewSchedule.Rank;
			Distance = interviewSchedule.Distance;

		}

		public CommonLayer.Data.Model.Nomination.InterviewSchedule ToModel()
		{
			var interviewSchedule = new CommonLayer.Data.Model.Nomination.InterviewSchedule();
			interviewSchedule.Soid = Id.ToString();
			foreach (var update in Updates)
				interviewSchedule.Updates.Add(update.ToModel());
			interviewSchedule.CreatedAt = CreatedAt;
			interviewSchedule.CreatedBy = CreatedBy;
			interviewSchedule.CreatedID = CreatedID;
			interviewSchedule.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				interviewSchedule.Modifications.Add(update.ToModel());
			interviewSchedule.InterviewTeamSoid = InterviewTeamSoid;
			interviewSchedule.InterviewTeamName = InterviewTeamName;
			interviewSchedule.CandidateSoid = CandidateSoid;
			interviewSchedule.CandidateName = CandidateName;
			interviewSchedule.Time = Time;
			interviewSchedule.Timestamp = Timestamp;
			interviewSchedule.Present = Present;
			interviewSchedule.Notes = Notes;
			interviewSchedule.Slot = Slot;
			interviewSchedule.GPA = GPA;
			interviewSchedule.Rank = Rank;
			interviewSchedule.Distance = Distance;

			return interviewSchedule;
		}
	}
}
