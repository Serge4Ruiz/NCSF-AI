using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class CandidateGuest : Model
	{
		public string CandidateSoid { set; get; }
		public string Relationship { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }


		public CandidateGuest() { }

		public CandidateGuest(Data.Model.NominationProcess.CandidateGuest candidateGuest)
		{
			Soid = candidateGuest.Soid;
			CreatedOn = candidateGuest.CreatedOn;
			CreatedBy = candidateGuest.CreatedBy;
			CreatedID = candidateGuest.CreatedID;
			CreatedAt = candidateGuest.CreatedAt;
			CandidateSoid = candidateGuest.CandidateSoid;
			Relationship = candidateGuest.Relationship;
			Meal = candidateGuest.Meal;
			Notes = candidateGuest.Notes;

		}
	}
}
