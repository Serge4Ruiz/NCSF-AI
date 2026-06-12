using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class ApplicationDependent : Model
	{
		public string FullName { set; get; }
		public string Relationship { set; get; }
		public int BirthYear { set; get; }
		public float FatherDegree { set; get; }
		public float MotherDegree { set; get; }
		public string Comment { set; get; }


		public ApplicationDependent() { }

		public ApplicationDependent(Data.Model.Nomination.ApplicationDependent applicationDependent)
		{
			Soid = applicationDependent.Soid;
			CreatedOn = applicationDependent.CreatedOn;
			CreatedBy = applicationDependent.CreatedBy;
			CreatedID = applicationDependent.CreatedID;
			CreatedAt = applicationDependent.CreatedAt;
			FullName = applicationDependent.FullName;
			Relationship = applicationDependent.Relationship;
			BirthYear = applicationDependent.BirthYear;
			FatherDegree = applicationDependent.FatherDegree;
			MotherDegree = applicationDependent.MotherDegree;
			Comment = applicationDependent.Comment;

		}
	}
}
