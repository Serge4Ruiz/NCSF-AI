using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class ApplicationDependent : Model
	{
		public string FullName { set; get; }
		public string Relationship { set; get; }
		public int BirthYear { set; get; }
		public float Parent1Degree { set; get; }
		public float Parent2Degree { set; get; }
		public string Comment { set; get; }


		public ApplicationDependent() { }

		public ApplicationDependent(Data.Model.NominationProcess.ApplicationDependent applicationDependent)
		{
			Soid = applicationDependent.Soid;
			CreatedOn = applicationDependent.CreatedOn;
			CreatedBy = applicationDependent.CreatedBy;
			CreatedID = applicationDependent.CreatedID;
			CreatedAt = applicationDependent.CreatedAt;
			FullName = applicationDependent.FullName;
			Relationship = applicationDependent.Relationship;
			BirthYear = applicationDependent.BirthYear;
			Parent1Degree = applicationDependent.Parent1Degree;
			Parent2Degree = applicationDependent.Parent2Degree;
			Comment = applicationDependent.Comment;

		}
	}
}
