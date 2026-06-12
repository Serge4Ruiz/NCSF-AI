using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class ApplicationSelf : Model
	{
		public string Gender { set; get; }
		public string BirthDate { set; get; }
		public string BirthPlace { set; get; }
		public string Citizenship { set; get; }
		public string MaritalStatus { set; get; }
		public string GraduationOn { set; get; }
		public string University { set; get; }
		public string EnrollmentOn { set; get; }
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
		public float Assets { set; get; }
		public string AssetDetails { set; get; }
		public string Applications { set; get; }
		public bool ScholarshipGranted { set; get; }
		public float ScholarshipAmount { set; get; }
		public bool ScholarshipRenewable { set; get; }
		public bool IsOtherSource { set; get; }
		public string OtherSource { set; get; }


		public ApplicationSelf() { }

		public ApplicationSelf(Data.Model.NominationProcess.ApplicationSelf applicationSelf)
		{
			Soid = applicationSelf.Soid;
			CreatedOn = applicationSelf.CreatedOn;
			CreatedBy = applicationSelf.CreatedBy;
			CreatedID = applicationSelf.CreatedID;
			CreatedAt = applicationSelf.CreatedAt;
			Gender = applicationSelf.Gender;
			BirthDate = applicationSelf.BirthDate;
			BirthPlace = applicationSelf.BirthPlace;
			Citizenship = applicationSelf.Citizenship;
			MaritalStatus = applicationSelf.MaritalStatus;
			GraduationOn = applicationSelf.GraduationOn;
			University = applicationSelf.University;
			EnrollmentOn = applicationSelf.EnrollmentOn;
			Major = applicationSelf.Major;
			Profession = applicationSelf.Profession;
			Clubs = applicationSelf.Clubs;
			StudentBodyOffices = applicationSelf.StudentBodyOffices;
			MusicAndDrama = applicationSelf.MusicAndDrama;
			Sports = applicationSelf.Sports;
			ChurchActivities = applicationSelf.ChurchActivities;
			Community = applicationSelf.Community;
			Other = applicationSelf.Other;
			CoverLetter = applicationSelf.CoverLetter;
			Job = applicationSelf.Job;
			JobHrsPerWeek = applicationSelf.JobHrsPerWeek;
			MasonicRelatives = applicationSelf.MasonicRelatives;
			Assets = applicationSelf.Assets;
			AssetDetails = applicationSelf.AssetDetails;
			Applications = applicationSelf.Applications;
			ScholarshipGranted = applicationSelf.ScholarshipGranted;
			ScholarshipAmount = applicationSelf.ScholarshipAmount;
			ScholarshipRenewable = applicationSelf.ScholarshipRenewable;
			IsOtherSource = applicationSelf.IsOtherSource;
			OtherSource = applicationSelf.OtherSource;

		}
	}
}
