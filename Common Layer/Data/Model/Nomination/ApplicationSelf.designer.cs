using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class ApplicationSelf : Model, IModel
	{
		public const string FIELD_GENDER = "Gender";
		public const string FIELD_GENDERNAME = "GenderName";
		public const string FIELD_BIRTHDATE = "BirthDate";
		public const string FIELD_BIRTHDAYDATE = "BirthdayDate";
		public const string FIELD_BIRTHPLACE = "BirthPlace";
		public const string FIELD_CITIZENSHIP = "Citizenship";
		public const string FIELD_MARITALSTATUS = "MaritalStatus";
		public const string FIELD_GRADUATIONON = "GraduationOn";
		public const string FIELD_GRADUATIONDATE = "GraduationDate";
		public const string FIELD_UNIVERSITY = "University";
		public const string FIELD_ENROLLMENTON = "EnrollmentOn";
		public const string FIELD_ENROLLMENTDATE = "EnrollmentDate";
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
		public const string FIELD_SCHOLARSHIPGRANTEDFLAG = "ScholarshipGrantedFlag";
		public const string FIELD_SCHOLARSHIPAMOUNT = "ScholarshipAmount";
		public const string FIELD_SCHOLARSHIPRENEWABLE = "ScholarshipRenewable";
		public const string FIELD_SCHOLARSHIPRENEWABLEFLAG = "ScholarshipRenewableFlag";
		public const string FIELD_ISOTHERSOURCE = "IsOtherSource";
		public const string FIELD_ISOTHERSOURCEFLAG = "IsOtherSourceFlag";
		public const string FIELD_OTHERSOURCE = "OtherSource";
		public const string FIELD_HIGHLIGHTEDFIELDS = "HighlightedFields";


		public enum Fields
		{
			Gender,
			GenderName,
			BirthDate,
			BirthdayDate,
			BirthPlace,
			Citizenship,
			MaritalStatus,
			GraduationOn,
			GraduationDate,
			University,
			EnrollmentOn,
			EnrollmentDate,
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
			ScholarshipGrantedFlag,
			ScholarshipAmount,
			ScholarshipRenewable,
			ScholarshipRenewableFlag,
			IsOtherSource,
			IsOtherSourceFlag,
			OtherSource,
			HighlightedFields,

		}



		public bool Gender { set; get; }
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
		public float Assets { set; get; }
		public string AssetDetails { set; get; }
		public string Applications { set; get; }
		public bool ScholarshipGranted { set; get; }
		public string ScholarshipGrantedFlag { set; get; }
		public float ScholarshipAmount { set; get; }
		public bool ScholarshipRenewable { set; get; }
		public string ScholarshipRenewableFlag { set; get; }
		public bool IsOtherSource { set; get; }
		public string IsOtherSourceFlag { set; get; }
		public string OtherSource { set; get; }
		public string HighlightedFields { set; get; }


		public ApplicationSelf() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Gender": return Gender;
				case "GenderName": return GenderName;
				case "BirthDate": return BirthDate;
				case "BirthdayDate": return BirthdayDate;
				case "BirthPlace": return BirthPlace;
				case "Citizenship": return Citizenship;
				case "MaritalStatus": return MaritalStatus;
				case "GraduationOn": return GraduationOn;
				case "GraduationDate": return GraduationDate;
				case "University": return University;
				case "EnrollmentOn": return EnrollmentOn;
				case "EnrollmentDate": return EnrollmentDate;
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
				case "ScholarshipGrantedFlag": return ScholarshipGrantedFlag;
				case "ScholarshipAmount": return ScholarshipAmount;
				case "ScholarshipRenewable": return ScholarshipRenewable;
				case "ScholarshipRenewableFlag": return ScholarshipRenewableFlag;
				case "IsOtherSource": return IsOtherSource;
				case "IsOtherSourceFlag": return IsOtherSourceFlag;
				case "OtherSource": return OtherSource;
				case "HighlightedFields": return HighlightedFields;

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
					case "Gender": bool bGender = false; if (bool.TryParse(_data, out bGender)) {  _changed = Gender != bGender; Gender = bGender; }; break;
					case "GenderName": _changed = GenderName != _data; GenderName = _data; break;
					case "BirthDate": DateTime dateBirthDate = new DateTime(); if (DateTime.TryParse(_data, out dateBirthDate)) { _changed = BirthDate != dateBirthDate; BirthDate = dateBirthDate; }; break;
					case "BirthdayDate": _changed = BirthdayDate != _data; BirthdayDate = _data; break;
					case "BirthPlace": _changed = BirthPlace != _data; BirthPlace = _data; break;
					case "Citizenship": _changed = Citizenship != _data; Citizenship = _data; break;
					case "MaritalStatus": _changed = MaritalStatus != _data; MaritalStatus = _data; break;
					case "GraduationOn": DateTime dateGraduationOn = new DateTime(); if (DateTime.TryParse(_data, out dateGraduationOn)) { _changed = GraduationOn != dateGraduationOn; GraduationOn = dateGraduationOn; }; break;
					case "GraduationDate": _changed = GraduationDate != _data; GraduationDate = _data; break;
					case "University": _changed = University != _data; University = _data; break;
					case "EnrollmentOn": DateTime dateEnrollmentOn = new DateTime(); if (DateTime.TryParse(_data, out dateEnrollmentOn)) { _changed = EnrollmentOn != dateEnrollmentOn; EnrollmentOn = dateEnrollmentOn; }; break;
					case "EnrollmentDate": _changed = EnrollmentDate != _data; EnrollmentDate = _data; break;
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
					case "ScholarshipGrantedFlag": _changed = ScholarshipGrantedFlag != _data; ScholarshipGrantedFlag = _data; break;
					case "ScholarshipAmount": float fScholarshipAmount = 0f; if (float.TryParse(_data, out fScholarshipAmount)) { _changed = ScholarshipAmount != fScholarshipAmount; ScholarshipAmount = fScholarshipAmount; }; break;
					case "ScholarshipRenewable": bool bScholarshipRenewable = false; if (bool.TryParse(_data, out bScholarshipRenewable)) {  _changed = ScholarshipRenewable != bScholarshipRenewable; ScholarshipRenewable = bScholarshipRenewable; }; break;
					case "ScholarshipRenewableFlag": _changed = ScholarshipRenewableFlag != _data; ScholarshipRenewableFlag = _data; break;
					case "IsOtherSource": bool bIsOtherSource = false; if (bool.TryParse(_data, out bIsOtherSource)) {  _changed = IsOtherSource != bIsOtherSource; IsOtherSource = bIsOtherSource; }; break;
					case "IsOtherSourceFlag": _changed = IsOtherSourceFlag != _data; IsOtherSourceFlag = _data; break;
					case "OtherSource": _changed = OtherSource != _data; OtherSource = _data; break;
					case "HighlightedFields": _changed = HighlightedFields != _data; HighlightedFields = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 26;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Gender ".PadRight(fieldNameMaxWidth, '.') + " " + Gender.ToString());
			sb.AppendLine("GenderName ".PadRight(fieldNameMaxWidth, '.') + " " + GenderName);
			sb.AppendLine("BirthDate ".PadRight(fieldNameMaxWidth, '.') + " " + BirthDate.ToString());
			sb.AppendLine("BirthdayDate ".PadRight(fieldNameMaxWidth, '.') + " " + BirthdayDate);
			sb.AppendLine("BirthPlace ".PadRight(fieldNameMaxWidth, '.') + " " + BirthPlace);
			sb.AppendLine("Citizenship ".PadRight(fieldNameMaxWidth, '.') + " " + Citizenship);
			sb.AppendLine("MaritalStatus ".PadRight(fieldNameMaxWidth, '.') + " " + MaritalStatus);
			sb.AppendLine("GraduationOn ".PadRight(fieldNameMaxWidth, '.') + " " + GraduationOn.ToString());
			sb.AppendLine("GraduationDate ".PadRight(fieldNameMaxWidth, '.') + " " + GraduationDate);
			sb.AppendLine("University ".PadRight(fieldNameMaxWidth, '.') + " " + University);
			sb.AppendLine("EnrollmentOn ".PadRight(fieldNameMaxWidth, '.') + " " + EnrollmentOn.ToString());
			sb.AppendLine("EnrollmentDate ".PadRight(fieldNameMaxWidth, '.') + " " + EnrollmentDate);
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
			sb.AppendLine("ScholarshipGrantedFlag ".PadRight(fieldNameMaxWidth, '.') + " " + ScholarshipGrantedFlag);
			sb.AppendLine("ScholarshipAmount ".PadRight(fieldNameMaxWidth, '.') + " " + ScholarshipAmount.ToString());
			sb.AppendLine("ScholarshipRenewable ".PadRight(fieldNameMaxWidth, '.') + " " + ScholarshipRenewable.ToString());
			sb.AppendLine("ScholarshipRenewableFlag ".PadRight(fieldNameMaxWidth, '.') + " " + ScholarshipRenewableFlag);
			sb.AppendLine("IsOtherSource ".PadRight(fieldNameMaxWidth, '.') + " " + IsOtherSource.ToString());
			sb.AppendLine("IsOtherSourceFlag ".PadRight(fieldNameMaxWidth, '.') + " " + IsOtherSourceFlag);
			sb.AppendLine("OtherSource ".PadRight(fieldNameMaxWidth, '.') + " " + OtherSource);
			sb.AppendLine("HighlightedFields ".PadRight(fieldNameMaxWidth, '.') + " " + HighlightedFields);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Gender [" + Gender.ToString() + "]< ");
			sb.Append(">GenderName [" + GenderName + "]< ");
			sb.Append(">BirthDate [" + BirthDate.ToString() + "]< ");
			sb.Append(">BirthdayDate [" + BirthdayDate + "]< ");
			sb.Append(">BirthPlace [" + BirthPlace + "]< ");
			sb.Append(">Citizenship [" + Citizenship + "]< ");
			sb.Append(">MaritalStatus [" + MaritalStatus + "]< ");
			sb.Append(">GraduationOn [" + GraduationOn.ToString() + "]< ");
			sb.Append(">GraduationDate [" + GraduationDate + "]< ");
			sb.Append(">University [" + University + "]< ");
			sb.Append(">EnrollmentOn [" + EnrollmentOn.ToString() + "]< ");
			sb.Append(">EnrollmentDate [" + EnrollmentDate + "]< ");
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
			sb.Append(">ScholarshipGrantedFlag [" + ScholarshipGrantedFlag + "]< ");
			sb.Append(">ScholarshipAmount [" + ScholarshipAmount.ToString() + "]< ");
			sb.Append(">ScholarshipRenewable [" + ScholarshipRenewable.ToString() + "]< ");
			sb.Append(">ScholarshipRenewableFlag [" + ScholarshipRenewableFlag + "]< ");
			sb.Append(">IsOtherSource [" + IsOtherSource.ToString() + "]< ");
			sb.Append(">IsOtherSourceFlag [" + IsOtherSourceFlag + "]< ");
			sb.Append(">OtherSource [" + OtherSource + "]< ");
			sb.Append(">HighlightedFields [" + HighlightedFields + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
