using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess.Model
{
	[BsonIgnoreExtraElements]
	public partial class School : BaseDocument
	{
		#region Variables
		private List<SchoolAddress> _Addresses;
		private List<PhoneNumber> _PhoneNumbers;
		private List<SchoolEmailAddress> _EmailAddresses;
		private List<SchoolStudent> _Students;

		#endregion

		#region Properties
		public string Name { set; get; }
		public string District { set; get; }
		public string Contact { set; get; }
		public Guid AccessCode { set; get; }
		public string Username { set; get; }
		public string Password { set; get; }
		public string Notes { set; get; }
		public bool Active { set; get; }
		public bool Verified { set; get; }
		public List<SchoolAddress> Addresses { set { _Addresses = value; } get { return _Addresses ?? (_Addresses = new List<SchoolAddress>()); } }
		public List<PhoneNumber> PhoneNumbers { set { _PhoneNumbers = value; } get { return _PhoneNumbers ?? (_PhoneNumbers = new List<PhoneNumber>()); } }
		public List<SchoolEmailAddress> EmailAddresses { set { _EmailAddresses = value; } get { return _EmailAddresses ?? (_EmailAddresses = new List<SchoolEmailAddress>()); } }
		public List<SchoolStudent> Students { set { _Students = value; } get { return _Students ?? (_Students = new List<SchoolStudent>()); } }

		#endregion

		public School()
			: base()
		{
		}

		public School(CommonLayer.Data.Model.NominationProcess.School school, string userSoid, string userName) : base(school)
		{
			if (school == null)
				return;
			if (school.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(school.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Name = school.Name;
			District = school.District;
			Contact = school.Contact;
			AccessCode = school.AccessCode;
			Username = school.Username;
			Password = school.Password;
			Notes = school.Notes;
			Active = school.Active;
			Verified = school.Verified;
			foreach (var schoolAddress in school.Addresses)
				Addresses.Add(new SchoolAddress(schoolAddress, userSoid, userName));
			foreach (var phoneNumber in school.PhoneNumbers)
				PhoneNumbers.Add(new PhoneNumber(phoneNumber, userSoid, userName));
			foreach (var schoolEmailAddress in school.EmailAddresses)
				EmailAddresses.Add(new SchoolEmailAddress(schoolEmailAddress, userSoid, userName));
			foreach (var schoolStudent in school.Students)
				Students.Add(new SchoolStudent(schoolStudent, userSoid, userName));

		}

		public CommonLayer.Data.Model.NominationProcess.School ToModel()
		{
			var school = new CommonLayer.Data.Model.NominationProcess.School();
			school.Soid = Id.ToString();
			foreach (var update in Updates)
				school.Updates.Add(update.ToModel());
			school.CreatedAt = CreatedAt;
			school.CreatedBy = CreatedBy;
			school.CreatedID = CreatedID;
			school.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				school.Modifications.Add(update.ToModel());
			school.Name = Name;
			school.District = District;
			school.Contact = Contact;
			school.AccessCode = AccessCode;
			school.Username = Username;
			school.Password = Password;
			school.Notes = Notes;
			school.Active = Active;
			school.Verified = Verified;
			foreach (var schoolAddress in Addresses)
				school.Addresses.Add(schoolAddress.ToModel());
			foreach (var phoneNumber in PhoneNumbers)
				school.PhoneNumbers.Add(phoneNumber.ToModel());
			foreach (var schoolEmailAddress in EmailAddresses)
				school.EmailAddresses.Add(schoolEmailAddress.ToModel());
			foreach (var schoolStudent in Students)
				school.Students.Add(schoolStudent.ToModel());

			return school;
		}
	}
}
