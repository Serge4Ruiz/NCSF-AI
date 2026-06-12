using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class AdvisorEvaluation : Model
	{
		public string DocumentSoid { set; get; }
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public bool Q1A { set; get; }
		public bool Q1B { set; get; }
		public bool Q1C { set; get; }
		public bool Q1D { set; get; }
		public bool Q1E { set; get; }
		public bool Q1F { set; get; }
		public bool Q2 { set; get; }
		public bool Q3 { set; get; }
		public string Q3Note { set; get; }
		public bool Q4 { set; get; }
		public string Q4Note { set; get; }
		public bool Q5 { set; get; }
		public string Comments { set; get; }
		public string Notes { set; get; }


		public AdvisorEvaluation() { }

		public AdvisorEvaluation(Data.Model.Communication.AdvisorEvaluation advisorEvaluation)
		{
			Soid = advisorEvaluation.Soid;
			CreatedOn = advisorEvaluation.CreatedOn;
			CreatedBy = advisorEvaluation.CreatedBy;
			CreatedID = advisorEvaluation.CreatedID;
			CreatedAt = advisorEvaluation.CreatedAt;
			DocumentSoid = advisorEvaluation.DocumentSoid;
			StudentSoid = advisorEvaluation.StudentSoid;
			StudentName = advisorEvaluation.StudentName;
			AdvisorSoid = advisorEvaluation.AdvisorSoid;
			AdvisorName = advisorEvaluation.AdvisorName;
			Q1A = advisorEvaluation.Q1A;
			Q1B = advisorEvaluation.Q1B;
			Q1C = advisorEvaluation.Q1C;
			Q1D = advisorEvaluation.Q1D;
			Q1E = advisorEvaluation.Q1E;
			Q1F = advisorEvaluation.Q1F;
			Q2 = advisorEvaluation.Q2;
			Q3 = advisorEvaluation.Q3;
			Q3Note = advisorEvaluation.Q3Note;
			Q4 = advisorEvaluation.Q4;
			Q4Note = advisorEvaluation.Q4Note;
			Q5 = advisorEvaluation.Q5;
			Comments = advisorEvaluation.Comments;
			Notes = advisorEvaluation.Notes;

		}
	}
}
