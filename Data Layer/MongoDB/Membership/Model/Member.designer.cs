using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class Member : BaseDocument
	{
		#region Variables
		private List<Address> _Addresses;
		private List<PhoneNumber> _PhoneNumbers;
		private List<EmailAddress> _EmailAddresses;
		private List<string> _Errors;
		private List<MemberPicture> _Pictures;
		private List<StatusHistory> _Statuses;
		private List<MemberCheck> _Checks;
		private List<Transcript> _Transcripts;
		private List<Probation> _Probations;
		private List<Leave> _Leaves;
		private List<MemberBanquetAttendance> _Banquets;
		private List<MemberDocument> _Documents;
		private List<AdvisorStudent> _Students;
		private List<string> _NoteSoids;
		private List<string> _ChangeSoids;

		#endregion

		#region Properties
		public string UserSoid { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string AdvisorPhoneNumber { set; get; }
		public string AdvisorEmailAddress { set; get; }
		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public Guid Reference { set; get; }
		public string Type { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string NameFull { set; get; }
		public DateTime? BornOn { set; get; }
		public string BirthdayDate { set; get; }
		public string BirthPlace { set; get; }
		public string Citizenship { set; get; }
		public string MaritalStatus { set; get; }
		public string SpouseName { set; get; }
		public string BanquetAreaSoid { set; get; }
		public string BanquetAreaName { set; get; }
		public string Foundation { set; get; }
		public string University { set; get; }
		public string Major { set; get; }
		public DateTime EnteredOn { set; get; }
		public string EnteredDate { set; get; }
		public DateTime AwardedOn { set; get; }
		public string AwardedDate { set; get; }
		public string SchoolStatus { set; get; }
		public string Occupation { set; get; }
		public string Expertise { set; get; }
		public string Company { set; get; }
		public string HighSchool { set; get; }
		public string YearInCollege { set; get; }
		public List<Address> Addresses { set { _Addresses = value; } get { return _Addresses ?? (_Addresses = new List<Address>()); } }
		public List<PhoneNumber> PhoneNumbers { set { _PhoneNumbers = value; } get { return _PhoneNumbers ?? (_PhoneNumbers = new List<PhoneNumber>()); } }
		public List<EmailAddress> EmailAddresses { set { _EmailAddresses = value; } get { return _EmailAddresses ?? (_EmailAddresses = new List<EmailAddress>()); } }
		public bool UnderAchiever { set; get; }
		public bool IsCandidate { set; get; }
		public bool IsStudent { set; get; }
		public bool IsGraduated { set; get; }
		public bool IsAdvisor { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsDonor { set; get; }
		public bool IsStaff { set; get; }
		public bool IsInactive { set; get; }
		public string Source { set; get; }
		public List<string> Errors { set { _Errors = value; } get { return _Errors ?? (_Errors = new List<string>()); } }
		public DateTime? YearChangedOn { set; get; }
		public Guid FolderReference { set; get; }
		public Guid SelectedPicture { set; get; }
		public List<MemberPicture> Pictures { set { _Pictures = value; } get { return _Pictures ?? (_Pictures = new List<MemberPicture>()); } }
		public List<StatusHistory> Statuses { set { _Statuses = value; } get { return _Statuses ?? (_Statuses = new List<StatusHistory>()); } }
		public List<MemberCheck> Checks { set { _Checks = value; } get { return _Checks ?? (_Checks = new List<MemberCheck>()); } }
		public List<Transcript> Transcripts { set { _Transcripts = value; } get { return _Transcripts ?? (_Transcripts = new List<Transcript>()); } }
		public List<Probation> Probations { set { _Probations = value; } get { return _Probations ?? (_Probations = new List<Probation>()); } }
		public List<Leave> Leaves { set { _Leaves = value; } get { return _Leaves ?? (_Leaves = new List<Leave>()); } }
		public List<MemberBanquetAttendance> Banquets { set { _Banquets = value; } get { return _Banquets ?? (_Banquets = new List<MemberBanquetAttendance>()); } }
		public List<MemberDocument> Documents { set { _Documents = value; } get { return _Documents ?? (_Documents = new List<MemberDocument>()); } }
		public List<AdvisorStudent> Students { set { _Students = value; } get { return _Students ?? (_Students = new List<AdvisorStudent>()); } }
		public List<string> NoteSoids { set { _NoteSoids = value; } get { return _NoteSoids ?? (_NoteSoids = new List<string>()); } }
		public List<string> ChangeSoids { set { _ChangeSoids = value; } get { return _ChangeSoids ?? (_ChangeSoids = new List<string>()); } }

		#endregion

		public Member()
			: base()
		{
		}

		public Member(CommonLayer.Data.Model.Membership.Member member, string userSoid, string userName) : base(member)
		{
			if (member == null)
				return;
			if (member.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(member.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			UserSoid = member.UserSoid;
			AdvisorSoid = member.AdvisorSoid;
			AdvisorName = member.AdvisorName;
			AdvisorPhoneNumber = member.AdvisorPhoneNumber;
			AdvisorEmailAddress = member.AdvisorEmailAddress;
			SchoolSoid = member.SchoolSoid;
			SchoolName = member.SchoolName;
			Reference = member.Reference;
			Type = member.Type;
			NameFirst = member.NameFirst;
			NameMiddle = member.NameMiddle;
			NameLast = member.NameLast;
			NameFull = member.NameFull;
			BornOn = member.BornOn;
			BirthdayDate = member.BirthdayDate;
			BirthPlace = member.BirthPlace;
			Citizenship = member.Citizenship;
			MaritalStatus = member.MaritalStatus;
			SpouseName = member.SpouseName;
			BanquetAreaSoid = member.BanquetAreaSoid;
			BanquetAreaName = member.BanquetAreaName;
			Foundation = member.Foundation;
			University = member.University;
			Major = member.Major;
			EnteredOn = member.EnteredOn;
			EnteredDate = member.EnteredDate;
			AwardedOn = member.AwardedOn;
			AwardedDate = member.AwardedDate;
			SchoolStatus = member.SchoolStatus;
			Occupation = member.Occupation;
			Expertise = member.Expertise;
			Company = member.Company;
			HighSchool = member.HighSchool;
			YearInCollege = member.YearInCollege;
			foreach (var address in member.Addresses)
				Addresses.Add(new Address(address, userSoid, userName));
			foreach (var phoneNumber in member.PhoneNumbers)
				PhoneNumbers.Add(new PhoneNumber(phoneNumber, userSoid, userName));
			foreach (var emailAddress in member.EmailAddresses)
				EmailAddresses.Add(new EmailAddress(emailAddress, userSoid, userName));
			UnderAchiever = member.UnderAchiever;
			IsCandidate = member.IsCandidate;
			IsStudent = member.IsStudent;
			IsGraduated = member.IsGraduated;
			IsAdvisor = member.IsAdvisor;
			IsTrustee = member.IsTrustee;
			IsDonor = member.IsDonor;
			IsStaff = member.IsStaff;
			IsInactive = member.IsInactive;
			Source = member.Source;
			foreach (string val in member.Errors)
				Errors.Add(val);
			YearChangedOn = member.YearChangedOn;
			FolderReference = member.FolderReference;
			SelectedPicture = member.SelectedPicture;
			foreach (var memberPicture in member.Pictures)
				Pictures.Add(new MemberPicture(memberPicture, userSoid, userName));
			foreach (var statusHistory in member.Statuses)
				Statuses.Add(new StatusHistory(statusHistory, userSoid, userName));
			foreach (var memberCheck in member.Checks)
				Checks.Add(new MemberCheck(memberCheck, userSoid, userName));
			foreach (var transcript in member.Transcripts)
				Transcripts.Add(new Transcript(transcript, userSoid, userName));
			foreach (var probation in member.Probations)
				Probations.Add(new Probation(probation, userSoid, userName));
			foreach (var leave in member.Leaves)
				Leaves.Add(new Leave(leave, userSoid, userName));
			foreach (var memberBanquetAttendance in member.Banquets)
				Banquets.Add(new MemberBanquetAttendance(memberBanquetAttendance, userSoid, userName));
			foreach (var memberDocument in member.Documents)
				Documents.Add(new MemberDocument(memberDocument, userSoid, userName));
			foreach (var advisorStudent in member.Students)
				Students.Add(new AdvisorStudent(advisorStudent, userSoid, userName));
			foreach (string val in member.NoteSoids)
				NoteSoids.Add(val);
			foreach (string val in member.ChangeSoids)
				ChangeSoids.Add(val);

		}

		public CommonLayer.Data.Model.Membership.Member ToModel()
		{
			var member = new CommonLayer.Data.Model.Membership.Member();
			member.Soid = Id.ToString();
			foreach (var update in Updates)
				member.Updates.Add(update.ToModel());
			member.CreatedAt = CreatedAt;
			member.CreatedBy = CreatedBy;
			member.CreatedID = CreatedID;
			member.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				member.Modifications.Add(update.ToModel());
			member.UserSoid = UserSoid;
			member.AdvisorSoid = AdvisorSoid;
			member.AdvisorName = AdvisorName;
			member.AdvisorPhoneNumber = AdvisorPhoneNumber;
			member.AdvisorEmailAddress = AdvisorEmailAddress;
			member.SchoolSoid = SchoolSoid;
			member.SchoolName = SchoolName;
			member.Reference = Reference;
			member.Type = Type;
			member.NameFirst = NameFirst;
			member.NameMiddle = NameMiddle;
			member.NameLast = NameLast;
			member.NameFull = NameFull;
			member.BornOn = BornOn;
			member.BirthdayDate = BirthdayDate;
			member.BirthPlace = BirthPlace;
			member.Citizenship = Citizenship;
			member.MaritalStatus = MaritalStatus;
			member.SpouseName = SpouseName;
			member.BanquetAreaSoid = BanquetAreaSoid;
			member.BanquetAreaName = BanquetAreaName;
			member.Foundation = Foundation;
			member.University = University;
			member.Major = Major;
			member.EnteredOn = EnteredOn;
			member.EnteredDate = EnteredDate;
			member.AwardedOn = AwardedOn;
			member.AwardedDate = AwardedDate;
			member.SchoolStatus = SchoolStatus;
			member.Occupation = Occupation;
			member.Expertise = Expertise;
			member.Company = Company;
			member.HighSchool = HighSchool;
			member.YearInCollege = YearInCollege;
			foreach (var address in Addresses)
				member.Addresses.Add(address.ToModel());
			foreach (var phoneNumber in PhoneNumbers)
				member.PhoneNumbers.Add(phoneNumber.ToModel());
			foreach (var emailAddress in EmailAddresses)
				member.EmailAddresses.Add(emailAddress.ToModel());
			member.UnderAchiever = UnderAchiever;
			member.IsCandidate = IsCandidate;
			member.IsStudent = IsStudent;
			member.IsGraduated = IsGraduated;
			member.IsAdvisor = IsAdvisor;
			member.IsTrustee = IsTrustee;
			member.IsDonor = IsDonor;
			member.IsStaff = IsStaff;
			member.IsInactive = IsInactive;
			member.Source = Source;
			foreach (string val in Errors)
				member.Errors.Add(val);
			member.YearChangedOn = YearChangedOn;
			member.FolderReference = FolderReference;
			member.SelectedPicture = SelectedPicture;
			foreach (var memberPicture in Pictures)
				member.Pictures.Add(memberPicture.ToModel());
			foreach (var statusHistory in Statuses)
				member.Statuses.Add(statusHistory.ToModel());
			foreach (var memberCheck in Checks)
				member.Checks.Add(memberCheck.ToModel());
			foreach (var transcript in Transcripts)
				member.Transcripts.Add(transcript.ToModel());
			foreach (var probation in Probations)
				member.Probations.Add(probation.ToModel());
			foreach (var leave in Leaves)
				member.Leaves.Add(leave.ToModel());
			foreach (var memberBanquetAttendance in Banquets)
				member.Banquets.Add(memberBanquetAttendance.ToModel());
			foreach (var memberDocument in Documents)
				member.Documents.Add(memberDocument.ToModel());
			foreach (var advisorStudent in Students)
				member.Students.Add(advisorStudent.ToModel());
			foreach (string val in NoteSoids)
				member.NoteSoids.Add(val);
			foreach (string val in ChangeSoids)
				member.ChangeSoids.Add(val);

			return member;
		}
	}
}
