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
	public partial class Application : Model, IModel
	{
		public const string FIELD_NOMINATIONPROCESSSOID = "NominationProcessSoid";
		public const string FIELD_YEAR = "Year";
		public const string FIELD_NOMINATIONSOID = "NominationSoid";
		public const string FIELD_NAMEFIRST = "NameFirst";
		public const string FIELD_NAMEMIDDLE = "NameMiddle";
		public const string FIELD_NAMELAST = "NameLast";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRLINE2 = "AddrLine2";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIP = "AddrZip";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_PHONETYPE = "PhoneType";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
		public const string FIELD_SATTOTAL = "SATTotal";
		public const string FIELD_GPANONWEIGHTED = "GPANonWeighted";
		public const string FIELD_GPAWEIGHTED = "GPAWeighted";
		public const string FIELD_SCHOOLSOID = "SchoolSoid";
		public const string FIELD_SCHOOLNAME = "SchoolName";
		public const string FIELD_RANK = "Rank";
		public const string FIELD_REFERENCE = "Reference";
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_LETTERSENTDATE = "LetterSentDate";
		public const string FIELD_STARTEDDATE = "StartedDate";
		public const string FIELD_SUBMITTEDDATE = "SubmittedDate";
		public const string FIELD_COMPLETEDDATE = "CompletedDate";
		public const string FIELD_REJECTEDDATE = "RejectedDate";
		public const string FIELD_APPROVEDDATE = "ApprovedDate";
		public const string FIELD_STATUS = "Status";
		public const string FIELD_DECISION = "Decision";
		public const string FIELD_USERNAME = "UserName";
		public const string FIELD_PASSWORD = "Password";
		public const string FIELD_AGREEDDATE = "AgreedDate";
		public const string FIELD_AGREEDBY = "AgreedBy";
		public const string FIELD_HASIRSRETURN = "HasIRSReturn";
		public const string FIELD_HASSATACT = "HasSatAct";
		public const string FIELD_HASTRANSCRIPT = "HasTranscript";
		public const string FIELD_HASSTATEMENT = "HasStatement";
		public const string FIELD_HASPICTURE = "HasPicture";
		public const string FIELD_CANDIDATESOID = "CandidateSoid";
		public const string FIELD_MASONICSPONSOR = "MasonicSponsor";
		public const string FIELD_APPLICATIONSELF = "ApplicationSelf";
		public const string FIELD_APPLICATIONPARENTS = "ApplicationParents";
		public const string FIELD_APPLICATIONDEPENDENTS = "ApplicationDependents";
		public const string FIELD_DOCUMENTLIST = "DocumentList";


		public enum Fields
		{
			NominationProcessSoid,
			Year,
			NominationSoid,
			NameFirst,
			NameMiddle,
			NameLast,
			AddrStreet,
			AddrLine2,
			AddrCity,
			AddrState,
			AddrZip,
			PhoneNumber,
			PhoneType,
			EmailAddress,
			SATTotal,
			GPANonWeighted,
			GPAWeighted,
			SchoolSoid,
			SchoolName,
			Rank,
			Reference,
			DocumentSoid,
			LetterSentDate,
			StartedDate,
			SubmittedDate,
			CompletedDate,
			RejectedDate,
			ApprovedDate,
			Status,
			Decision,
			UserName,
			Password,
			AgreedDate,
			AgreedBy,
			HasIRSReturn,
			HasSatAct,
			HasTranscript,
			HasStatement,
			HasPicture,
			CandidateSoid,
			MasonicSponsor,
			ApplicationSelf,
			ApplicationParents,
			ApplicationDependents,
			DocumentList,

		}

		private ApplicationSelf _ApplicationSelf;
		private ApplicationParents _ApplicationParents;
		private List<ApplicationDependent> _applicationDependents;
		private List<Document> _documentList;


		public string NominationProcessSoid { set; get; }
		public int Year { set; get; }
		public string NominationSoid { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string AddrStreet { set; get; }
		public string AddrLine2 { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string PhoneNumber { set; get; }
		public string PhoneType { set; get; }
		public string EmailAddress { set; get; }
		public int SATTotal { set; get; }
		public float GPANonWeighted { set; get; }
		public float GPAWeighted { set; get; }
		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public int Rank { set; get; }
		public Guid Reference { set; get; }
		public string DocumentSoid { set; get; }
		public string LetterSentDate { set; get; }
		public string StartedDate { set; get; }
		public string SubmittedDate { set; get; }
		public string CompletedDate { set; get; }
		public string RejectedDate { set; get; }
		public string ApprovedDate { set; get; }
		public string Status { set; get; }
		public string Decision { set; get; }
		public string UserName { set; get; }
		public string Password { set; get; }
		public string AgreedDate { set; get; }
		public string AgreedBy { set; get; }
		public bool HasIRSReturn { set; get; }
		public bool HasSatAct { set; get; }
		public bool HasTranscript { set; get; }
		public bool HasStatement { set; get; }
		public bool HasPicture { set; get; }
		public string CandidateSoid { set; get; }
		public string MasonicSponsor { set; get; }
		public ApplicationSelf ApplicationSelf { set { _ApplicationSelf = value; } get { return _ApplicationSelf ?? (_ApplicationSelf = new ApplicationSelf()); } }
		public ApplicationParents ApplicationParents { set { _ApplicationParents = value; } get { return _ApplicationParents ?? (_ApplicationParents = new ApplicationParents()); } }
		public List<ApplicationDependent> ApplicationDependents { set { _applicationDependents = value; } get { return _applicationDependents ?? (_applicationDependents = new List<ApplicationDependent>()); } }
		public List<Document> DocumentList { set { _documentList = value; } get { return _documentList ?? (_documentList = new List<Document>()); } }


		public Application() {
			Reference = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "NominationProcessSoid": return NominationProcessSoid;
				case "Year": return Year;
				case "NominationSoid": return NominationSoid;
				case "NameFirst": return NameFirst;
				case "NameMiddle": return NameMiddle;
				case "NameLast": return NameLast;
				case "AddrStreet": return AddrStreet;
				case "AddrLine2": return AddrLine2;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZip": return AddrZip;
				case "PhoneNumber": return PhoneNumber;
				case "PhoneType": return PhoneType;
				case "EmailAddress": return EmailAddress;
				case "SATTotal": return SATTotal;
				case "GPANonWeighted": return GPANonWeighted;
				case "GPAWeighted": return GPAWeighted;
				case "SchoolSoid": return SchoolSoid;
				case "SchoolName": return SchoolName;
				case "Rank": return Rank;
				case "Reference": return Reference;
				case "DocumentSoid": return DocumentSoid;
				case "LetterSentDate": return LetterSentDate;
				case "StartedDate": return StartedDate;
				case "SubmittedDate": return SubmittedDate;
				case "CompletedDate": return CompletedDate;
				case "RejectedDate": return RejectedDate;
				case "ApprovedDate": return ApprovedDate;
				case "Status": return Status;
				case "Decision": return Decision;
				case "UserName": return UserName;
				case "Password": return Password;
				case "AgreedDate": return AgreedDate;
				case "AgreedBy": return AgreedBy;
				case "HasIRSReturn": return HasIRSReturn;
				case "HasSatAct": return HasSatAct;
				case "HasTranscript": return HasTranscript;
				case "HasStatement": return HasStatement;
				case "HasPicture": return HasPicture;
				case "CandidateSoid": return CandidateSoid;
				case "MasonicSponsor": return MasonicSponsor;
				case "ApplicationSelf": return ApplicationSelf;
				case "ApplicationParents": return ApplicationParents;
				case "ApplicationDependents": return ApplicationDependents;
				case "DocumentList": return DocumentList;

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
					case "NominationProcessSoid": _changed = NominationProcessSoid != _data; NominationProcessSoid = _data; break;
					case "Year": int iYear = 0; if (int.TryParse(_data, out iYear)) { _changed = Year != iYear; Year = iYear; }; break;
					case "NominationSoid": _changed = NominationSoid != _data; NominationSoid = _data; break;
					case "NameFirst": _changed = NameFirst != _data; NameFirst = _data; break;
					case "NameMiddle": _changed = NameMiddle != _data; NameMiddle = _data; break;
					case "NameLast": _changed = NameLast != _data; NameLast = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrLine2": _changed = AddrLine2 != _data; AddrLine2 = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZip": _changed = AddrZip != _data; AddrZip = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "PhoneType": _changed = PhoneType != _data; PhoneType = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
					case "SATTotal": int iSATTotal = 0; if (int.TryParse(_data, out iSATTotal)) { _changed = SATTotal != iSATTotal; SATTotal = iSATTotal; }; break;
					case "GPANonWeighted": float fGPANonWeighted = 0f; if (float.TryParse(_data, out fGPANonWeighted)) { _changed = GPANonWeighted != fGPANonWeighted; GPANonWeighted = fGPANonWeighted; }; break;
					case "GPAWeighted": float fGPAWeighted = 0f; if (float.TryParse(_data, out fGPAWeighted)) { _changed = GPAWeighted != fGPAWeighted; GPAWeighted = fGPAWeighted; }; break;
					case "SchoolSoid": _changed = SchoolSoid != _data; SchoolSoid = _data; break;
					case "SchoolName": _changed = SchoolName != _data; SchoolName = _data; break;
					case "Rank": int iRank = 0; if (int.TryParse(_data, out iRank)) { _changed = Rank != iRank; Rank = iRank; }; break;

					case "DocumentSoid": _changed = DocumentSoid != _data; DocumentSoid = _data; break;
					case "LetterSentDate": _changed = LetterSentDate != _data; LetterSentDate = _data; break;
					case "StartedDate": _changed = StartedDate != _data; StartedDate = _data; break;
					case "SubmittedDate": _changed = SubmittedDate != _data; SubmittedDate = _data; break;
					case "CompletedDate": _changed = CompletedDate != _data; CompletedDate = _data; break;
					case "RejectedDate": _changed = RejectedDate != _data; RejectedDate = _data; break;
					case "ApprovedDate": _changed = ApprovedDate != _data; ApprovedDate = _data; break;
					case "Status": _changed = Status != _data; Status = _data; break;
					case "Decision": _changed = Decision != _data; Decision = _data; break;
					case "UserName": _changed = UserName != _data; UserName = _data; break;
					case "Password": var password = new Password(data); _changed = !password.Match(Password); if (_changed) { Password = password.Value; _data = password.Value; _display = password.Value; } break;
					case "AgreedDate": _changed = AgreedDate != _data; AgreedDate = _data; break;
					case "AgreedBy": _changed = AgreedBy != _data; AgreedBy = _data; break;
					case "HasIRSReturn": bool bHasIRSReturn = false; if (bool.TryParse(_data, out bHasIRSReturn)) {  _changed = HasIRSReturn != bHasIRSReturn; HasIRSReturn = bHasIRSReturn; }; break;
					case "HasSatAct": bool bHasSatAct = false; if (bool.TryParse(_data, out bHasSatAct)) {  _changed = HasSatAct != bHasSatAct; HasSatAct = bHasSatAct; }; break;
					case "HasTranscript": bool bHasTranscript = false; if (bool.TryParse(_data, out bHasTranscript)) {  _changed = HasTranscript != bHasTranscript; HasTranscript = bHasTranscript; }; break;
					case "HasStatement": bool bHasStatement = false; if (bool.TryParse(_data, out bHasStatement)) {  _changed = HasStatement != bHasStatement; HasStatement = bHasStatement; }; break;
					case "HasPicture": bool bHasPicture = false; if (bool.TryParse(_data, out bHasPicture)) {  _changed = HasPicture != bHasPicture; HasPicture = bHasPicture; }; break;
					case "CandidateSoid": _changed = CandidateSoid != _data; CandidateSoid = _data; break;
					case "MasonicSponsor": _changed = MasonicSponsor != _data; MasonicSponsor = _data; break;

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
			sb.AppendLine("NominationProcessSoid ".PadRight(fieldNameMaxWidth, '.') + " " + NominationProcessSoid);
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("NominationSoid ".PadRight(fieldNameMaxWidth, '.') + " " + NominationSoid);
			sb.AppendLine("NameFirst ".PadRight(fieldNameMaxWidth, '.') + " " + NameFirst);
			sb.AppendLine("NameMiddle ".PadRight(fieldNameMaxWidth, '.') + " " + NameMiddle);
			sb.AppendLine("NameLast ".PadRight(fieldNameMaxWidth, '.') + " " + NameLast);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrLine2 ".PadRight(fieldNameMaxWidth, '.') + " " + AddrLine2);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZip ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZip);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("PhoneType ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneType);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
			sb.AppendLine("SATTotal ".PadRight(fieldNameMaxWidth, '.') + " " + SATTotal.ToString());
			sb.AppendLine("GPANonWeighted ".PadRight(fieldNameMaxWidth, '.') + " " + GPANonWeighted.ToString());
			sb.AppendLine("GPAWeighted ".PadRight(fieldNameMaxWidth, '.') + " " + GPAWeighted.ToString());
			sb.AppendLine("SchoolSoid ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolSoid);
			sb.AppendLine("SchoolName ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolName);
			sb.AppendLine("Rank ".PadRight(fieldNameMaxWidth, '.') + " " + Rank.ToString());
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference.ToString());
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid);
			sb.AppendLine("LetterSentDate ".PadRight(fieldNameMaxWidth, '.') + " " + LetterSentDate);
			sb.AppendLine("StartedDate ".PadRight(fieldNameMaxWidth, '.') + " " + StartedDate);
			sb.AppendLine("SubmittedDate ".PadRight(fieldNameMaxWidth, '.') + " " + SubmittedDate);
			sb.AppendLine("CompletedDate ".PadRight(fieldNameMaxWidth, '.') + " " + CompletedDate);
			sb.AppendLine("RejectedDate ".PadRight(fieldNameMaxWidth, '.') + " " + RejectedDate);
			sb.AppendLine("ApprovedDate ".PadRight(fieldNameMaxWidth, '.') + " " + ApprovedDate);
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status);
			sb.AppendLine("Decision ".PadRight(fieldNameMaxWidth, '.') + " " + Decision);
			sb.AppendLine("UserName ".PadRight(fieldNameMaxWidth, '.') + " " + UserName);
			sb.AppendLine("Password ".PadRight(fieldNameMaxWidth, '.') + " " + Password);
			sb.AppendLine("AgreedDate ".PadRight(fieldNameMaxWidth, '.') + " " + AgreedDate);
			sb.AppendLine("AgreedBy ".PadRight(fieldNameMaxWidth, '.') + " " + AgreedBy);
			sb.AppendLine("HasIRSReturn ".PadRight(fieldNameMaxWidth, '.') + " " + HasIRSReturn.ToString());
			sb.AppendLine("HasSatAct ".PadRight(fieldNameMaxWidth, '.') + " " + HasSatAct.ToString());
			sb.AppendLine("HasTranscript ".PadRight(fieldNameMaxWidth, '.') + " " + HasTranscript.ToString());
			sb.AppendLine("HasStatement ".PadRight(fieldNameMaxWidth, '.') + " " + HasStatement.ToString());
			sb.AppendLine("HasPicture ".PadRight(fieldNameMaxWidth, '.') + " " + HasPicture.ToString());
			sb.AppendLine("CandidateSoid ".PadRight(fieldNameMaxWidth, '.') + " " + CandidateSoid);
			sb.AppendLine("MasonicSponsor ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicSponsor);
			sb.AppendLine("ApplicationSelf ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationSelf.ToRowString());
			sb.AppendLine("ApplicationParents ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationParents.ToRowString());
			sb.AppendLine("ApplicationDependents ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationDependents.Count() + " items");
			sb.AppendLine("DocumentList ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentList.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">NominationProcessSoid [" + NominationProcessSoid + "]< ");
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">NominationSoid [" + NominationSoid + "]< ");
			sb.Append(">NameFirst [" + NameFirst + "]< ");
			sb.Append(">NameMiddle [" + NameMiddle + "]< ");
			sb.Append(">NameLast [" + NameLast + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrLine2 [" + AddrLine2 + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZip [" + AddrZip + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">PhoneType [" + PhoneType + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
			sb.Append(">SATTotal [" + SATTotal.ToString() + "]< ");
			sb.Append(">GPANonWeighted [" + GPANonWeighted.ToString() + "]< ");
			sb.Append(">GPAWeighted [" + GPAWeighted.ToString() + "]< ");
			sb.Append(">SchoolSoid [" + SchoolSoid + "]< ");
			sb.Append(">SchoolName [" + SchoolName + "]< ");
			sb.Append(">Rank [" + Rank.ToString() + "]< ");
			sb.Append(">Reference [" + Reference.ToString() + "]< ");
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">LetterSentDate [" + LetterSentDate + "]< ");
			sb.Append(">StartedDate [" + StartedDate + "]< ");
			sb.Append(">SubmittedDate [" + SubmittedDate + "]< ");
			sb.Append(">CompletedDate [" + CompletedDate + "]< ");
			sb.Append(">RejectedDate [" + RejectedDate + "]< ");
			sb.Append(">ApprovedDate [" + ApprovedDate + "]< ");
			sb.Append(">Status [" + Status + "]< ");
			sb.Append(">Decision [" + Decision + "]< ");
			sb.Append(">UserName [" + UserName + "]< ");
			sb.Append(">Password [" + Password + "]< ");
			sb.Append(">AgreedDate [" + AgreedDate + "]< ");
			sb.Append(">AgreedBy [" + AgreedBy + "]< ");
			sb.Append(">HasIRSReturn [" + HasIRSReturn.ToString() + "]< ");
			sb.Append(">HasSatAct [" + HasSatAct.ToString() + "]< ");
			sb.Append(">HasTranscript [" + HasTranscript.ToString() + "]< ");
			sb.Append(">HasStatement [" + HasStatement.ToString() + "]< ");
			sb.Append(">HasPicture [" + HasPicture.ToString() + "]< ");
			sb.Append(">CandidateSoid [" + CandidateSoid + "]< ");
			sb.Append(">MasonicSponsor [" + MasonicSponsor + "]< ");
			sb.Append(">ApplicationSelf [" + ApplicationSelf.ToRowString() + "]< ");
			sb.Append(">ApplicationParents [" + ApplicationParents.ToRowString() + "]< ");
			sb.Append(">ApplicationDependents [" + ApplicationDependents.Count() + " items]< ");
			sb.Append(">DocumentList [" + DocumentList.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
