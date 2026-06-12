using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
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
		public Guid? Reference { set; get; }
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
		public DateTime? EnteredOn { set; get; }
		public string EnteredDate { set; get; }
		public DateTime? AwardedOn { set; get; }
		public string AwardedDate { set; get; }
		public string SchoolStatus { set; get; }
		public string Occupation { set; get; }
		public string Expertise { set; get; }
		public string Company { set; get; }
		public string HighSchool { set; get; }
		public string YearInCollege { set; get; }
		public bool? UnderAchiever { set; get; }
		public bool? IsCandidate { set; get; }
		public bool? IsStudent { set; get; }
		public bool? IsGraduated { set; get; }
		public bool? IsAdvisor { set; get; }
		public bool? IsTrustee { set; get; }
		public bool? IsDonor { set; get; }
		public bool? IsStaff { set; get; }
		public bool? IsInactive { set; get; }
		public string Source { set; get; }
		public string Errors { set; get; }
		public DateTime? YearChangedOn { set; get; }
		public Guid? FolderReference { set; get; }
		public Guid? SelectedPicture { set; get; }
		public string NoteSoids { set; get; }
		public string ChangeSoids { set; get; }

	}
}
