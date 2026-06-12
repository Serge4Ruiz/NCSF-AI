using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.NominationProcess
{
	public partial class ApplicationSelf : Model, IModel
	{
		public const string FIELD_GENDER = "Gender";
		public const string FIELD_BIRTHDATE = "BirthDate";
		public const string FIELD_BIRTHPLACE = "BirthPlace";
		public const string FIELD_CITIZENSHIP = "Citizenship";
		public const string FIELD_MARITALSTATUS = "MaritalStatus";
		public const string FIELD_GRADUATIONON = "GraduationOn";
		public const string FIELD_UNIVERSITY = "University";
		public const string FIELD_ENROLLMENTON = "EnrollmentOn";
		public const string FIELD_MAJOR = "Major";
		public const string FIELD_PROFESSION = "Profession";
		public const string FIELD_CLUBS = "Clubs";
		public const string FIELD_STUDENTBODYOFFICES = "StudentBodyOffices";
		public const string FIELD_MUSICANDDRAMA = "MusicAndDrama";
		public const string FIELD_SPORTS = "Sports";
		public const string FIELD_CHURCHACTIVITIES = "ChurchActivities";
		public const string FIELD_COMMUNITY = "Community";
		public const string FIELD_OTHER = "Other";
		public const string FIELD_COVERLETTER = "CoverLetter";
		public const string FIELD_JOB = "Job";
		public const string FIELD_JOBHRSPERWEEK = "JobHrsPerWeek";
		public const string FIELD_MASONICRELATIVES = "MasonicRelatives";
		public const string FIELD_ASSETS = "Assets";
		public const string FIELD_ASSETDETAILS = "AssetDetails";
		public const string FIELD_APPLICATIONS = "Applications";
		public const string FIELD_SCHOLARSHIPGRANTED = "ScholarshipGranted";
		public const string FIELD_SCHOLARSHIPAMOUNT = "ScholarshipAmount";
		public const string FIELD_SCHOLARSHIPRENEWABLE = "ScholarshipRenewable";
		public const string FIELD_ISOTHERSOURCE = "IsOtherSource";
		public const string FIELD_OTHERSOURCE = "OtherSource";


		public enum Fields
		{
			Gender,
			BirthDate,
			BirthPlace,
			Citizenship,
			MaritalStatus,
			GraduationOn,
			University,
			EnrollmentOn,
			Major,
			Profession,
			Clubs,
			StudentBodyOffices,
			MusicAndDrama,
			Sports,
			ChurchActivities,
			Community,
			Other,
			CoverLetter,
			Job,
			JobHrsPerWeek,
			MasonicRelatives,
			Assets,
			AssetDetails,
			Applications,
			ScholarshipGranted,
			ScholarshipAmount,
			ScholarshipRenewable,
			IsOtherSource,
			OtherSource,

		}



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


		public ApplicationSelf() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Gender": return Gender;
				case "BirthDate": return BirthDate;
				case "BirthPlace": return BirthPlace;
				case "Citizenship": return Citizenship;
				case "MaritalStatus": return MaritalStatus;
				case "GraduationOn": return GraduationOn;
				case "University": return University;
				case "EnrollmentOn": return EnrollmentOn;
				case "Major": return Major;
				case "Profession": return Profession;
				case "Clubs": return Clubs;
				case "StudentBodyOffices": return StudentBodyOffices;
				case "MusicAndDrama": return MusicAndDrama;
				case "Sports": return Sports;
				case "ChurchActivities": return ChurchActivities;
				case "Community": return Community;
				case "Other": return Other;
				case "CoverLetter": return CoverLetter;
				case "Job": return Job;
				case "JobHrsPerWeek": return JobHrsPerWeek;
				case "MasonicRelatives": return MasonicRelatives;
				case "Assets": return Assets;
				case "AssetDetails": return AssetDetails;
				case "Applications": return Applications;
				case "ScholarshipGranted": return ScholarshipGranted;
				case "ScholarshipAmount": return ScholarshipAmount;
				case "ScholarshipRenewable": return ScholarshipRenewable;
				case "IsOtherSource": return IsOtherSource;
				case "OtherSource": return OtherSource;

			}
			return base.GetValue(fieldName);
		}

		public override CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string fieldName, string data)
		{
			var updateResult = base.Update(userName, userSoid, fieldName, data);
			if (!updateResult.Changed)
			{
				_userName = userName;
				_userSoid = userSoid;
				_fieldName = fieldName;
				_data = data;
				_display = data;
				var value = GetValue(_fieldName);
				_value = value == null ? null : value.ToString();
				TransformData();
				switch (fieldName)
				{
					case "Gender": _changed = Gender != _data; Gender = _data; break;
					case "BirthDate": _changed = BirthDate != _data; BirthDate = _data; break;
					case "BirthPlace": _changed = BirthPlace != _data; BirthPlace = _data; break;
					case "Citizenship": _changed = Citizenship != _data; Citizenship = _data; break;
					case "MaritalStatus": _changed = MaritalStatus != _data; MaritalStatus = _data; break;
					case "GraduationOn": _changed = GraduationOn != _data; GraduationOn = _data; break;
					case "University": _changed = University != _data; University = _data; break;
					case "EnrollmentOn": _changed = EnrollmentOn != _data; EnrollmentOn = _data; break;
					case "Major": _changed = Major != _data; Major = _data; break;
					case "Profession": _changed = Profession != _data; Profession = _data; break;
					case "Clubs": _changed = Clubs != _data; Clubs = _data; break;
					case "StudentBodyOffices": _changed = StudentBodyOffices != _data; StudentBodyOffices = _data; break;
					case "MusicAndDrama": _changed = MusicAndDrama != _data; MusicAndDrama = _data; break;
					case "Sports": _changed = Sports != _data; Sports = _data; break;
					case "ChurchActivities": _changed = ChurchActivities != _data; ChurchActivities = _data; break;
					case "Community": _changed = Community != _data; Community = _data; break;
					case "Other": _changed = Other != _data; Other = _data; break;
					case "CoverLetter": _changed = CoverLetter != _data; CoverLetter = _data; break;
					case "Job": _changed = Job != _data; Job = _data; break;
					case "JobHrsPerWeek": _changed = JobHrsPerWeek != _data; JobHrsPerWeek = _data; break;
					case "MasonicRelatives": _changed = MasonicRelatives != _data; MasonicRelatives = _data; break;
					case "Assets": float fAssets = 0f; if (float.TryParse(_data, out fAssets)) { _changed = Assets != fAssets; Assets = fAssets; }; break;
					case "AssetDetails": _changed = AssetDetails != _data; AssetDetails = _data; break;
					case "Applications": _changed = Applications != _data; Applications = _data; break;
					case "ScholarshipGranted": bool bScholarshipGranted = false; if (bool.TryParse(_data, out bScholarshipGranted)) {  _changed = ScholarshipGranted != bScholarshipGranted; ScholarshipGranted = bScholarshipGranted; }; break;
					case "ScholarshipAmount": float fScholarshipAmount = 0f; if (float.TryParse(_data, out fScholarshipAmount)) { _changed = ScholarshipAmount != fScholarshipAmount; ScholarshipAmount = fScholarshipAmount; }; break;
					case "ScholarshipRenewable": bool bScholarshipRenewable = false; if (bool.TryParse(_data, out bScholarshipRenewable)) {  _changed = ScholarshipRenewable != bScholarshipRenewable; ScholarshipRenewable = bScholarshipRenewable; }; break;
					case "IsOtherSource": bool bIsOtherSource = false; if (bool.TryParse(_data, out bIsOtherSource)) {  _changed = IsOtherSource != bIsOtherSource; IsOtherSource = bIsOtherSource; }; break;
					case "OtherSource": _changed = OtherSource != _data; OtherSource = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 22;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Gender ".PadRight(fieldNameMaxWidth, '.') + " " + Gender);
			sb.AppendLine("BirthDate ".PadRight(fieldNameMaxWidth, '.') + " " + BirthDate);
			sb.AppendLine("BirthPlace ".PadRight(fieldNameMaxWidth, '.') + " " + BirthPlace);
			sb.AppendLine("Citizenship ".PadRight(fieldNameMaxWidth, '.') + " " + Citizenship);
			sb.AppendLine("MaritalStatus ".PadRight(fieldNameMaxWidth, '.') + " " + MaritalStatus);
			sb.AppendLine("GraduationOn ".PadRight(fieldNameMaxWidth, '.') + " " + GraduationOn);
			sb.AppendLine("University ".PadRight(fieldNameMaxWidth, '.') + " " + University);
			sb.AppendLine("EnrollmentOn ".PadRight(fieldNameMaxWidth, '.') + " " + EnrollmentOn);
			sb.AppendLine("Major ".PadRight(fieldNameMaxWidth, '.') + " " + Major);
			sb.AppendLine("Profession ".PadRight(fieldNameMaxWidth, '.') + " " + Profession);
			sb.AppendLine("Clubs ".PadRight(fieldNameMaxWidth, '.') + " " + Clubs);
			sb.AppendLine("StudentBodyOffices ".PadRight(fieldNameMaxWidth, '.') + " " + StudentBodyOffices);
			sb.AppendLine("MusicAndDrama ".PadRight(fieldNameMaxWidth, '.') + " " + MusicAndDrama);
			sb.AppendLine("Sports ".PadRight(fieldNameMaxWidth, '.') + " " + Sports);
			sb.AppendLine("ChurchActivities ".PadRight(fieldNameMaxWidth, '.') + " " + ChurchActivities);
			sb.AppendLine("Community ".PadRight(fieldNameMaxWidth, '.') + " " + Community);
			sb.AppendLine("Other ".PadRight(fieldNameMaxWidth, '.') + " " + Other);
			sb.AppendLine("CoverLetter ".PadRight(fieldNameMaxWidth, '.') + " " + CoverLetter);
			sb.AppendLine("Job ".PadRight(fieldNameMaxWidth, '.') + " " + Job);
			sb.AppendLine("JobHrsPerWeek ".PadRight(fieldNameMaxWidth, '.') + " " + JobHrsPerWeek);
			sb.AppendLine("MasonicRelatives ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicRelatives);
			sb.AppendLine("Assets ".PadRight(fieldNameMaxWidth, '.') + " " + Assets.ToString());
			sb.AppendLine("AssetDetails ".PadRight(fieldNameMaxWidth, '.') + " " + AssetDetails);
			sb.AppendLine("Applications ".PadRight(fieldNameMaxWidth, '.') + " " + Applications);
			sb.AppendLine("ScholarshipGranted ".PadRight(fieldNameMaxWidth, '.') + " " + ScholarshipGranted.ToString());
			sb.AppendLine("ScholarshipAmount ".PadRight(fieldNameMaxWidth, '.') + " " + ScholarshipAmount.ToString());
			sb.AppendLine("ScholarshipRenewable ".PadRight(fieldNameMaxWidth, '.') + " " + ScholarshipRenewable.ToString());
			sb.AppendLine("IsOtherSource ".PadRight(fieldNameMaxWidth, '.') + " " + IsOtherSource.ToString());
			sb.AppendLine("OtherSource ".PadRight(fieldNameMaxWidth, '.') + " " + OtherSource);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Gender [" + Gender + "]< ");
			sb.Append(">BirthDate [" + BirthDate + "]< ");
			sb.Append(">BirthPlace [" + BirthPlace + "]< ");
			sb.Append(">Citizenship [" + Citizenship + "]< ");
			sb.Append(">MaritalStatus [" + MaritalStatus + "]< ");
			sb.Append(">GraduationOn [" + GraduationOn + "]< ");
			sb.Append(">University [" + University + "]< ");
			sb.Append(">EnrollmentOn [" + EnrollmentOn + "]< ");
			sb.Append(">Major [" + Major + "]< ");
			sb.Append(">Profession [" + Profession + "]< ");
			sb.Append(">Clubs [" + Clubs + "]< ");
			sb.Append(">StudentBodyOffices [" + StudentBodyOffices + "]< ");
			sb.Append(">MusicAndDrama [" + MusicAndDrama + "]< ");
			sb.Append(">Sports [" + Sports + "]< ");
			sb.Append(">ChurchActivities [" + ChurchActivities + "]< ");
			sb.Append(">Community [" + Community + "]< ");
			sb.Append(">Other [" + Other + "]< ");
			sb.Append(">CoverLetter [" + CoverLetter + "]< ");
			sb.Append(">Job [" + Job + "]< ");
			sb.Append(">JobHrsPerWeek [" + JobHrsPerWeek + "]< ");
			sb.Append(">MasonicRelatives [" + MasonicRelatives + "]< ");
			sb.Append(">Assets [" + Assets.ToString() + "]< ");
			sb.Append(">AssetDetails [" + AssetDetails + "]< ");
			sb.Append(">Applications [" + Applications + "]< ");
			sb.Append(">ScholarshipGranted [" + ScholarshipGranted.ToString() + "]< ");
			sb.Append(">ScholarshipAmount [" + ScholarshipAmount.ToString() + "]< ");
			sb.Append(">ScholarshipRenewable [" + ScholarshipRenewable.ToString() + "]< ");
			sb.Append(">IsOtherSource [" + IsOtherSource.ToString() + "]< ");
			sb.Append(">OtherSource [" + OtherSource + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
