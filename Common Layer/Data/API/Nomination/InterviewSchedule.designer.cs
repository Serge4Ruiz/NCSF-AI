using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class InterviewSchedule : Model
	{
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


		public InterviewSchedule() { }

		public InterviewSchedule(Data.Model.Nomination.InterviewSchedule interviewSchedule)
		{
			Soid = interviewSchedule.Soid;
			CreatedOn = interviewSchedule.CreatedOn;
			CreatedBy = interviewSchedule.CreatedBy;
			CreatedID = interviewSchedule.CreatedID;
			CreatedAt = interviewSchedule.CreatedAt;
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
	}
}
