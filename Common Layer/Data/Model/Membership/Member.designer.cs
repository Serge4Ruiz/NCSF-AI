using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class Member : Model, IModel
	{
		public const string FIELD_USERSOID = "UserSoid";
		public const string FIELD_ADVISORSOID = "AdvisorSoid";
		public const string FIELD_ADVISORNAME = "AdvisorName";
		public const string FIELD_ADVISORPHONENUMBER = "AdvisorPhoneNumber";
		public const string FIELD_ADVISOREMAILADDRESS = "AdvisorEmailAddress";
		public const string FIELD_SCHOOLSOID = "SchoolSoid";
		public const string FIELD_SCHOOLNAME = "SchoolName";
		public const string FIELD_REFERENCE = "Reference";
		public const string FIELD_TYPE = "Type";
		public const string FIELD_NAMEFIRST = "NameFirst";
		public const string FIELD_NAMEMIDDLE = "NameMiddle";
		public const string FIELD_NAMELAST = "NameLast";
		public const string FIELD_NAMEFULL = "NameFull";
		public const string FIELD_BORNON = "BornOn";
		public const string FIELD_BIRTHDAYDATE = "BirthdayDate";
		public const string FIELD_BIRTHPLACE = "BirthPlace";
		public const string FIELD_CITIZENSHIP = "Citizenship";
		public const string FIELD_MARITALSTATUS = "MaritalStatus";
		public const string FIELD_SPOUSENAME = "SpouseName";
		public const string FIELD_BANQUETAREASOID = "BanquetAreaSoid";
		public const string FIELD_BANQUETAREANAME = "BanquetAreaName";
		public const string FIELD_FOUNDATION = "Foundation";
		public const string FIELD_UNIVERSITY = "University";
		public const string FIELD_MAJOR = "Major";
		public const string FIELD_ENTEREDON = "EnteredOn";
		public const string FIELD_ENTEREDDATE = "EnteredDate";
		public const string FIELD_AWARDEDON = "AwardedOn";
		public const string FIELD_AWARDEDDATE = "AwardedDate";
		public const string FIELD_SCHOOLSTATUS = "SchoolStatus";
		public const string FIELD_OCCUPATION = "Occupation";
		public const string FIELD_EXPERTISE = "Expertise";
		public const string FIELD_COMPANY = "Company";
		public const string FIELD_HIGHSCHOOL = "HighSchool";
		public const string FIELD_YEARINCOLLEGE = "YearInCollege";
		public const string FIELD_ADDRESSES = "Addresses";
		public const string FIELD_PHONENUMBERS = "PhoneNumbers";
		public const string FIELD_EMAILADDRESSES = "EmailAddresses";
		public const string FIELD_UNDERACHIEVER = "UnderAchiever";
		public const string FIELD_ISCANDIDATE = "IsCandidate";
		public const string FIELD_ISSTUDENT = "IsStudent";
		public const string FIELD_ISGRADUATED = "IsGraduated";
		public const string FIELD_ISADVISOR = "IsAdvisor";
		public const string FIELD_ISTRUSTEE = "IsTrustee";
		public const string FIELD_ISDONOR = "IsDonor";
		public const string FIELD_ISSTAFF = "IsStaff";
		public const string FIELD_ISINACTIVE = "IsInactive";
		public const string FIELD_SOURCE = "Source";
		public const string FIELD_ERRORS = "Errors";
		public const string FIELD_YEARCHANGEDON = "YearChangedOn";
		public const string FIELD_FOLDERREFERENCE = "FolderReference";
		public const string FIELD_SELECTEDPICTURE = "SelectedPicture";
		public const string FIELD_PICTURES = "Pictures";
		public const string FIELD_STATUSES = "Statuses";
		public const string FIELD_CHECKS = "Checks";
		public const string FIELD_TRANSCRIPTS = "Transcripts";
		public const string FIELD_PROBATIONS = "Probations";
		public const string FIELD_LEAVES = "Leaves";
		public const string FIELD_BANQUETS = "Banquets";
		public const string FIELD_DOCUMENTS = "Documents";
		public const string FIELD_STUDENTS = "Students";
		public const string FIELD_NOTESOIDS = "NoteSoids";
		public const string FIELD_CHANGESOIDS = "ChangeSoids";


		public enum Fields
		{
			UserSoid,
			AdvisorSoid,
			AdvisorName,
			AdvisorPhoneNumber,
			AdvisorEmailAddress,
			SchoolSoid,
			SchoolName,
			Reference,
			Type,
			NameFirst,
			NameMiddle,
			NameLast,
			NameFull,
			BornOn,
			BirthdayDate,
			BirthPlace,
			Citizenship,
			MaritalStatus,
			SpouseName,
			BanquetAreaSoid,
			BanquetAreaName,
			Foundation,
			University,
			Major,
			EnteredOn,
			EnteredDate,
			AwardedOn,
			AwardedDate,
			SchoolStatus,
			Occupation,
			Expertise,
			Company,
			HighSchool,
			YearInCollege,
			Addresses,
			PhoneNumbers,
			EmailAddresses,
			UnderAchiever,
			IsCandidate,
			IsStudent,
			IsGraduated,
			IsAdvisor,
			IsTrustee,
			IsDonor,
			IsStaff,
			IsInactive,
			Source,
			Errors,
			YearChangedOn,
			FolderReference,
			SelectedPicture,
			Pictures,
			Statuses,
			Checks,
			Transcripts,
			Probations,
			Leaves,
			Banquets,
			Documents,
			Students,
			NoteSoids,
			ChangeSoids,

		}

		private List<Address> _addresses;
		private List<PhoneNumber> _phoneNumbers;
		private List<EmailAddress> _emailAddresses;
		private List<string> _errors;
		private List<MemberPicture> _pictures;
		private List<StatusHistory> _statuses;
		private List<MemberCheck> _checks;
		private List<Transcript> _transcripts;
		private List<Probation> _probations;
		private List<Leave> _leaves;
		private List<MemberBanquetAttendance> _banquets;
		private List<MemberDocument> _documents;
		private List<AdvisorStudent> _students;
		private List<string> _noteSoids;
		private List<string> _changeSoids;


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
		public List<Address> Addresses { set { _addresses = value; } get { return _addresses ?? (_addresses = new List<Address>()); } }
		public List<PhoneNumber> PhoneNumbers { set { _phoneNumbers = value; } get { return _phoneNumbers ?? (_phoneNumbers = new List<PhoneNumber>()); } }
		public List<EmailAddress> EmailAddresses { set { _emailAddresses = value; } get { return _emailAddresses ?? (_emailAddresses = new List<EmailAddress>()); } }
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
		public List<string> Errors { set { _errors = value; } get { return _errors ?? (_errors = new List<string>()); } }
		public DateTime? YearChangedOn { set; get; }
		public Guid FolderReference { set; get; }
		public Guid SelectedPicture { set; get; }
		public List<MemberPicture> Pictures { set { _pictures = value; } get { return _pictures ?? (_pictures = new List<MemberPicture>()); } }
		public List<StatusHistory> Statuses { set { _statuses = value; } get { return _statuses ?? (_statuses = new List<StatusHistory>()); } }
		public List<MemberCheck> Checks { set { _checks = value; } get { return _checks ?? (_checks = new List<MemberCheck>()); } }
		public List<Transcript> Transcripts { set { _transcripts = value; } get { return _transcripts ?? (_transcripts = new List<Transcript>()); } }
		public List<Probation> Probations { set { _probations = value; } get { return _probations ?? (_probations = new List<Probation>()); } }
		public List<Leave> Leaves { set { _leaves = value; } get { return _leaves ?? (_leaves = new List<Leave>()); } }
		public List<MemberBanquetAttendance> Banquets { set { _banquets = value; } get { return _banquets ?? (_banquets = new List<MemberBanquetAttendance>()); } }
		public List<MemberDocument> Documents { set { _documents = value; } get { return _documents ?? (_documents = new List<MemberDocument>()); } }
		public List<AdvisorStudent> Students { set { _students = value; } get { return _students ?? (_students = new List<AdvisorStudent>()); } }
		public List<string> NoteSoids { set { _noteSoids = value; } get { return _noteSoids ?? (_noteSoids = new List<string>()); } }
		public List<string> ChangeSoids { set { _changeSoids = value; } get { return _changeSoids ?? (_changeSoids = new List<string>()); } }


		public Member() {
			Reference = Guid.NewGuid();
			FolderReference = Guid.NewGuid();
			SelectedPicture = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "UserSoid": return UserSoid;
				case "AdvisorSoid": return AdvisorSoid;
				case "AdvisorName": return AdvisorName;
				case "AdvisorPhoneNumber": return AdvisorPhoneNumber;
				case "AdvisorEmailAddress": return AdvisorEmailAddress;
				case "SchoolSoid": return SchoolSoid;
				case "SchoolName": return SchoolName;
				case "Reference": return Reference;
				case "Type": return Type;
				case "NameFirst": return NameFirst;
				case "NameMiddle": return NameMiddle;
				case "NameLast": return NameLast;
				case "NameFull": return NameFull;
				case "BornOn": return BornOn;
				case "BirthdayDate": return BirthdayDate;
				case "BirthPlace": return BirthPlace;
				case "Citizenship": return Citizenship;
				case "MaritalStatus": return MaritalStatus;
				case "SpouseName": return SpouseName;
				case "BanquetAreaSoid": return BanquetAreaSoid;
				case "BanquetAreaName": return BanquetAreaName;
				case "Foundation": return Foundation;
				case "University": return University;
				case "Major": return Major;
				case "EnteredOn": return EnteredOn;
				case "EnteredDate": return EnteredDate;
				case "AwardedOn": return AwardedOn;
				case "AwardedDate": return AwardedDate;
				case "SchoolStatus": return SchoolStatus;
				case "Occupation": return Occupation;
				case "Expertise": return Expertise;
				case "Company": return Company;
				case "HighSchool": return HighSchool;
				case "YearInCollege": return YearInCollege;
				case "Addresses": return Addresses;
				case "PhoneNumbers": return PhoneNumbers;
				case "EmailAddresses": return EmailAddresses;
				case "UnderAchiever": return UnderAchiever;
				case "IsCandidate": return IsCandidate;
				case "IsStudent": return IsStudent;
				case "IsGraduated": return IsGraduated;
				case "IsAdvisor": return IsAdvisor;
				case "IsTrustee": return IsTrustee;
				case "IsDonor": return IsDonor;
				case "IsStaff": return IsStaff;
				case "IsInactive": return IsInactive;
				case "Source": return Source;
				case "Errors": return Errors;
				case "YearChangedOn": return YearChangedOn;
				case "FolderReference": return FolderReference;
				case "SelectedPicture": return SelectedPicture;
				case "Pictures": return Pictures;
				case "Statuses": return Statuses;
				case "Checks": return Checks;
				case "Transcripts": return Transcripts;
				case "Probations": return Probations;
				case "Leaves": return Leaves;
				case "Banquets": return Banquets;
				case "Documents": return Documents;
				case "Students": return Students;
				case "NoteSoids": return NoteSoids;
				case "ChangeSoids": return ChangeSoids;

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
					case "UserSoid": _changed = UserSoid != _data; UserSoid = _data; break;
					case "AdvisorSoid": _changed = AdvisorSoid != _data; AdvisorSoid = _data; break;
					case "AdvisorName": _changed = AdvisorName != _data; AdvisorName = _data; break;
					case "AdvisorPhoneNumber": _changed = AdvisorPhoneNumber != _data; AdvisorPhoneNumber = _data; break;
					case "AdvisorEmailAddress": _changed = AdvisorEmailAddress != _data; AdvisorEmailAddress = _data; break;
					case "SchoolSoid": _changed = SchoolSoid != _data; SchoolSoid = _data; break;
					case "SchoolName": _changed = SchoolName != _data; SchoolName = _data; break;

					case "Type": _changed = Type != _data; Type = _data; break;
					case "NameFirst": _changed = NameFirst != _data; NameFirst = _data; break;
					case "NameMiddle": _changed = NameMiddle != _data; NameMiddle = _data; break;
					case "NameLast": _changed = NameLast != _data; NameLast = _data; break;
					case "NameFull": _changed = NameFull != _data; NameFull = _data; break;
					case "BornOn": DateTime dateBornOn = new DateTime(); if (DateTime.TryParse(_data, out dateBornOn)) { _changed = BornOn != dateBornOn; BornOn = dateBornOn; }; break;
					case "BirthdayDate": _changed = BirthdayDate != _data; BirthdayDate = _data; break;
					case "BirthPlace": _changed = BirthPlace != _data; BirthPlace = _data; break;
					case "Citizenship": _changed = Citizenship != _data; Citizenship = _data; break;
					case "MaritalStatus": _changed = MaritalStatus != _data; MaritalStatus = _data; break;
					case "SpouseName": _changed = SpouseName != _data; SpouseName = _data; break;
					case "BanquetAreaSoid": _changed = BanquetAreaSoid != _data; BanquetAreaSoid = _data; break;
					case "BanquetAreaName": _changed = BanquetAreaName != _data; BanquetAreaName = _data; break;
					case "Foundation": _changed = Foundation != _data; Foundation = _data; break;
					case "University": _changed = University != _data; University = _data; break;
					case "Major": _changed = Major != _data; Major = _data; break;
					case "EnteredOn": DateTime dateEnteredOn = new DateTime(); if (DateTime.TryParse(_data, out dateEnteredOn)) { _changed = EnteredOn != dateEnteredOn; EnteredOn = dateEnteredOn; }; break;
					case "EnteredDate": _changed = EnteredDate != _data; EnteredDate = _data; break;
					case "AwardedOn": DateTime dateAwardedOn = new DateTime(); if (DateTime.TryParse(_data, out dateAwardedOn)) { _changed = AwardedOn != dateAwardedOn; AwardedOn = dateAwardedOn; }; break;
					case "AwardedDate": _changed = AwardedDate != _data; AwardedDate = _data; break;
					case "SchoolStatus": _changed = SchoolStatus != _data; SchoolStatus = _data; break;
					case "Occupation": _changed = Occupation != _data; Occupation = _data; break;
					case "Expertise": _changed = Expertise != _data; Expertise = _data; break;
					case "Company": _changed = Company != _data; Company = _data; break;
					case "HighSchool": _changed = HighSchool != _data; HighSchool = _data; break;
					case "YearInCollege": _changed = YearInCollege != _data; YearInCollege = _data; break;
					case "UnderAchiever": bool bUnderAchiever = false; if (bool.TryParse(_data, out bUnderAchiever)) {  _changed = UnderAchiever != bUnderAchiever; UnderAchiever = bUnderAchiever; }; break;
					case "IsCandidate": bool bIsCandidate = false; if (bool.TryParse(_data, out bIsCandidate)) {  _changed = IsCandidate != bIsCandidate; IsCandidate = bIsCandidate; }; break;
					case "IsStudent": bool bIsStudent = false; if (bool.TryParse(_data, out bIsStudent)) {  _changed = IsStudent != bIsStudent; IsStudent = bIsStudent; }; break;
					case "IsGraduated": bool bIsGraduated = false; if (bool.TryParse(_data, out bIsGraduated)) {  _changed = IsGraduated != bIsGraduated; IsGraduated = bIsGraduated; }; break;
					case "IsAdvisor": bool bIsAdvisor = false; if (bool.TryParse(_data, out bIsAdvisor)) {  _changed = IsAdvisor != bIsAdvisor; IsAdvisor = bIsAdvisor; }; break;
					case "IsTrustee": bool bIsTrustee = false; if (bool.TryParse(_data, out bIsTrustee)) {  _changed = IsTrustee != bIsTrustee; IsTrustee = bIsTrustee; }; break;
					case "IsDonor": bool bIsDonor = false; if (bool.TryParse(_data, out bIsDonor)) {  _changed = IsDonor != bIsDonor; IsDonor = bIsDonor; }; break;
					case "IsStaff": bool bIsStaff = false; if (bool.TryParse(_data, out bIsStaff)) {  _changed = IsStaff != bIsStaff; IsStaff = bIsStaff; }; break;
					case "IsInactive": bool bIsInactive = false; if (bool.TryParse(_data, out bIsInactive)) {  _changed = IsInactive != bIsInactive; IsInactive = bIsInactive; }; break;
					case "Source": _changed = Source != _data; Source = _data; break;
					case "YearChangedOn": DateTime dateYearChangedOn = new DateTime(); if (DateTime.TryParse(_data, out dateYearChangedOn)) { _changed = YearChangedOn != dateYearChangedOn; YearChangedOn = dateYearChangedOn; }; break;



				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 21;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("UserSoid ".PadRight(fieldNameMaxWidth, '.') + " " + UserSoid);
			sb.AppendLine("AdvisorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorSoid);
			sb.AppendLine("AdvisorName ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorName);
			sb.AppendLine("AdvisorPhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorPhoneNumber);
			sb.AppendLine("AdvisorEmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorEmailAddress);
			sb.AppendLine("SchoolSoid ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolSoid);
			sb.AppendLine("SchoolName ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolName);
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference.ToString());
			sb.AppendLine("Type ".PadRight(fieldNameMaxWidth, '.') + " " + Type);
			sb.AppendLine("NameFirst ".PadRight(fieldNameMaxWidth, '.') + " " + NameFirst);
			sb.AppendLine("NameMiddle ".PadRight(fieldNameMaxWidth, '.') + " " + NameMiddle);
			sb.AppendLine("NameLast ".PadRight(fieldNameMaxWidth, '.') + " " + NameLast);
			sb.AppendLine("NameFull ".PadRight(fieldNameMaxWidth, '.') + " " + NameFull);
			sb.AppendLine("BornOn ".PadRight(fieldNameMaxWidth, '.') + " " + BornOn.ToString());
			sb.AppendLine("BirthdayDate ".PadRight(fieldNameMaxWidth, '.') + " " + BirthdayDate);
			sb.AppendLine("BirthPlace ".PadRight(fieldNameMaxWidth, '.') + " " + BirthPlace);
			sb.AppendLine("Citizenship ".PadRight(fieldNameMaxWidth, '.') + " " + Citizenship);
			sb.AppendLine("MaritalStatus ".PadRight(fieldNameMaxWidth, '.') + " " + MaritalStatus);
			sb.AppendLine("SpouseName ".PadRight(fieldNameMaxWidth, '.') + " " + SpouseName);
			sb.AppendLine("BanquetAreaSoid ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAreaSoid);
			sb.AppendLine("BanquetAreaName ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAreaName);
			sb.AppendLine("Foundation ".PadRight(fieldNameMaxWidth, '.') + " " + Foundation);
			sb.AppendLine("University ".PadRight(fieldNameMaxWidth, '.') + " " + University);
			sb.AppendLine("Major ".PadRight(fieldNameMaxWidth, '.') + " " + Major);
			sb.AppendLine("EnteredOn ".PadRight(fieldNameMaxWidth, '.') + " " + EnteredOn.ToString());
			sb.AppendLine("EnteredDate ".PadRight(fieldNameMaxWidth, '.') + " " + EnteredDate);
			sb.AppendLine("AwardedOn ".PadRight(fieldNameMaxWidth, '.') + " " + AwardedOn.ToString());
			sb.AppendLine("AwardedDate ".PadRight(fieldNameMaxWidth, '.') + " " + AwardedDate);
			sb.AppendLine("SchoolStatus ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolStatus);
			sb.AppendLine("Occupation ".PadRight(fieldNameMaxWidth, '.') + " " + Occupation);
			sb.AppendLine("Expertise ".PadRight(fieldNameMaxWidth, '.') + " " + Expertise);
			sb.AppendLine("Company ".PadRight(fieldNameMaxWidth, '.') + " " + Company);
			sb.AppendLine("HighSchool ".PadRight(fieldNameMaxWidth, '.') + " " + HighSchool);
			sb.AppendLine("YearInCollege ".PadRight(fieldNameMaxWidth, '.') + " " + YearInCollege);
			sb.AppendLine("Addresses ".PadRight(fieldNameMaxWidth, '.') + " " + Addresses.Count() + " items");
			sb.AppendLine("PhoneNumbers ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumbers.Count() + " items");
			sb.AppendLine("EmailAddresses ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddresses.Count() + " items");
			sb.AppendLine("UnderAchiever ".PadRight(fieldNameMaxWidth, '.') + " " + UnderAchiever.ToString());
			sb.AppendLine("IsCandidate ".PadRight(fieldNameMaxWidth, '.') + " " + IsCandidate.ToString());
			sb.AppendLine("IsStudent ".PadRight(fieldNameMaxWidth, '.') + " " + IsStudent.ToString());
			sb.AppendLine("IsGraduated ".PadRight(fieldNameMaxWidth, '.') + " " + IsGraduated.ToString());
			sb.AppendLine("IsAdvisor ".PadRight(fieldNameMaxWidth, '.') + " " + IsAdvisor.ToString());
			sb.AppendLine("IsTrustee ".PadRight(fieldNameMaxWidth, '.') + " " + IsTrustee.ToString());
			sb.AppendLine("IsDonor ".PadRight(fieldNameMaxWidth, '.') + " " + IsDonor.ToString());
			sb.AppendLine("IsStaff ".PadRight(fieldNameMaxWidth, '.') + " " + IsStaff.ToString());
			sb.AppendLine("IsInactive ".PadRight(fieldNameMaxWidth, '.') + " " + IsInactive.ToString());
			sb.AppendLine("Source ".PadRight(fieldNameMaxWidth, '.') + " " + Source);
			sb.AppendLine("Errors ".PadRight(fieldNameMaxWidth, '.') + " " + Errors.Count() + " items");
			sb.AppendLine("YearChangedOn ".PadRight(fieldNameMaxWidth, '.') + " " + YearChangedOn.ToString());
			sb.AppendLine("FolderReference ".PadRight(fieldNameMaxWidth, '.') + " " + FolderReference.ToString());
			sb.AppendLine("SelectedPicture ".PadRight(fieldNameMaxWidth, '.') + " " + SelectedPicture.ToString());
			sb.AppendLine("Pictures ".PadRight(fieldNameMaxWidth, '.') + " " + Pictures.Count() + " items");
			sb.AppendLine("Statuses ".PadRight(fieldNameMaxWidth, '.') + " " + Statuses.Count() + " items");
			sb.AppendLine("Checks ".PadRight(fieldNameMaxWidth, '.') + " " + Checks.Count() + " items");
			sb.AppendLine("Transcripts ".PadRight(fieldNameMaxWidth, '.') + " " + Transcripts.Count() + " items");
			sb.AppendLine("Probations ".PadRight(fieldNameMaxWidth, '.') + " " + Probations.Count() + " items");
			sb.AppendLine("Leaves ".PadRight(fieldNameMaxWidth, '.') + " " + Leaves.Count() + " items");
			sb.AppendLine("Banquets ".PadRight(fieldNameMaxWidth, '.') + " " + Banquets.Count() + " items");
			sb.AppendLine("Documents ".PadRight(fieldNameMaxWidth, '.') + " " + Documents.Count() + " items");
			sb.AppendLine("Students ".PadRight(fieldNameMaxWidth, '.') + " " + Students.Count() + " items");
			sb.AppendLine("NoteSoids ".PadRight(fieldNameMaxWidth, '.') + " " + NoteSoids.Count() + " items");
			sb.AppendLine("ChangeSoids ".PadRight(fieldNameMaxWidth, '.') + " " + ChangeSoids.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">UserSoid [" + UserSoid + "]< ");
			sb.Append(">AdvisorSoid [" + AdvisorSoid + "]< ");
			sb.Append(">AdvisorName [" + AdvisorName + "]< ");
			sb.Append(">AdvisorPhoneNumber [" + AdvisorPhoneNumber + "]< ");
			sb.Append(">AdvisorEmailAddress [" + AdvisorEmailAddress + "]< ");
			sb.Append(">SchoolSoid [" + SchoolSoid + "]< ");
			sb.Append(">SchoolName [" + SchoolName + "]< ");
			sb.Append(">Reference [" + Reference.ToString() + "]< ");
			sb.Append(">Type [" + Type + "]< ");
			sb.Append(">NameFirst [" + NameFirst + "]< ");
			sb.Append(">NameMiddle [" + NameMiddle + "]< ");
			sb.Append(">NameLast [" + NameLast + "]< ");
			sb.Append(">NameFull [" + NameFull + "]< ");
			sb.Append(">BornOn [" + BornOn.ToString() + "]< ");
			sb.Append(">BirthdayDate [" + BirthdayDate + "]< ");
			sb.Append(">BirthPlace [" + BirthPlace + "]< ");
			sb.Append(">Citizenship [" + Citizenship + "]< ");
			sb.Append(">MaritalStatus [" + MaritalStatus + "]< ");
			sb.Append(">SpouseName [" + SpouseName + "]< ");
			sb.Append(">BanquetAreaSoid [" + BanquetAreaSoid + "]< ");
			sb.Append(">BanquetAreaName [" + BanquetAreaName + "]< ");
			sb.Append(">Foundation [" + Foundation + "]< ");
			sb.Append(">University [" + University + "]< ");
			sb.Append(">Major [" + Major + "]< ");
			sb.Append(">EnteredOn [" + EnteredOn.ToString() + "]< ");
			sb.Append(">EnteredDate [" + EnteredDate + "]< ");
			sb.Append(">AwardedOn [" + AwardedOn.ToString() + "]< ");
			sb.Append(">AwardedDate [" + AwardedDate + "]< ");
			sb.Append(">SchoolStatus [" + SchoolStatus + "]< ");
			sb.Append(">Occupation [" + Occupation + "]< ");
			sb.Append(">Expertise [" + Expertise + "]< ");
			sb.Append(">Company [" + Company + "]< ");
			sb.Append(">HighSchool [" + HighSchool + "]< ");
			sb.Append(">YearInCollege [" + YearInCollege + "]< ");
			sb.Append(">Addresses [" + Addresses.Count() + " items]< ");
			sb.Append(">PhoneNumbers [" + PhoneNumbers.Count() + " items]< ");
			sb.Append(">EmailAddresses [" + EmailAddresses.Count() + " items]< ");
			sb.Append(">UnderAchiever [" + UnderAchiever.ToString() + "]< ");
			sb.Append(">IsCandidate [" + IsCandidate.ToString() + "]< ");
			sb.Append(">IsStudent [" + IsStudent.ToString() + "]< ");
			sb.Append(">IsGraduated [" + IsGraduated.ToString() + "]< ");
			sb.Append(">IsAdvisor [" + IsAdvisor.ToString() + "]< ");
			sb.Append(">IsTrustee [" + IsTrustee.ToString() + "]< ");
			sb.Append(">IsDonor [" + IsDonor.ToString() + "]< ");
			sb.Append(">IsStaff [" + IsStaff.ToString() + "]< ");
			sb.Append(">IsInactive [" + IsInactive.ToString() + "]< ");
			sb.Append(">Source [" + Source + "]< ");
			sb.Append(">Errors [" + Errors.Count() + " items]< ");
			sb.Append(">YearChangedOn [" + YearChangedOn.ToString() + "]< ");
			sb.Append(">FolderReference [" + FolderReference.ToString() + "]< ");
			sb.Append(">SelectedPicture [" + SelectedPicture.ToString() + "]< ");
			sb.Append(">Pictures [" + Pictures.Count() + " items]< ");
			sb.Append(">Statuses [" + Statuses.Count() + " items]< ");
			sb.Append(">Checks [" + Checks.Count() + " items]< ");
			sb.Append(">Transcripts [" + Transcripts.Count() + " items]< ");
			sb.Append(">Probations [" + Probations.Count() + " items]< ");
			sb.Append(">Leaves [" + Leaves.Count() + " items]< ");
			sb.Append(">Banquets [" + Banquets.Count() + " items]< ");
			sb.Append(">Documents [" + Documents.Count() + " items]< ");
			sb.Append(">Students [" + Students.Count() + " items]< ");
			sb.Append(">NoteSoids [" + NoteSoids.Count() + " items]< ");
			sb.Append(">ChangeSoids [" + ChangeSoids.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
