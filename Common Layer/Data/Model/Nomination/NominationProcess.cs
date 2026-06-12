using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class NominationProcess
	{
		public List<CalendarDay> CurrentCalendar { set; get; }

		public UpdateResult UpdateInterviewParameter(string userSoid, string username, string fieldName, string data)
		{
			UpdateResult updateResult = new UpdateResult();
			updateResult.Data = data;
			updateResult.Display = data;
			updateResult.FieldName = fieldName;
			updateResult.Soid = Soid;
			updateResult.Value = data;
			switch (fieldName)
			{
				case "MPG": float iMPG = float.Parse(data); if (iMPG != Interview.MPG) { Interview.MPG = iMPG; updateResult.Changed = true; }; break;
				case "FuelPrice": float iFuelPrice = float.Parse(data); if (iFuelPrice != Interview.FuelPrice) { Interview.FuelPrice = iFuelPrice; updateResult.Changed = true; }; break;
				case "TeamCount": int iTeamCount = int.Parse(data); if (iTeamCount != Interview.TeamCount) { Interview.TeamCount = iTeamCount; updateResult.Changed = true; }; break;
				case "MealChoices": if (data != Interview.MealChoices) { Interview.MealChoices = data; updateResult.Changed = true; }; break;
				case "Notes": if (data != Interview.Notes) { Interview.Notes = data; updateResult.Changed = true; }; break;
			}
			return updateResult;
		}

		public void ValidateDates()
		{
			NominationStartOn = DateTime.Parse(NominationStartDate);
			NominationEndOn = DateTime.Parse(NominationEndDate);
			ApplicationStartOn = DateTime.Parse(ApplicationStartDate);
			ApplicationEndOn = DateTime.Parse(ApplicationEndDate);
			SelectionPkgDueOn = DateTime.Parse(SelectionPkgDueDate);
			SelectionMtgOn = DateTime.Parse(SelectionMtgDate);
			InterviewPkgDueOn = DateTime.Parse(InterviewPkgDueDate);
			InvitationsDueOn = DateTime.Parse(InvitationsDueDate);
			InterviewOn = DateTime.Parse(InterviewDate);
			DecisionMtgOn = DateTime.Parse(DecisionMtgDate);
			NotificationDueOn = DateTime.Parse(NotificationDueDate);
		}

		public class Calendar
		{
			public int Year { set; get; }
			public List<CalendarDay> Agenda { set; get; }

			public Calendar(int year)
			{
				Year = year;
				Agenda = new List<CalendarDay>();
				List<int> calendarDays = new List<int>();
				List<int> maxes = new List<int>();
				for (int i = 0; i <= 12; i++)
				{
					calendarDays.Add(0);
					if (i == 0)
						maxes.Add(0);
					else
						maxes.Add((new DateTime(year, i, 1)).AddMonths(1).AddDays(-1).Day);
				}
				DayOfWeek dayOfWeek = DayOfWeek.Sunday;
				bool allMaxed = false;
				do
				{
					allMaxed = true;
					for (int i = 1; i <= 12; i++)
						allMaxed &= calendarDays[i] > maxes[i];
					CalendarDay day = new CalendarDay();
					day.MonthDays[0] = (int)dayOfWeek;
					for (int i = 1; i <= 12; i++)
					{
						if (calendarDays[i] == 0 && (new DateTime(year, i, 1)).DayOfWeek == dayOfWeek) calendarDays[i] = 1;
						if (calendarDays[i] > 0 && calendarDays[i] <= maxes[i]) day.MonthDays[i] = calendarDays[i]++;
					}
					Agenda.Add(day);
					dayOfWeek++;
					if ((int)dayOfWeek == 7)
						dayOfWeek = DayOfWeek.Sunday;
				}
				while (!allMaxed);
			}
		}

		public class CalendarDay
		{
			public List<int> MonthDays { set; get; } = new List<int>();
			public List<int> EventTypes { set; get; } = new List<int>();
			public List<string> EventLabels { set; get; } = new List<string>();

			public CalendarDay()
			{
				for (int i = 0; i <= 12; i++)
				{
					MonthDays.Add(0);
					EventTypes.Add(0);
					EventLabels.Add("");
				}
			}
		}
	}
}
