using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class School
	{
		public string EmailAddress { set; get; }
		public string PhoneNumber { set; get; }
		public string Street { set; get; }
		public string City { set; get; }
		public string ZipCode { set; get; }
		public string NominationStatus { set; get; }
		public string Token { set; get; }
		public List<SchoolStudent> Students { set; get; } = new List<SchoolStudent>();

		/// <summary>
		/// 
		/// </summary>
		/// <param name="school"></param>
		/// <param name="includeStudents"></param>
		public School(Data.Model.Nomination.School school, bool includeStudents)
		{
			Soid = school.Soid;
			AccessCode = school.AccessCode;
			Active = school.Active;
			Contact = school.Contact;
			CreatedOn = school.CreatedOn;
			District = school.District;
			Name = school.Name;
			Notes = school.Notes;
			Password = school.Password;
			UserName = school.UserName;
			Verified = school.Verified;
			var emailAddress = school.EmailAddresses.FirstOrDefault(x => x.Primary);
			if (emailAddress != null)
				EmailAddress = emailAddress.Address;
			var phoneNumber = school.PhoneNumbers.FirstOrDefault(x => x.Primary);
			if (phoneNumber != null)
				PhoneNumber = phoneNumber.Number;
			var address = school.Addresses.FirstOrDefault(x => x.Primary);
			if (address != null)
			{
				Street = address.Street;
				City = address.City;
				ZipCode = address.Zip;
			}
			int year = DateTime.Today.AddMonths(2).Year;
			var currentStudent = school.Students.FirstOrDefault(s => s.YearInNCSF == year);
			if (currentStudent == null)
				NominationStatus = "Pending";
			else
				NominationStatus = currentStudent.Status;
			StudentsCount = school.Students.Count;
			if (includeStudents)
			{
				foreach (var student in school.Students)
				{
					Students.Add(new SchoolStudent()
					{
						CreatedOn = student.CreatedOn,
						FullName = student.FullName,
						NominationSoid = student.NominationSoid,
						Soid = student.Soid,
						Status = student.Status,
						YearInNCSF = student.YearInNCSF
					});
				}
			}
			Token = ($"{Soid}|{Name}|School").Base64Encode();
		}
	}
}
