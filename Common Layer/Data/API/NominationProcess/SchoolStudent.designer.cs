using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class SchoolStudent : Model
	{
		public string NominationSoid { set; get; }
		public string MemberSoid { set; get; }
		public string FullName { set; get; }
		public string Status { set; get; }
		public int YearInNCSF { set; get; }


		public SchoolStudent() { }

		public SchoolStudent(Data.Model.NominationProcess.SchoolStudent schoolStudent)
		{
			Soid = schoolStudent.Soid;
			CreatedOn = schoolStudent.CreatedOn;
			CreatedBy = schoolStudent.CreatedBy;
			CreatedID = schoolStudent.CreatedID;
			CreatedAt = schoolStudent.CreatedAt;
			NominationSoid = schoolStudent.NominationSoid;
			MemberSoid = schoolStudent.MemberSoid;
			FullName = schoolStudent.FullName;
			Status = schoolStudent.Status;
			YearInNCSF = schoolStudent.YearInNCSF;

		}
	}
}
