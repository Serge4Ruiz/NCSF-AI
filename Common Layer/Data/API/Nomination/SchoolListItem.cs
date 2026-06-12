using NCSF.Portal.CommonLayer.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class SchoolListItem
	{
		public string Soid { set; get; }
		public bool Active { set; get; }
		public string Name { set; get; }
		public string Contact { set; get; }
		public int StudentsCount { set; get; }
		public string EmailAddress { set; get; }
		public string PhoneNumber { set; get; }
		public string City { set; get; }
		public string ZipCode { set; get; }
		public bool Verified { set; get; }
		public string UserName { set; get; }
		public string Password { set; get; }

		public SchoolListItem() { }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="school"></param>
		public SchoolListItem(Data.Model.Nomination.School school)
		{
			Soid = school.Soid;
			Active = school.Active;
			Name = school.Name;
			Contact = school.Contact;
			StudentsCount = school.Students.Count();
			var emailAddress = school.EmailAddresses.FirstOrDefault(x => x.Primary);
			if (emailAddress != null)
				EmailAddress = emailAddress.Address;
			var phoneNumber = school.PhoneNumbers.FirstOrDefault(x => x.Primary);
			if (phoneNumber != null)
				PhoneNumber = phoneNumber.Number;
			var address = school.Addresses.FirstOrDefault(x => x.Primary);
			if (address != null)
			{
				City = address.City;
				ZipCode = address.Zip;
			}
			Verified = school.Verified;
			UserName = school.UserName;
			Password = school.Password;
		}
	}
}
