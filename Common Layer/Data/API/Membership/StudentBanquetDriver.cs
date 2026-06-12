using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class StudentBanquetDriver
	{
		public string Soid { set; get; }
		public string Name { set; get; }
		public string University { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }

		public StudentBanquetDriver(Data.Model.Membership.Member student)
		{
			Soid = student.Soid;
			Name = student.NameFull;
			University = student.University;
			PhoneNumber = student.PrimaryPhoneNumber;
			EmailAddress = student.PrimaryEmailAddress;
		}
	}
}
