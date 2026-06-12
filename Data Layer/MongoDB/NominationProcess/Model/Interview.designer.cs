using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess.Model
{
	[BsonIgnoreExtraElements]
	public partial class Interview : BaseObject
	{
		#region Variables
		private List<InterviewTeam> _InterviewTeams;
		private List<InterviewSchedule> _Schedules;

		#endregion

		#region Properties
		public float MPG { set; get; }
		public float FuelPrice { set; get; }
		public string MealChoices { set; get; }
		public int TeamCount { set; get; }
		public string Notes { set; get; }
		public List<InterviewTeam> InterviewTeams { set { _InterviewTeams = value; } get { return _InterviewTeams ?? (_InterviewTeams = new List<InterviewTeam>()); } }
		public List<InterviewSchedule> Schedules { set { _Schedules = value; } get { return _Schedules ?? (_Schedules = new List<InterviewSchedule>()); } }
		public string StartTime { set; get; }

		#endregion

		public Interview()
			: base()
		{
		}

		public Interview(CommonLayer.Data.Model.NominationProcess.Interview interview, string userSoid, string userName) : base(interview)
		{
			if (interview == null)
				return;
			if (interview.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(interview.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MPG = interview.MPG;
			FuelPrice = interview.FuelPrice;
			MealChoices = interview.MealChoices;
			TeamCount = interview.TeamCount;
			Notes = interview.Notes;
			foreach (var interviewTeam in interview.InterviewTeams)
				InterviewTeams.Add(new InterviewTeam(interviewTeam, userSoid, userName));
			foreach (var interviewSchedule in interview.Schedules)
				Schedules.Add(new InterviewSchedule(interviewSchedule, userSoid, userName));
			StartTime = interview.StartTime;

		}

		public CommonLayer.Data.Model.NominationProcess.Interview ToModel()
		{
			var interview = new CommonLayer.Data.Model.NominationProcess.Interview();
			interview.Soid = Id.ToString();
			foreach (var update in Updates)
				interview.Updates.Add(update.ToModel());
			interview.CreatedAt = CreatedAt;
			interview.CreatedBy = CreatedBy;
			interview.CreatedID = CreatedID;
			interview.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				interview.Modifications.Add(update.ToModel());
			interview.MPG = MPG;
			interview.FuelPrice = FuelPrice;
			interview.MealChoices = MealChoices;
			interview.TeamCount = TeamCount;
			interview.Notes = Notes;
			foreach (var interviewTeam in InterviewTeams)
				interview.InterviewTeams.Add(interviewTeam.ToModel());
			foreach (var interviewSchedule in Schedules)
				interview.Schedules.Add(interviewSchedule.ToModel());
			interview.StartTime = StartTime;

			return interview;
		}
	}
}
