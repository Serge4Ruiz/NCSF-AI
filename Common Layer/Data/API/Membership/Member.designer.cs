using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class Member : Model
	{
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
		public DateTime? YearChangedOn { set; get; }
		public Guid FolderReference { set; get; }
		public Guid SelectedPicture { set; get; }
		public int AddressesCount { set; get; }
		public int PhoneNumbersCount { set; get; }
		public int EmailAddressesCount { set; get; }
		public int ErrorsCount { set; get; }
		public int PicturesCount { set; get; }
		public int StatusesCount { set; get; }
		public int ChecksCount { set; get; }
		public int TranscriptsCount { set; get; }
		public int ProbationsCount { set; get; }
		public int LeavesCount { set; get; }
		public int BanquetsCount { set; get; }
		public int DocumentsCount { set; get; }
		public int StudentsCount { set; get; }
		public int NoteSoidsCount { set; get; }
		public int ChangeSoidsCount { set; get; }


		public Member() { }

		public Member(Data.Model.Membership.Member member)
		{
			Soid = member.Soid;
			CreatedOn = member.CreatedOn;
			CreatedBy = member.CreatedBy;
			CreatedID = member.CreatedID;
			CreatedAt = member.CreatedAt;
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
			YearChangedOn = member.YearChangedOn;
			FolderReference = member.FolderReference;
			SelectedPicture = member.SelectedPicture;
			AddressesCount = member.Addresses.Count();
			PhoneNumbersCount = member.PhoneNumbers.Count();
			EmailAddressesCount = member.EmailAddresses.Count();
			ErrorsCount = member.Errors.Count();
			PicturesCount = member.Pictures.Count();
			StatusesCount = member.Statuses.Count();
			ChecksCount = member.Checks.Count();
			TranscriptsCount = member.Transcripts.Count();
			ProbationsCount = member.Probations.Count();
			LeavesCount = member.Leaves.Count();
			BanquetsCount = member.Banquets.Count();
			DocumentsCount = member.Documents.Count();
			StudentsCount = member.Students.Count();
			NoteSoidsCount = member.NoteSoids.Count();
			ChangeSoidsCount = member.ChangeSoids.Count();

		}
	}
}
