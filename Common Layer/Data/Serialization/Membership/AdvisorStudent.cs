using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Membership
{
	public partial class AdvisorStudent : Model
	{
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }
		public string YearInCollege { set; get; }


		public AdvisorStudent() { }

		public AdvisorStudent(Data.Model.Membership.AdvisorStudent advisorStudent)
		{
			Soid = advisorStudent.Soid;
			CreatedOn = advisorStudent.CreatedOn;
			MemberName = advisorStudent.MemberName;
			MemberSoid = advisorStudent.MemberSoid;
			PhoneNumber = advisorStudent.PhoneNumber;
			EmailAddress = advisorStudent.EmailAddress;
			YearInCollege = advisorStudent.YearInCollege;

		}
	}
}
