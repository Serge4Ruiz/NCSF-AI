using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class School : Model
	{
		public string Name { set; get; }
		public string District { set; get; }
		public string Contact { set; get; }
		public Guid AccessCode { set; get; }
		public string UserName { set; get; }
		public string Password { set; get; }
		public int LineNumber { set; get; }
		public string Notes { set; get; }
		public bool Active { set; get; }
		public bool Verified { set; get; }
		public int AddressesCount { set; get; }
		public int PhoneNumbersCount { set; get; }
		public int EmailAddressesCount { set; get; }
		public int StudentsCount { set; get; }


		public School() { }

		public School(Data.Model.Nomination.School school)
		{
			Soid = school.Soid;
			CreatedOn = school.CreatedOn;
			CreatedBy = school.CreatedBy;
			CreatedID = school.CreatedID;
			CreatedAt = school.CreatedAt;
			Name = school.Name;
			District = school.District;
			Contact = school.Contact;
			AccessCode = school.AccessCode;
			UserName = school.UserName;
			Password = school.Password;
			LineNumber = school.LineNumber;
			Notes = school.Notes;
			Active = school.Active;
			Verified = school.Verified;
			AddressesCount = school.Addresses.Count();
			PhoneNumbersCount = school.PhoneNumbers.Count();
			EmailAddressesCount = school.EmailAddresses.Count();
			StudentsCount = school.Students.Count();

		}
	}
}
