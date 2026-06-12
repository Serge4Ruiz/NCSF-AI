using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Nomination
{
	public partial class ApplicationSelf : Model
	{
		public bool? Gender { set; get; }
		public string GenderName { set; get; }
		public DateTime? BirthDate { set; get; }
		public string BirthdayDate { set; get; }
		public string BirthPlace { set; get; }
		public string Citizenship { set; get; }
		public string MaritalStatus { set; get; }
		public DateTime? GraduationOn { set; get; }
		public string GraduationDate { set; get; }
		public string University { set; get; }
		public DateTime? EnrollmentOn { set; get; }
		public string EnrollmentDate { set; get; }
		public string Major { set; get; }
		public string Profession { set; get; }
		public string Clubs { set; get; }
		public string StudentBodyOffices { set; get; }
		public string MusicAndDrama { set; get; }
		public string Sports { set; get; }
		public string ChurchActivities { set; get; }
		public string Community { set; get; }
		public string Other { set; get; }
		public string CoverLetter { set; get; }
		public string Job { set; get; }
		public string JobHrsPerWeek { set; get; }
		public string MasonicRelatives { set; get; }
		public float? Assets { set; get; }
		public string AssetDetails { set; get; }
		public string Applications { set; get; }
		public bool? ScholarshipGranted { set; get; }
		public string ScholarshipGrantedFlag { set; get; }
		public float? ScholarshipAmount { set; get; }
		public bool? ScholarshipRenewable { set; get; }
		public string ScholarshipRenewableFlag { set; get; }
		public bool? IsOtherSource { set; get; }
		public string IsOtherSourceFlag { set; get; }
		public string OtherSource { set; get; }
		public string HighlightedFields { set; get; }

	}
}
