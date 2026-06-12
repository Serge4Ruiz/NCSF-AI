using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class Transcript : Model
	{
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


		public Transcript() { }

		public Transcript(Data.Model.Membership.Transcript transcript)
		{
			Soid = transcript.Soid;
			CreatedOn = transcript.CreatedOn;
			CreatedBy = transcript.CreatedBy;
			CreatedID = transcript.CreatedID;
			CreatedAt = transcript.CreatedAt;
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
	}
}
