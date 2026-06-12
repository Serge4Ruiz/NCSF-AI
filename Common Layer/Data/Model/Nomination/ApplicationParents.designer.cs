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
	public partial class ApplicationParents : Model, IModel
	{
		public const string FIELD_PARENTMARITALSTATUS = "ParentMaritalStatus";
		public const string FIELD_FATHERRELATIONSHIP = "FatherRelationship";
		public const string FIELD_FATHERNAME = "FatherName";
		public const string FIELD_FATHERBIRTHPLACE = "FatherBirthPlace";
		public const string FIELD_FATHERISUS = "FatherIsUS";
		public const string FIELD_FATHERCITIZENSHIP = "FatherCitizenship";
		public const string FIELD_FATHERADDRSTREET = "FatherAddrStreet";
		public const string FIELD_FATHERADDRCITY = "FatherAddrCity";
		public const string FIELD_FATHERADDRSTATE = "FatherAddrState";
		public const string FIELD_FATHERADDRZIP = "FatherAddrZip";
		public const string FIELD_FATHERPHONENUMBER = "FatherPhoneNumber";
		public const string FIELD_FATHERPROFESSION = "FatherProfession";
		public const string FIELD_FATHERAGI = "FatherAGI";
		public const string FIELD_FATHERSUPPORTS = "FatherSupports";
		public const string FIELD_FATHERSUPPORTFLAG = "FatherSupportFlag";
		public const string FIELD_FATHERSUPPORTAMOUNT = "FatherSupportAmount";
		public const string FIELD_MOTHERRELATIONSHIP = "MotherRelationship";
		public const string FIELD_MOTHERNAME = "MotherName";
		public const string FIELD_MOTHERBIRTHPLACE = "MotherBirthPlace";
		public const string FIELD_MOTHERISUS = "MotherIsUS";
		public const string FIELD_MOTHERCITIZENSHIP = "MotherCitizenship";
		public const string FIELD_MOTHERADDRSTREET = "MotherAddrStreet";
		public const string FIELD_MOTHERADDRCITY = "MotherAddrCity";
		public const string FIELD_MOTHERADDRSTATE = "MotherAddrState";
		public const string FIELD_MOTHERADDRZIP = "MotherAddrZip";
		public const string FIELD_MOTHERPHONENUMBER = "MotherPhoneNumber";
		public const string FIELD_MOTHERPROFESSION = "MotherProfession";
		public const string FIELD_MOTHERAGI = "MotherAGI";
		public const string FIELD_MOTHERSUPPORTS = "MotherSupports";
		public const string FIELD_MOTHERSUPPORTFLAG = "MotherSupportFlag";
		public const string FIELD_MOTHERSUPPORTAMOUNT = "MotherSupportAmount";
		public const string FIELD_JOINTAGI = "JointAGI";
		public const string FIELD_MOINCWELFARE = "MoIncWelfare";
		public const string FIELD_MOINCAFDC = "MoIncAFDC";
		public const string FIELD_MOINCPENSION = "MoIncPension";
		public const string FIELD_MOINCINVESTMENTS = "MoIncInvestments";
		public const string FIELD_MOINCWORKERCOMP = "MoIncWorkerComp";
		public const string FIELD_MOINCCHILDSUPPORT = "MoIncChildSupport";
		public const string FIELD_MOINCOTHER = "MoIncOther";
		public const string FIELD_MOINOTHERDETAIL = "MoInOtherDetail";
		public const string FIELD_HOMESTATUS = "HomeStatus";
		public const string FIELD_RENTOROWN = "RentOrOwn";
		public const string FIELD_HOMEVALUE = "HomeValue";
		public const string FIELD_MORTGAGE = "Mortgage";
		public const string FIELD_YEARLYCONTRIBUTION = "YearlyContribution";
		public const string FIELD_NEEDCOMMENT = "NeedComment";
		public const string FIELD_FATHERSIGNED = "FatherSigned";
		public const string FIELD_FATHERSIGNFLAG = "FatherSignFlag";
		public const string FIELD_FATHERSIGNEDNAME = "FatherSignedName";
		public const string FIELD_FATHERSIGNDATE = "FatherSignDate";
		public const string FIELD_FATHERDATE = "FatherDate";
		public const string FIELD_MOTHERSIGNED = "MotherSigned";
		public const string FIELD_MOTHERSIGNFLAG = "MotherSignFlag";
		public const string FIELD_MOTHERSIGNEDNAME = "MotherSignedName";
		public const string FIELD_MOTHERSIGNDATE = "MotherSignDate";
		public const string FIELD_MOTHERDATE = "MotherDate";


		public enum Fields
		{
			ParentMaritalStatus,
			FatherRelationship,
			FatherName,
			FatherBirthPlace,
			FatherIsUS,
			FatherCitizenship,
			FatherAddrStreet,
			FatherAddrCity,
			FatherAddrState,
			FatherAddrZip,
			FatherPhoneNumber,
			FatherProfession,
			FatherAGI,
			FatherSupports,
			FatherSupportFlag,
			FatherSupportAmount,
			MotherRelationship,
			MotherName,
			MotherBirthPlace,
			MotherIsUS,
			MotherCitizenship,
			MotherAddrStreet,
			MotherAddrCity,
			MotherAddrState,
			MotherAddrZip,
			MotherPhoneNumber,
			MotherProfession,
			MotherAGI,
			MotherSupports,
			MotherSupportFlag,
			MotherSupportAmount,
			JointAGI,
			MoIncWelfare,
			MoIncAFDC,
			MoIncPension,
			MoIncInvestments,
			MoIncWorkerComp,
			MoIncChildSupport,
			MoIncOther,
			MoInOtherDetail,
			HomeStatus,
			RentOrOwn,
			HomeValue,
			Mortgage,
			YearlyContribution,
			NeedComment,
			FatherSigned,
			FatherSignFlag,
			FatherSignedName,
			FatherSignDate,
			FatherDate,
			MotherSigned,
			MotherSignFlag,
			MotherSignedName,
			MotherSignDate,
			MotherDate,

		}



		public string ParentMaritalStatus { set; get; }
		public string FatherRelationship { set; get; }
		public string FatherName { set; get; }
		public string FatherBirthPlace { set; get; }
		public bool FatherIsUS { set; get; }
		public string FatherCitizenship { set; get; }
		public string FatherAddrStreet { set; get; }
		public string FatherAddrCity { set; get; }
		public string FatherAddrState { set; get; }
		public string FatherAddrZip { set; get; }
		public string FatherPhoneNumber { set; get; }
		public string FatherProfession { set; get; }
		public float FatherAGI { set; get; }
		public bool FatherSupports { set; get; }
		public string FatherSupportFlag { set; get; }
		public float FatherSupportAmount { set; get; }
		public string MotherRelationship { set; get; }
		public string MotherName { set; get; }
		public string MotherBirthPlace { set; get; }
		public bool MotherIsUS { set; get; }
		public string MotherCitizenship { set; get; }
		public string MotherAddrStreet { set; get; }
		public string MotherAddrCity { set; get; }
		public string MotherAddrState { set; get; }
		public string MotherAddrZip { set; get; }
		public string MotherPhoneNumber { set; get; }
		public string MotherProfession { set; get; }
		public float MotherAGI { set; get; }
		public bool MotherSupports { set; get; }
		public string MotherSupportFlag { set; get; }
		public float MotherSupportAmount { set; get; }
		public float JointAGI { set; get; }
		public float MoIncWelfare { set; get; }
		public float MoIncAFDC { set; get; }
		public float MoIncPension { set; get; }
		public float MoIncInvestments { set; get; }
		public float MoIncWorkerComp { set; get; }
		public float MoIncChildSupport { set; get; }
		public float MoIncOther { set; get; }
		public string MoInOtherDetail { set; get; }
		public string HomeStatus { set; get; }
		public string RentOrOwn { set; get; }
		public float HomeValue { set; get; }
		public float Mortgage { set; get; }
		public float YearlyContribution { set; get; }
		public string NeedComment { set; get; }
		public bool FatherSigned { set; get; }
		public string FatherSignFlag { set; get; }
		public string FatherSignedName { set; get; }
		public string FatherSignDate { set; get; }
		public DateTime? FatherDate { set; get; }
		public bool MotherSigned { set; get; }
		public string MotherSignFlag { set; get; }
		public string MotherSignedName { set; get; }
		public string MotherSignDate { set; get; }
		public DateTime? MotherDate { set; get; }


		public ApplicationParents() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "ParentMaritalStatus": return ParentMaritalStatus;
				case "FatherRelationship": return FatherRelationship;
				case "FatherName": return FatherName;
				case "FatherBirthPlace": return FatherBirthPlace;
				case "FatherIsUS": return FatherIsUS;
				case "FatherCitizenship": return FatherCitizenship;
				case "FatherAddrStreet": return FatherAddrStreet;
				case "FatherAddrCity": return FatherAddrCity;
				case "FatherAddrState": return FatherAddrState;
				case "FatherAddrZip": return FatherAddrZip;
				case "FatherPhoneNumber": return FatherPhoneNumber;
				case "FatherProfession": return FatherProfession;
				case "FatherAGI": return FatherAGI;
				case "FatherSupports": return FatherSupports;
				case "FatherSupportFlag": return FatherSupportFlag;
				case "FatherSupportAmount": return FatherSupportAmount;
				case "MotherRelationship": return MotherRelationship;
				case "MotherName": return MotherName;
				case "MotherBirthPlace": return MotherBirthPlace;
				case "MotherIsUS": return MotherIsUS;
				case "MotherCitizenship": return MotherCitizenship;
				case "MotherAddrStreet": return MotherAddrStreet;
				case "MotherAddrCity": return MotherAddrCity;
				case "MotherAddrState": return MotherAddrState;
				case "MotherAddrZip": return MotherAddrZip;
				case "MotherPhoneNumber": return MotherPhoneNumber;
				case "MotherProfession": return MotherProfession;
				case "MotherAGI": return MotherAGI;
				case "MotherSupports": return MotherSupports;
				case "MotherSupportFlag": return MotherSupportFlag;
				case "MotherSupportAmount": return MotherSupportAmount;
				case "JointAGI": return JointAGI;
				case "MoIncWelfare": return MoIncWelfare;
				case "MoIncAFDC": return MoIncAFDC;
				case "MoIncPension": return MoIncPension;
				case "MoIncInvestments": return MoIncInvestments;
				case "MoIncWorkerComp": return MoIncWorkerComp;
				case "MoIncChildSupport": return MoIncChildSupport;
				case "MoIncOther": return MoIncOther;
				case "MoInOtherDetail": return MoInOtherDetail;
				case "HomeStatus": return HomeStatus;
				case "RentOrOwn": return RentOrOwn;
				case "HomeValue": return HomeValue;
				case "Mortgage": return Mortgage;
				case "YearlyContribution": return YearlyContribution;
				case "NeedComment": return NeedComment;
				case "FatherSigned": return FatherSigned;
				case "FatherSignFlag": return FatherSignFlag;
				case "FatherSignedName": return FatherSignedName;
				case "FatherSignDate": return FatherSignDate;
				case "FatherDate": return FatherDate;
				case "MotherSigned": return MotherSigned;
				case "MotherSignFlag": return MotherSignFlag;
				case "MotherSignedName": return MotherSignedName;
				case "MotherSignDate": return MotherSignDate;
				case "MotherDate": return MotherDate;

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
					case "ParentMaritalStatus": _changed = ParentMaritalStatus != _data; ParentMaritalStatus = _data; break;
					case "FatherRelationship": _changed = FatherRelationship != _data; FatherRelationship = _data; break;
					case "FatherName": _changed = FatherName != _data; FatherName = _data; break;
					case "FatherBirthPlace": _changed = FatherBirthPlace != _data; FatherBirthPlace = _data; break;
					case "FatherIsUS": bool bFatherIsUS = false; if (bool.TryParse(_data, out bFatherIsUS)) {  _changed = FatherIsUS != bFatherIsUS; FatherIsUS = bFatherIsUS; }; break;
					case "FatherCitizenship": _changed = FatherCitizenship != _data; FatherCitizenship = _data; break;
					case "FatherAddrStreet": _changed = FatherAddrStreet != _data; FatherAddrStreet = _data; break;
					case "FatherAddrCity": _changed = FatherAddrCity != _data; FatherAddrCity = _data; break;
					case "FatherAddrState": _changed = FatherAddrState != _data; FatherAddrState = _data; break;
					case "FatherAddrZip": _changed = FatherAddrZip != _data; FatherAddrZip = _data; break;
					case "FatherPhoneNumber": _changed = FatherPhoneNumber != _data; FatherPhoneNumber = _data; break;
					case "FatherProfession": _changed = FatherProfession != _data; FatherProfession = _data; break;
					case "FatherAGI": float fFatherAGI = 0f; if (float.TryParse(_data, out fFatherAGI)) { _changed = FatherAGI != fFatherAGI; FatherAGI = fFatherAGI; }; break;
					case "FatherSupports": bool bFatherSupports = false; if (bool.TryParse(_data, out bFatherSupports)) {  _changed = FatherSupports != bFatherSupports; FatherSupports = bFatherSupports; }; break;
					case "FatherSupportFlag": _changed = FatherSupportFlag != _data; FatherSupportFlag = _data; break;
					case "FatherSupportAmount": float fFatherSupportAmount = 0f; if (float.TryParse(_data, out fFatherSupportAmount)) { _changed = FatherSupportAmount != fFatherSupportAmount; FatherSupportAmount = fFatherSupportAmount; }; break;
					case "MotherRelationship": _changed = MotherRelationship != _data; MotherRelationship = _data; break;
					case "MotherName": _changed = MotherName != _data; MotherName = _data; break;
					case "MotherBirthPlace": _changed = MotherBirthPlace != _data; MotherBirthPlace = _data; break;
					case "MotherIsUS": bool bMotherIsUS = false; if (bool.TryParse(_data, out bMotherIsUS)) {  _changed = MotherIsUS != bMotherIsUS; MotherIsUS = bMotherIsUS; }; break;
					case "MotherCitizenship": _changed = MotherCitizenship != _data; MotherCitizenship = _data; break;
					case "MotherAddrStreet": _changed = MotherAddrStreet != _data; MotherAddrStreet = _data; break;
					case "MotherAddrCity": _changed = MotherAddrCity != _data; MotherAddrCity = _data; break;
					case "MotherAddrState": _changed = MotherAddrState != _data; MotherAddrState = _data; break;
					case "MotherAddrZip": _changed = MotherAddrZip != _data; MotherAddrZip = _data; break;
					case "MotherPhoneNumber": _changed = MotherPhoneNumber != _data; MotherPhoneNumber = _data; break;
					case "MotherProfession": _changed = MotherProfession != _data; MotherProfession = _data; break;
					case "MotherAGI": float fMotherAGI = 0f; if (float.TryParse(_data, out fMotherAGI)) { _changed = MotherAGI != fMotherAGI; MotherAGI = fMotherAGI; }; break;
					case "MotherSupports": bool bMotherSupports = false; if (bool.TryParse(_data, out bMotherSupports)) {  _changed = MotherSupports != bMotherSupports; MotherSupports = bMotherSupports; }; break;
					case "MotherSupportFlag": _changed = MotherSupportFlag != _data; MotherSupportFlag = _data; break;
					case "MotherSupportAmount": float fMotherSupportAmount = 0f; if (float.TryParse(_data, out fMotherSupportAmount)) { _changed = MotherSupportAmount != fMotherSupportAmount; MotherSupportAmount = fMotherSupportAmount; }; break;
					case "JointAGI": float fJointAGI = 0f; if (float.TryParse(_data, out fJointAGI)) { _changed = JointAGI != fJointAGI; JointAGI = fJointAGI; }; break;
					case "MoIncWelfare": float fMoIncWelfare = 0f; if (float.TryParse(_data, out fMoIncWelfare)) { _changed = MoIncWelfare != fMoIncWelfare; MoIncWelfare = fMoIncWelfare; }; break;
					case "MoIncAFDC": float fMoIncAFDC = 0f; if (float.TryParse(_data, out fMoIncAFDC)) { _changed = MoIncAFDC != fMoIncAFDC; MoIncAFDC = fMoIncAFDC; }; break;
					case "MoIncPension": float fMoIncPension = 0f; if (float.TryParse(_data, out fMoIncPension)) { _changed = MoIncPension != fMoIncPension; MoIncPension = fMoIncPension; }; break;
					case "MoIncInvestments": float fMoIncInvestments = 0f; if (float.TryParse(_data, out fMoIncInvestments)) { _changed = MoIncInvestments != fMoIncInvestments; MoIncInvestments = fMoIncInvestments; }; break;
					case "MoIncWorkerComp": float fMoIncWorkerComp = 0f; if (float.TryParse(_data, out fMoIncWorkerComp)) { _changed = MoIncWorkerComp != fMoIncWorkerComp; MoIncWorkerComp = fMoIncWorkerComp; }; break;
					case "MoIncChildSupport": float fMoIncChildSupport = 0f; if (float.TryParse(_data, out fMoIncChildSupport)) { _changed = MoIncChildSupport != fMoIncChildSupport; MoIncChildSupport = fMoIncChildSupport; }; break;
					case "MoIncOther": float fMoIncOther = 0f; if (float.TryParse(_data, out fMoIncOther)) { _changed = MoIncOther != fMoIncOther; MoIncOther = fMoIncOther; }; break;
					case "MoInOtherDetail": _changed = MoInOtherDetail != _data; MoInOtherDetail = _data; break;
					case "HomeStatus": _changed = HomeStatus != _data; HomeStatus = _data; break;
					case "RentOrOwn": _changed = RentOrOwn != _data; RentOrOwn = _data; break;
					case "HomeValue": float fHomeValue = 0f; if (float.TryParse(_data, out fHomeValue)) { _changed = HomeValue != fHomeValue; HomeValue = fHomeValue; }; break;
					case "Mortgage": float fMortgage = 0f; if (float.TryParse(_data, out fMortgage)) { _changed = Mortgage != fMortgage; Mortgage = fMortgage; }; break;
					case "YearlyContribution": float fYearlyContribution = 0f; if (float.TryParse(_data, out fYearlyContribution)) { _changed = YearlyContribution != fYearlyContribution; YearlyContribution = fYearlyContribution; }; break;
					case "NeedComment": _changed = NeedComment != _data; NeedComment = _data; break;
					case "FatherSigned": bool bFatherSigned = false; if (bool.TryParse(_data, out bFatherSigned)) {  _changed = FatherSigned != bFatherSigned; FatherSigned = bFatherSigned; }; break;
					case "FatherSignFlag": _changed = FatherSignFlag != _data; FatherSignFlag = _data; break;
					case "FatherSignedName": _changed = FatherSignedName != _data; FatherSignedName = _data; break;
					case "FatherSignDate": _changed = FatherSignDate != _data; FatherSignDate = _data; break;
					case "FatherDate": DateTime dateFatherDate = new DateTime(); if (DateTime.TryParse(_data, out dateFatherDate)) { _changed = FatherDate != dateFatherDate; FatherDate = dateFatherDate; }; break;
					case "MotherSigned": bool bMotherSigned = false; if (bool.TryParse(_data, out bMotherSigned)) {  _changed = MotherSigned != bMotherSigned; MotherSigned = bMotherSigned; }; break;
					case "MotherSignFlag": _changed = MotherSignFlag != _data; MotherSignFlag = _data; break;
					case "MotherSignedName": _changed = MotherSignedName != _data; MotherSignedName = _data; break;
					case "MotherSignDate": _changed = MotherSignDate != _data; MotherSignDate = _data; break;
					case "MotherDate": DateTime dateMotherDate = new DateTime(); if (DateTime.TryParse(_data, out dateMotherDate)) { _changed = MotherDate != dateMotherDate; MotherDate = dateMotherDate; }; break;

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
			sb.AppendLine("ParentMaritalStatus ".PadRight(fieldNameMaxWidth, '.') + " " + ParentMaritalStatus);
			sb.AppendLine("FatherRelationship ".PadRight(fieldNameMaxWidth, '.') + " " + FatherRelationship);
			sb.AppendLine("FatherName ".PadRight(fieldNameMaxWidth, '.') + " " + FatherName);
			sb.AppendLine("FatherBirthPlace ".PadRight(fieldNameMaxWidth, '.') + " " + FatherBirthPlace);
			sb.AppendLine("FatherIsUS ".PadRight(fieldNameMaxWidth, '.') + " " + FatherIsUS.ToString());
			sb.AppendLine("FatherCitizenship ".PadRight(fieldNameMaxWidth, '.') + " " + FatherCitizenship);
			sb.AppendLine("FatherAddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + FatherAddrStreet);
			sb.AppendLine("FatherAddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + FatherAddrCity);
			sb.AppendLine("FatherAddrState ".PadRight(fieldNameMaxWidth, '.') + " " + FatherAddrState);
			sb.AppendLine("FatherAddrZip ".PadRight(fieldNameMaxWidth, '.') + " " + FatherAddrZip);
			sb.AppendLine("FatherPhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + FatherPhoneNumber);
			sb.AppendLine("FatherProfession ".PadRight(fieldNameMaxWidth, '.') + " " + FatherProfession);
			sb.AppendLine("FatherAGI ".PadRight(fieldNameMaxWidth, '.') + " " + FatherAGI.ToString());
			sb.AppendLine("FatherSupports ".PadRight(fieldNameMaxWidth, '.') + " " + FatherSupports.ToString());
			sb.AppendLine("FatherSupportFlag ".PadRight(fieldNameMaxWidth, '.') + " " + FatherSupportFlag);
			sb.AppendLine("FatherSupportAmount ".PadRight(fieldNameMaxWidth, '.') + " " + FatherSupportAmount.ToString());
			sb.AppendLine("MotherRelationship ".PadRight(fieldNameMaxWidth, '.') + " " + MotherRelationship);
			sb.AppendLine("MotherName ".PadRight(fieldNameMaxWidth, '.') + " " + MotherName);
			sb.AppendLine("MotherBirthPlace ".PadRight(fieldNameMaxWidth, '.') + " " + MotherBirthPlace);
			sb.AppendLine("MotherIsUS ".PadRight(fieldNameMaxWidth, '.') + " " + MotherIsUS.ToString());
			sb.AppendLine("MotherCitizenship ".PadRight(fieldNameMaxWidth, '.') + " " + MotherCitizenship);
			sb.AppendLine("MotherAddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + MotherAddrStreet);
			sb.AppendLine("MotherAddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + MotherAddrCity);
			sb.AppendLine("MotherAddrState ".PadRight(fieldNameMaxWidth, '.') + " " + MotherAddrState);
			sb.AppendLine("MotherAddrZip ".PadRight(fieldNameMaxWidth, '.') + " " + MotherAddrZip);
			sb.AppendLine("MotherPhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + MotherPhoneNumber);
			sb.AppendLine("MotherProfession ".PadRight(fieldNameMaxWidth, '.') + " " + MotherProfession);
			sb.AppendLine("MotherAGI ".PadRight(fieldNameMaxWidth, '.') + " " + MotherAGI.ToString());
			sb.AppendLine("MotherSupports ".PadRight(fieldNameMaxWidth, '.') + " " + MotherSupports.ToString());
			sb.AppendLine("MotherSupportFlag ".PadRight(fieldNameMaxWidth, '.') + " " + MotherSupportFlag);
			sb.AppendLine("MotherSupportAmount ".PadRight(fieldNameMaxWidth, '.') + " " + MotherSupportAmount.ToString());
			sb.AppendLine("JointAGI ".PadRight(fieldNameMaxWidth, '.') + " " + JointAGI.ToString());
			sb.AppendLine("MoIncWelfare ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncWelfare.ToString());
			sb.AppendLine("MoIncAFDC ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncAFDC.ToString());
			sb.AppendLine("MoIncPension ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncPension.ToString());
			sb.AppendLine("MoIncInvestments ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncInvestments.ToString());
			sb.AppendLine("MoIncWorkerComp ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncWorkerComp.ToString());
			sb.AppendLine("MoIncChildSupport ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncChildSupport.ToString());
			sb.AppendLine("MoIncOther ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncOther.ToString());
			sb.AppendLine("MoInOtherDetail ".PadRight(fieldNameMaxWidth, '.') + " " + MoInOtherDetail);
			sb.AppendLine("HomeStatus ".PadRight(fieldNameMaxWidth, '.') + " " + HomeStatus);
			sb.AppendLine("RentOrOwn ".PadRight(fieldNameMaxWidth, '.') + " " + RentOrOwn);
			sb.AppendLine("HomeValue ".PadRight(fieldNameMaxWidth, '.') + " " + HomeValue.ToString());
			sb.AppendLine("Mortgage ".PadRight(fieldNameMaxWidth, '.') + " " + Mortgage.ToString());
			sb.AppendLine("YearlyContribution ".PadRight(fieldNameMaxWidth, '.') + " " + YearlyContribution.ToString());
			sb.AppendLine("NeedComment ".PadRight(fieldNameMaxWidth, '.') + " " + NeedComment);
			sb.AppendLine("FatherSigned ".PadRight(fieldNameMaxWidth, '.') + " " + FatherSigned.ToString());
			sb.AppendLine("FatherSignFlag ".PadRight(fieldNameMaxWidth, '.') + " " + FatherSignFlag);
			sb.AppendLine("FatherSignedName ".PadRight(fieldNameMaxWidth, '.') + " " + FatherSignedName);
			sb.AppendLine("FatherSignDate ".PadRight(fieldNameMaxWidth, '.') + " " + FatherSignDate);
			sb.AppendLine("FatherDate ".PadRight(fieldNameMaxWidth, '.') + " " + FatherDate.ToString());
			sb.AppendLine("MotherSigned ".PadRight(fieldNameMaxWidth, '.') + " " + MotherSigned.ToString());
			sb.AppendLine("MotherSignFlag ".PadRight(fieldNameMaxWidth, '.') + " " + MotherSignFlag);
			sb.AppendLine("MotherSignedName ".PadRight(fieldNameMaxWidth, '.') + " " + MotherSignedName);
			sb.AppendLine("MotherSignDate ".PadRight(fieldNameMaxWidth, '.') + " " + MotherSignDate);
			sb.AppendLine("MotherDate ".PadRight(fieldNameMaxWidth, '.') + " " + MotherDate.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">ParentMaritalStatus [" + ParentMaritalStatus + "]< ");
			sb.Append(">FatherRelationship [" + FatherRelationship + "]< ");
			sb.Append(">FatherName [" + FatherName + "]< ");
			sb.Append(">FatherBirthPlace [" + FatherBirthPlace + "]< ");
			sb.Append(">FatherIsUS [" + FatherIsUS.ToString() + "]< ");
			sb.Append(">FatherCitizenship [" + FatherCitizenship + "]< ");
			sb.Append(">FatherAddrStreet [" + FatherAddrStreet + "]< ");
			sb.Append(">FatherAddrCity [" + FatherAddrCity + "]< ");
			sb.Append(">FatherAddrState [" + FatherAddrState + "]< ");
			sb.Append(">FatherAddrZip [" + FatherAddrZip + "]< ");
			sb.Append(">FatherPhoneNumber [" + FatherPhoneNumber + "]< ");
			sb.Append(">FatherProfession [" + FatherProfession + "]< ");
			sb.Append(">FatherAGI [" + FatherAGI.ToString() + "]< ");
			sb.Append(">FatherSupports [" + FatherSupports.ToString() + "]< ");
			sb.Append(">FatherSupportFlag [" + FatherSupportFlag + "]< ");
			sb.Append(">FatherSupportAmount [" + FatherSupportAmount.ToString() + "]< ");
			sb.Append(">MotherRelationship [" + MotherRelationship + "]< ");
			sb.Append(">MotherName [" + MotherName + "]< ");
			sb.Append(">MotherBirthPlace [" + MotherBirthPlace + "]< ");
			sb.Append(">MotherIsUS [" + MotherIsUS.ToString() + "]< ");
			sb.Append(">MotherCitizenship [" + MotherCitizenship + "]< ");
			sb.Append(">MotherAddrStreet [" + MotherAddrStreet + "]< ");
			sb.Append(">MotherAddrCity [" + MotherAddrCity + "]< ");
			sb.Append(">MotherAddrState [" + MotherAddrState + "]< ");
			sb.Append(">MotherAddrZip [" + MotherAddrZip + "]< ");
			sb.Append(">MotherPhoneNumber [" + MotherPhoneNumber + "]< ");
			sb.Append(">MotherProfession [" + MotherProfession + "]< ");
			sb.Append(">MotherAGI [" + MotherAGI.ToString() + "]< ");
			sb.Append(">MotherSupports [" + MotherSupports.ToString() + "]< ");
			sb.Append(">MotherSupportFlag [" + MotherSupportFlag + "]< ");
			sb.Append(">MotherSupportAmount [" + MotherSupportAmount.ToString() + "]< ");
			sb.Append(">JointAGI [" + JointAGI.ToString() + "]< ");
			sb.Append(">MoIncWelfare [" + MoIncWelfare.ToString() + "]< ");
			sb.Append(">MoIncAFDC [" + MoIncAFDC.ToString() + "]< ");
			sb.Append(">MoIncPension [" + MoIncPension.ToString() + "]< ");
			sb.Append(">MoIncInvestments [" + MoIncInvestments.ToString() + "]< ");
			sb.Append(">MoIncWorkerComp [" + MoIncWorkerComp.ToString() + "]< ");
			sb.Append(">MoIncChildSupport [" + MoIncChildSupport.ToString() + "]< ");
			sb.Append(">MoIncOther [" + MoIncOther.ToString() + "]< ");
			sb.Append(">MoInOtherDetail [" + MoInOtherDetail + "]< ");
			sb.Append(">HomeStatus [" + HomeStatus + "]< ");
			sb.Append(">RentOrOwn [" + RentOrOwn + "]< ");
			sb.Append(">HomeValue [" + HomeValue.ToString() + "]< ");
			sb.Append(">Mortgage [" + Mortgage.ToString() + "]< ");
			sb.Append(">YearlyContribution [" + YearlyContribution.ToString() + "]< ");
			sb.Append(">NeedComment [" + NeedComment + "]< ");
			sb.Append(">FatherSigned [" + FatherSigned.ToString() + "]< ");
			sb.Append(">FatherSignFlag [" + FatherSignFlag + "]< ");
			sb.Append(">FatherSignedName [" + FatherSignedName + "]< ");
			sb.Append(">FatherSignDate [" + FatherSignDate + "]< ");
			sb.Append(">FatherDate [" + FatherDate.ToString() + "]< ");
			sb.Append(">MotherSigned [" + MotherSigned.ToString() + "]< ");
			sb.Append(">MotherSignFlag [" + MotherSignFlag + "]< ");
			sb.Append(">MotherSignedName [" + MotherSignedName + "]< ");
			sb.Append(">MotherSignDate [" + MotherSignDate + "]< ");
			sb.Append(">MotherDate [" + MotherDate.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
