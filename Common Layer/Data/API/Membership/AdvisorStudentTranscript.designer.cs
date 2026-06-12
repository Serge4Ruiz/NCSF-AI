using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class AdvisorStudentTranscript : Model
	{
		public string GPA { set; get; }
		public string PeriodStart { set; get; }
		public string PeriodEnd { set; get; }
		public string ReportedOn { set; get; }
		public string Comment { set; get; }


		public AdvisorStudentTranscript() { }

		public AdvisorStudentTranscript(Data.Model.Membership.AdvisorStudentTranscript advisorStudentTranscript)
		{
			Soid = advisorStudentTranscript.Soid;
			CreatedOn = advisorStudentTranscript.CreatedOn;
			CreatedBy = advisorStudentTranscript.CreatedBy;
			CreatedID = advisorStudentTranscript.CreatedID;
			CreatedAt = advisorStudentTranscript.CreatedAt;
			GPA = advisorStudentTranscript.GPA;
			PeriodStart = advisorStudentTranscript.PeriodStart;
			PeriodEnd = advisorStudentTranscript.PeriodEnd;
			ReportedOn = advisorStudentTranscript.ReportedOn;
			Comment = advisorStudentTranscript.Comment;

		}
	}
}
