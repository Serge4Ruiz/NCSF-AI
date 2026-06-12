using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class Interview : Model
	{
		public float MPG { set; get; }
		public float FuelPrice { set; get; }
		public string MealChoices { set; get; }
		public int TeamCount { set; get; }
		public string Notes { set; get; }
		public string StartTime { set; get; }
		public int InterviewTeamsCount { set; get; }
		public int SchedulesCount { set; get; }


		public Interview() { }

		public Interview(Data.Model.NominationProcess.Interview interview)
		{
			Soid = interview.Soid;
			CreatedOn = interview.CreatedOn;
			CreatedBy = interview.CreatedBy;
			CreatedID = interview.CreatedID;
			CreatedAt = interview.CreatedAt;
			MPG = interview.MPG;
			FuelPrice = interview.FuelPrice;
			MealChoices = interview.MealChoices;
			TeamCount = interview.TeamCount;
			Notes = interview.Notes;
			StartTime = interview.StartTime;
			InterviewTeamsCount = interview.InterviewTeams.Count();
			SchedulesCount = interview.Schedules.Count();

		}
	}
}
