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
	public partial class MemberCache : Model, IModel
	{
		public const string FIELD_TYPE = "Type";
		public const string FIELD_NAMEFULL = "NameFull";
		public const string FIELD_ADVISORNAME = "AdvisorName";
		public const string FIELD_FOUNDATION = "Foundation";
		public const string FIELD_BANQUETAREANAME = "BanquetAreaName";
		public const string FIELD_UNIVERSITY = "University";
		public const string FIELD_YEARINCOLLEGE = "YearInCollege";
		public const string FIELD_AWARDEDON = "AwardedOn";
		public const string FIELD_ISCANDIDATE = "IsCandidate";
		public const string FIELD_ISSTUDENT = "IsStudent";
		public const string FIELD_ISGRADUATED = "IsGraduated";
		public const string FIELD_ISADVISOR = "IsAdvisor";
		public const string FIELD_ISTRUSTEE = "IsTrustee";
		public const string FIELD_ISDONOR = "IsDonor";
		public const string FIELD_ISSTAFF = "IsStaff";
		public const string FIELD_ISINACTIVE = "IsInactive";
		public const string FIELD_ONPROBATION = "OnProbation";
		public const string FIELD_ONLEAVE = "OnLeave";


		public enum Fields
		{
			Type,
			NameFull,
			AdvisorName,
			Foundation,
			BanquetAreaName,
			University,
			YearInCollege,
			AwardedOn,
			IsCandidate,
			IsStudent,
			IsGraduated,
			IsAdvisor,
			IsTrustee,
			IsDonor,
			IsStaff,
			IsInactive,
			OnProbation,
			OnLeave,

		}



		public string Type { set; get; }
		public string NameFull { set; get; }
		public string AdvisorName { set; get; }
		public string Foundation { set; get; }
		public string BanquetAreaName { set; get; }
		public string University { set; get; }
		public string YearInCollege { set; get; }
		public DateTime AwardedOn { set; get; }
		public bool IsCandidate { set; get; }
		public bool IsStudent { set; get; }
		public bool IsGraduated { set; get; }
		public bool IsAdvisor { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsDonor { set; get; }
		public bool IsStaff { set; get; }
		public bool IsInactive { set; get; }
		public bool OnProbation { set; get; }
		public bool OnLeave { set; get; }


		public MemberCache() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Type": return Type;
				case "NameFull": return NameFull;
				case "AdvisorName": return AdvisorName;
				case "Foundation": return Foundation;
				case "BanquetAreaName": return BanquetAreaName;
				case "University": return University;
				case "YearInCollege": return YearInCollege;
				case "AwardedOn": return AwardedOn;
				case "IsCandidate": return IsCandidate;
				case "IsStudent": return IsStudent;
				case "IsGraduated": return IsGraduated;
				case "IsAdvisor": return IsAdvisor;
				case "IsTrustee": return IsTrustee;
				case "IsDonor": return IsDonor;
				case "IsStaff": return IsStaff;
				case "IsInactive": return IsInactive;
				case "OnProbation": return OnProbation;
				case "OnLeave": return OnLeave;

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
					case "Type": _changed = Type != _data; Type = _data; break;
					case "NameFull": _changed = NameFull != _data; NameFull = _data; break;
					case "AdvisorName": _changed = AdvisorName != _data; AdvisorName = _data; break;
					case "Foundation": _changed = Foundation != _data; Foundation = _data; break;
					case "BanquetAreaName": _changed = BanquetAreaName != _data; BanquetAreaName = _data; break;
					case "University": _changed = University != _data; University = _data; break;
					case "YearInCollege": _changed = YearInCollege != _data; YearInCollege = _data; break;
					case "AwardedOn": DateTime dateAwardedOn = new DateTime(); if (DateTime.TryParse(_data, out dateAwardedOn)) { _changed = AwardedOn != dateAwardedOn; AwardedOn = dateAwardedOn; }; break;
					case "IsCandidate": bool bIsCandidate = false; if (bool.TryParse(_data, out bIsCandidate)) {  _changed = IsCandidate != bIsCandidate; IsCandidate = bIsCandidate; }; break;
					case "IsStudent": bool bIsStudent = false; if (bool.TryParse(_data, out bIsStudent)) {  _changed = IsStudent != bIsStudent; IsStudent = bIsStudent; }; break;
					case "IsGraduated": bool bIsGraduated = false; if (bool.TryParse(_data, out bIsGraduated)) {  _changed = IsGraduated != bIsGraduated; IsGraduated = bIsGraduated; }; break;
					case "IsAdvisor": bool bIsAdvisor = false; if (bool.TryParse(_data, out bIsAdvisor)) {  _changed = IsAdvisor != bIsAdvisor; IsAdvisor = bIsAdvisor; }; break;
					case "IsTrustee": bool bIsTrustee = false; if (bool.TryParse(_data, out bIsTrustee)) {  _changed = IsTrustee != bIsTrustee; IsTrustee = bIsTrustee; }; break;
					case "IsDonor": bool bIsDonor = false; if (bool.TryParse(_data, out bIsDonor)) {  _changed = IsDonor != bIsDonor; IsDonor = bIsDonor; }; break;
					case "IsStaff": bool bIsStaff = false; if (bool.TryParse(_data, out bIsStaff)) {  _changed = IsStaff != bIsStaff; IsStaff = bIsStaff; }; break;
					case "IsInactive": bool bIsInactive = false; if (bool.TryParse(_data, out bIsInactive)) {  _changed = IsInactive != bIsInactive; IsInactive = bIsInactive; }; break;
					case "OnProbation": bool bOnProbation = false; if (bool.TryParse(_data, out bOnProbation)) {  _changed = OnProbation != bOnProbation; OnProbation = bOnProbation; }; break;
					case "OnLeave": bool bOnLeave = false; if (bool.TryParse(_data, out bOnLeave)) {  _changed = OnLeave != bOnLeave; OnLeave = bOnLeave; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 17;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Type ".PadRight(fieldNameMaxWidth, '.') + " " + Type);
			sb.AppendLine("NameFull ".PadRight(fieldNameMaxWidth, '.') + " " + NameFull);
			sb.AppendLine("AdvisorName ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorName);
			sb.AppendLine("Foundation ".PadRight(fieldNameMaxWidth, '.') + " " + Foundation);
			sb.AppendLine("BanquetAreaName ".PadRight(fieldNameMaxWidth, '.') + " " + BanquetAreaName);
			sb.AppendLine("University ".PadRight(fieldNameMaxWidth, '.') + " " + University);
			sb.AppendLine("YearInCollege ".PadRight(fieldNameMaxWidth, '.') + " " + YearInCollege);
			sb.AppendLine("AwardedOn ".PadRight(fieldNameMaxWidth, '.') + " " + AwardedOn.ToString());
			sb.AppendLine("IsCandidate ".PadRight(fieldNameMaxWidth, '.') + " " + IsCandidate.ToString());
			sb.AppendLine("IsStudent ".PadRight(fieldNameMaxWidth, '.') + " " + IsStudent.ToString());
			sb.AppendLine("IsGraduated ".PadRight(fieldNameMaxWidth, '.') + " " + IsGraduated.ToString());
			sb.AppendLine("IsAdvisor ".PadRight(fieldNameMaxWidth, '.') + " " + IsAdvisor.ToString());
			sb.AppendLine("IsTrustee ".PadRight(fieldNameMaxWidth, '.') + " " + IsTrustee.ToString());
			sb.AppendLine("IsDonor ".PadRight(fieldNameMaxWidth, '.') + " " + IsDonor.ToString());
			sb.AppendLine("IsStaff ".PadRight(fieldNameMaxWidth, '.') + " " + IsStaff.ToString());
			sb.AppendLine("IsInactive ".PadRight(fieldNameMaxWidth, '.') + " " + IsInactive.ToString());
			sb.AppendLine("OnProbation ".PadRight(fieldNameMaxWidth, '.') + " " + OnProbation.ToString());
			sb.AppendLine("OnLeave ".PadRight(fieldNameMaxWidth, '.') + " " + OnLeave.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Type [" + Type + "]< ");
			sb.Append(">NameFull [" + NameFull + "]< ");
			sb.Append(">AdvisorName [" + AdvisorName + "]< ");
			sb.Append(">Foundation [" + Foundation + "]< ");
			sb.Append(">BanquetAreaName [" + BanquetAreaName + "]< ");
			sb.Append(">University [" + University + "]< ");
			sb.Append(">YearInCollege [" + YearInCollege + "]< ");
			sb.Append(">AwardedOn [" + AwardedOn.ToString() + "]< ");
			sb.Append(">IsCandidate [" + IsCandidate.ToString() + "]< ");
			sb.Append(">IsStudent [" + IsStudent.ToString() + "]< ");
			sb.Append(">IsGraduated [" + IsGraduated.ToString() + "]< ");
			sb.Append(">IsAdvisor [" + IsAdvisor.ToString() + "]< ");
			sb.Append(">IsTrustee [" + IsTrustee.ToString() + "]< ");
			sb.Append(">IsDonor [" + IsDonor.ToString() + "]< ");
			sb.Append(">IsStaff [" + IsStaff.ToString() + "]< ");
			sb.Append(">IsInactive [" + IsInactive.ToString() + "]< ");
			sb.Append(">OnProbation [" + OnProbation.ToString() + "]< ");
			sb.Append(">OnLeave [" + OnLeave.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
