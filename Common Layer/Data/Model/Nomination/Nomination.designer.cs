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
	public partial class Nomination : Model, IModel
	{
		public const string FIELD_SCHOOLSOID = "SchoolSoid";
		public const string FIELD_SCHOOLNAME = "SchoolName";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_SUBMITTEDON = "SubmittedOn";
		public const string FIELD_DOCSSENTON = "DocsSentOn";
		public const string FIELD_COMPLETEDON = "CompletedOn";
		public const string FIELD_NAMEFIRST = "NameFirst";
		public const string FIELD_NAMEMIDDLE = "NameMiddle";
		public const string FIELD_NAMELAST = "NameLast";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRLINE2 = "AddrLine2";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIP = "AddrZip";
		public const string FIELD_ADDRZIPCODE = "AddrZipCode";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_PHONETYPE = "PhoneType";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
		public const string FIELD_HASRECOMMENDATION = "HasRecommendation";
		public const string FIELD_HASTRANSCRIPT = "HasTranscript";
		public const string FIELD_GPANONWEIGHTED = "GPANonWeighted";
		public const string FIELD_GPAWEIGHTED = "GPAWeighted";
		public const string FIELD_HASSATSCORE = "HasSATScore";
		public const string FIELD_SATTOTALNOSCORE = "SATTotalNoScore";
		public const string FIELD_SATCRITICALREADING = "SATCriticalReading";
		public const string FIELD_SATMATH = "SATMath";
		public const string FIELD_SATWRITING = "SATWriting";
		public const string FIELD_SATTOTAL = "SATTotal";
		public const string FIELD_COMPOSITEACT = "CompositeAct";
		public const string FIELD_RECOMMENDEDBY = "RecommendedBy";
		public const string FIELD_COUNSELORPHONE = "CounselorPhone";
		public const string FIELD_COUNSELORPHONENUMBER = "CounselorPhoneNumber";
		public const string FIELD_COUNSELOREMAILADDRESS = "CounselorEmailAddress";
		public const string FIELD_SCHOOLTITLE = "SchoolTitle";
		public const string FIELD_ACCESSCODE = "AccessCode";
		public const string FIELD_PASSWORD = "Password";
		public const string FIELD_MASONICSPONSOR = "MasonicSponsor";
		public const string FIELD_MASONNAME = "MasonName";
		public const string FIELD_MASONPHONENUMBER = "MasonPhoneNumber";
		public const string FIELD_MASONICLODGES = "MasonicLodges";
		public const string FIELD_MASONICTITLES = "MasonicTitles";
		public const string FIELD_MASONICTIE = "MasonicTie";
		public const string FIELD_OUTCOME = "Outcome";


		public enum Fields
		{
			SchoolSoid,
			SchoolName,
			Notes,
			SubmittedOn,
			DocsSentOn,
			CompletedOn,
			NameFirst,
			NameMiddle,
			NameLast,
			AddrStreet,
			AddrLine2,
			AddrCity,
			AddrState,
			AddrZip,
			AddrZipCode,
			PhoneNumber,
			PhoneType,
			EmailAddress,
			HasRecommendation,
			HasTranscript,
			GPANonWeighted,
			GPAWeighted,
			HasSATScore,
			SATTotalNoScore,
			SATCriticalReading,
			SATMath,
			SATWriting,
			SATTotal,
			CompositeAct,
			RecommendedBy,
			CounselorPhone,
			CounselorPhoneNumber,
			CounselorEmailAddress,
			SchoolTitle,
			AccessCode,
			Password,
			MasonicSponsor,
			MasonName,
			MasonPhoneNumber,
			MasonicLodges,
			MasonicTitles,
			MasonicTie,
			Outcome,

		}



		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public string Notes { set; get; }
		public DateTime? SubmittedOn { set; get; }
		public DateTime? DocsSentOn { set; get; }
		public DateTime? CompletedOn { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string AddrStreet { set; get; }
		public string AddrLine2 { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string AddrZipCode { set; get; }
		public string PhoneNumber { set; get; }
		public string PhoneType { set; get; }
		public string EmailAddress { set; get; }
		public bool HasRecommendation { set; get; }
		public bool HasTranscript { set; get; }
		public float GPANonWeighted { set; get; }
		public float GPAWeighted { set; get; }
		public bool HasSATScore { set; get; }
		public bool SATTotalNoScore { set; get; }
		public int SATCriticalReading { set; get; }
		public int SATMath { set; get; }
		public int SATWriting { set; get; }
		public int SATTotal { set; get; }
		public int CompositeAct { set; get; }
		public string RecommendedBy { set; get; }
		public string CounselorPhone { set; get; }
		public string CounselorPhoneNumber { set; get; }
		public string CounselorEmailAddress { set; get; }
		public string SchoolTitle { set; get; }
		public string AccessCode { set; get; }
		public string Password { set; get; }
		public string MasonicSponsor { set; get; }
		public string MasonName { set; get; }
		public string MasonPhoneNumber { set; get; }
		public string MasonicLodges { set; get; }
		public string MasonicTitles { set; get; }
		public string MasonicTie { set; get; }
		public string Outcome { set; get; }


		public Nomination() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "SchoolSoid": return SchoolSoid;
				case "SchoolName": return SchoolName;
				case "Notes": return Notes;
				case "SubmittedOn": return SubmittedOn;
				case "DocsSentOn": return DocsSentOn;
				case "CompletedOn": return CompletedOn;
				case "NameFirst": return NameFirst;
				case "NameMiddle": return NameMiddle;
				case "NameLast": return NameLast;
				case "AddrStreet": return AddrStreet;
				case "AddrLine2": return AddrLine2;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZip": return AddrZip;
				case "AddrZipCode": return AddrZipCode;
				case "PhoneNumber": return PhoneNumber;
				case "PhoneType": return PhoneType;
				case "EmailAddress": return EmailAddress;
				case "HasRecommendation": return HasRecommendation;
				case "HasTranscript": return HasTranscript;
				case "GPANonWeighted": return GPANonWeighted;
				case "GPAWeighted": return GPAWeighted;
				case "HasSATScore": return HasSATScore;
				case "SATTotalNoScore": return SATTotalNoScore;
				case "SATCriticalReading": return SATCriticalReading;
				case "SATMath": return SATMath;
				case "SATWriting": return SATWriting;
				case "SATTotal": return SATTotal;
				case "CompositeAct": return CompositeAct;
				case "RecommendedBy": return RecommendedBy;
				case "CounselorPhone": return CounselorPhone;
				case "CounselorPhoneNumber": return CounselorPhoneNumber;
				case "CounselorEmailAddress": return CounselorEmailAddress;
				case "SchoolTitle": return SchoolTitle;
				case "AccessCode": return AccessCode;
				case "Password": return Password;
				case "MasonicSponsor": return MasonicSponsor;
				case "MasonName": return MasonName;
				case "MasonPhoneNumber": return MasonPhoneNumber;
				case "MasonicLodges": return MasonicLodges;
				case "MasonicTitles": return MasonicTitles;
				case "MasonicTie": return MasonicTie;
				case "Outcome": return Outcome;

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
					case "SchoolSoid": _changed = SchoolSoid != _data; SchoolSoid = _data; break;
					case "SchoolName": _changed = SchoolName != _data; SchoolName = _data; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "SubmittedOn": DateTime dateSubmittedOn = new DateTime(); if (DateTime.TryParse(_data, out dateSubmittedOn)) { _changed = SubmittedOn != dateSubmittedOn; SubmittedOn = dateSubmittedOn; }; break;
					case "DocsSentOn": DateTime dateDocsSentOn = new DateTime(); if (DateTime.TryParse(_data, out dateDocsSentOn)) { _changed = DocsSentOn != dateDocsSentOn; DocsSentOn = dateDocsSentOn; }; break;
					case "CompletedOn": DateTime dateCompletedOn = new DateTime(); if (DateTime.TryParse(_data, out dateCompletedOn)) { _changed = CompletedOn != dateCompletedOn; CompletedOn = dateCompletedOn; }; break;
					case "NameFirst": _changed = NameFirst != _data; NameFirst = _data; break;
					case "NameMiddle": _changed = NameMiddle != _data; NameMiddle = _data; break;
					case "NameLast": _changed = NameLast != _data; NameLast = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrLine2": _changed = AddrLine2 != _data; AddrLine2 = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZip": _changed = AddrZip != _data; AddrZip = _data; break;
					case "AddrZipCode": _changed = AddrZipCode != _data; AddrZipCode = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "PhoneType": _changed = PhoneType != _data; PhoneType = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
					case "HasRecommendation": bool bHasRecommendation = false; if (bool.TryParse(_data, out bHasRecommendation)) {  _changed = HasRecommendation != bHasRecommendation; HasRecommendation = bHasRecommendation; }; break;
					case "HasTranscript": bool bHasTranscript = false; if (bool.TryParse(_data, out bHasTranscript)) {  _changed = HasTranscript != bHasTranscript; HasTranscript = bHasTranscript; }; break;
					case "GPANonWeighted": float fGPANonWeighted = 0f; if (float.TryParse(_data, out fGPANonWeighted)) { _changed = GPANonWeighted != fGPANonWeighted; GPANonWeighted = fGPANonWeighted; }; break;
					case "GPAWeighted": float fGPAWeighted = 0f; if (float.TryParse(_data, out fGPAWeighted)) { _changed = GPAWeighted != fGPAWeighted; GPAWeighted = fGPAWeighted; }; break;
					case "HasSATScore": bool bHasSATScore = false; if (bool.TryParse(_data, out bHasSATScore)) {  _changed = HasSATScore != bHasSATScore; HasSATScore = bHasSATScore; }; break;
					case "SATTotalNoScore": bool bSATTotalNoScore = false; if (bool.TryParse(_data, out bSATTotalNoScore)) {  _changed = SATTotalNoScore != bSATTotalNoScore; SATTotalNoScore = bSATTotalNoScore; }; break;
					case "SATCriticalReading": int iSATCriticalReading = 0; if (int.TryParse(_data, out iSATCriticalReading)) { _changed = SATCriticalReading != iSATCriticalReading; SATCriticalReading = iSATCriticalReading; }; break;
					case "SATMath": int iSATMath = 0; if (int.TryParse(_data, out iSATMath)) { _changed = SATMath != iSATMath; SATMath = iSATMath; }; break;
					case "SATWriting": int iSATWriting = 0; if (int.TryParse(_data, out iSATWriting)) { _changed = SATWriting != iSATWriting; SATWriting = iSATWriting; }; break;
					case "SATTotal": int iSATTotal = 0; if (int.TryParse(_data, out iSATTotal)) { _changed = SATTotal != iSATTotal; SATTotal = iSATTotal; }; break;
					case "CompositeAct": int iCompositeAct = 0; if (int.TryParse(_data, out iCompositeAct)) { _changed = CompositeAct != iCompositeAct; CompositeAct = iCompositeAct; }; break;
					case "RecommendedBy": _changed = RecommendedBy != _data; RecommendedBy = _data; break;
					case "CounselorPhone": _changed = CounselorPhone != _data; CounselorPhone = _data; break;
					case "CounselorPhoneNumber": _changed = CounselorPhoneNumber != _data; CounselorPhoneNumber = _data; break;
					case "CounselorEmailAddress": _changed = CounselorEmailAddress != _data; CounselorEmailAddress = _data; break;
					case "SchoolTitle": _changed = SchoolTitle != _data; SchoolTitle = _data; break;
					case "AccessCode": _changed = AccessCode != _data; AccessCode = _data; break;
					case "Password": var password = new Password(data); _changed = !password.Match(Password); if (_changed) { Password = password.Value; _data = password.Value; _display = password.Value; } break;
					case "MasonicSponsor": _changed = MasonicSponsor != _data; MasonicSponsor = _data; break;
					case "MasonName": _changed = MasonName != _data; MasonName = _data; break;
					case "MasonPhoneNumber": _changed = MasonPhoneNumber != _data; MasonPhoneNumber = _data; break;
					case "MasonicLodges": _changed = MasonicLodges != _data; MasonicLodges = _data; break;
					case "MasonicTitles": _changed = MasonicTitles != _data; MasonicTitles = _data; break;
					case "MasonicTie": _changed = MasonicTie != _data; MasonicTie = _data; break;
					case "Outcome": _changed = Outcome != _data; Outcome = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 23;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("SchoolSoid ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolSoid);
			sb.AppendLine("SchoolName ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolName);
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("SubmittedOn ".PadRight(fieldNameMaxWidth, '.') + " " + SubmittedOn.ToString());
			sb.AppendLine("DocsSentOn ".PadRight(fieldNameMaxWidth, '.') + " " + DocsSentOn.ToString());
			sb.AppendLine("CompletedOn ".PadRight(fieldNameMaxWidth, '.') + " " + CompletedOn.ToString());
			sb.AppendLine("NameFirst ".PadRight(fieldNameMaxWidth, '.') + " " + NameFirst);
			sb.AppendLine("NameMiddle ".PadRight(fieldNameMaxWidth, '.') + " " + NameMiddle);
			sb.AppendLine("NameLast ".PadRight(fieldNameMaxWidth, '.') + " " + NameLast);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrLine2 ".PadRight(fieldNameMaxWidth, '.') + " " + AddrLine2);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZip ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZip);
			sb.AppendLine("AddrZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZipCode);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("PhoneType ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneType);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
			sb.AppendLine("HasRecommendation ".PadRight(fieldNameMaxWidth, '.') + " " + HasRecommendation.ToString());
			sb.AppendLine("HasTranscript ".PadRight(fieldNameMaxWidth, '.') + " " + HasTranscript.ToString());
			sb.AppendLine("GPANonWeighted ".PadRight(fieldNameMaxWidth, '.') + " " + GPANonWeighted.ToString());
			sb.AppendLine("GPAWeighted ".PadRight(fieldNameMaxWidth, '.') + " " + GPAWeighted.ToString());
			sb.AppendLine("HasSATScore ".PadRight(fieldNameMaxWidth, '.') + " " + HasSATScore.ToString());
			sb.AppendLine("SATTotalNoScore ".PadRight(fieldNameMaxWidth, '.') + " " + SATTotalNoScore.ToString());
			sb.AppendLine("SATCriticalReading ".PadRight(fieldNameMaxWidth, '.') + " " + SATCriticalReading.ToString());
			sb.AppendLine("SATMath ".PadRight(fieldNameMaxWidth, '.') + " " + SATMath.ToString());
			sb.AppendLine("SATWriting ".PadRight(fieldNameMaxWidth, '.') + " " + SATWriting.ToString());
			sb.AppendLine("SATTotal ".PadRight(fieldNameMaxWidth, '.') + " " + SATTotal.ToString());
			sb.AppendLine("CompositeAct ".PadRight(fieldNameMaxWidth, '.') + " " + CompositeAct.ToString());
			sb.AppendLine("RecommendedBy ".PadRight(fieldNameMaxWidth, '.') + " " + RecommendedBy);
			sb.AppendLine("CounselorPhone ".PadRight(fieldNameMaxWidth, '.') + " " + CounselorPhone);
			sb.AppendLine("CounselorPhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + CounselorPhoneNumber);
			sb.AppendLine("CounselorEmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + CounselorEmailAddress);
			sb.AppendLine("SchoolTitle ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolTitle);
			sb.AppendLine("AccessCode ".PadRight(fieldNameMaxWidth, '.') + " " + AccessCode);
			sb.AppendLine("Password ".PadRight(fieldNameMaxWidth, '.') + " " + Password);
			sb.AppendLine("MasonicSponsor ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicSponsor);
			sb.AppendLine("MasonName ".PadRight(fieldNameMaxWidth, '.') + " " + MasonName);
			sb.AppendLine("MasonPhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + MasonPhoneNumber);
			sb.AppendLine("MasonicLodges ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicLodges);
			sb.AppendLine("MasonicTitles ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicTitles);
			sb.AppendLine("MasonicTie ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicTie);
			sb.AppendLine("Outcome ".PadRight(fieldNameMaxWidth, '.') + " " + Outcome);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">SchoolSoid [" + SchoolSoid + "]< ");
			sb.Append(">SchoolName [" + SchoolName + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">SubmittedOn [" + SubmittedOn.ToString() + "]< ");
			sb.Append(">DocsSentOn [" + DocsSentOn.ToString() + "]< ");
			sb.Append(">CompletedOn [" + CompletedOn.ToString() + "]< ");
			sb.Append(">NameFirst [" + NameFirst + "]< ");
			sb.Append(">NameMiddle [" + NameMiddle + "]< ");
			sb.Append(">NameLast [" + NameLast + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrLine2 [" + AddrLine2 + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZip [" + AddrZip + "]< ");
			sb.Append(">AddrZipCode [" + AddrZipCode + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">PhoneType [" + PhoneType + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
			sb.Append(">HasRecommendation [" + HasRecommendation.ToString() + "]< ");
			sb.Append(">HasTranscript [" + HasTranscript.ToString() + "]< ");
			sb.Append(">GPANonWeighted [" + GPANonWeighted.ToString() + "]< ");
			sb.Append(">GPAWeighted [" + GPAWeighted.ToString() + "]< ");
			sb.Append(">HasSATScore [" + HasSATScore.ToString() + "]< ");
			sb.Append(">SATTotalNoScore [" + SATTotalNoScore.ToString() + "]< ");
			sb.Append(">SATCriticalReading [" + SATCriticalReading.ToString() + "]< ");
			sb.Append(">SATMath [" + SATMath.ToString() + "]< ");
			sb.Append(">SATWriting [" + SATWriting.ToString() + "]< ");
			sb.Append(">SATTotal [" + SATTotal.ToString() + "]< ");
			sb.Append(">CompositeAct [" + CompositeAct.ToString() + "]< ");
			sb.Append(">RecommendedBy [" + RecommendedBy + "]< ");
			sb.Append(">CounselorPhone [" + CounselorPhone + "]< ");
			sb.Append(">CounselorPhoneNumber [" + CounselorPhoneNumber + "]< ");
			sb.Append(">CounselorEmailAddress [" + CounselorEmailAddress + "]< ");
			sb.Append(">SchoolTitle [" + SchoolTitle + "]< ");
			sb.Append(">AccessCode [" + AccessCode + "]< ");
			sb.Append(">Password [" + Password + "]< ");
			sb.Append(">MasonicSponsor [" + MasonicSponsor + "]< ");
			sb.Append(">MasonName [" + MasonName + "]< ");
			sb.Append(">MasonPhoneNumber [" + MasonPhoneNumber + "]< ");
			sb.Append(">MasonicLodges [" + MasonicLodges + "]< ");
			sb.Append(">MasonicTitles [" + MasonicTitles + "]< ");
			sb.Append(">MasonicTie [" + MasonicTie + "]< ");
			sb.Append(">Outcome [" + Outcome + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
