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
	public partial class Application : Model, IModel
	{
		public const string FIELD_YEAR = "Year";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_RANK = "Rank";
		public const string FIELD_USERNAME = "Username";
		public const string FIELD_PASSWORD = "Password";
		public const string FIELD_REFERENCE = "Reference";
		public const string FIELD_ACCESSCODE = "AccessCode";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_OUTCOME = "Outcome";
		public const string FIELD_NAMEFIRST = "NameFirst";
		public const string FIELD_NAMEMIDDLE = "NameMiddle";
		public const string FIELD_NAMELAST = "NameLast";
		public const string FIELD_FULLNAME = "FullName";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRLINE2 = "AddrLine2";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIPCODE = "AddrZipCode";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_PHONETYPE = "PhoneType";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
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
		public const string FIELD_HASSPONSOR = "HasSponsor";
		public const string FIELD_HASRECOMMENDATION = "HasRecommendation";


		public enum Fields
		{
			Year,
			Notes,
			Rank,
			Username,
			Password,
			Reference,
			AccessCode,
			MemberSoid,
			Outcome,
			NameFirst,
			NameMiddle,
			NameLast,
			FullName,
			AddrStreet,
			AddrLine2,
			AddrCity,
			AddrState,
			AddrZipCode,
			PhoneNumber,
			PhoneType,
			EmailAddress,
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
			HasSponsor,
			HasRecommendation,

		}



		public int Year { set; get; }
		public string Notes { set; get; }
		public int Rank { set; get; }
		public string Username { set; get; }
		public string Password { set; get; }
		public Guid Reference { set; get; }
		public string AccessCode { set; get; }
		public string MemberSoid { set; get; }
		public string Outcome { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string FullName { set; get; }
		public string AddrStreet { set; get; }
		public string AddrLine2 { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public string PhoneNumber { set; get; }
		public string PhoneType { set; get; }
		public string EmailAddress { set; get; }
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
		public bool HasSponsor { set; get; }
		public bool HasRecommendation { set; get; }


		public Application() {
			Reference = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Year": return Year;
				case "Notes": return Notes;
				case "Rank": return Rank;
				case "Username": return Username;
				case "Password": return Password;
				case "Reference": return Reference;
				case "AccessCode": return AccessCode;
				case "MemberSoid": return MemberSoid;
				case "Outcome": return Outcome;
				case "NameFirst": return NameFirst;
				case "NameMiddle": return NameMiddle;
				case "NameLast": return NameLast;
				case "FullName": return FullName;
				case "AddrStreet": return AddrStreet;
				case "AddrLine2": return AddrLine2;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZipCode": return AddrZipCode;
				case "PhoneNumber": return PhoneNumber;
				case "PhoneType": return PhoneType;
				case "EmailAddress": return EmailAddress;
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
				case "HasSponsor": return HasSponsor;
				case "HasRecommendation": return HasRecommendation;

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
					case "Year": int iYear = 0; if (int.TryParse(_data, out iYear)) { _changed = Year != iYear; Year = iYear; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "Rank": int iRank = 0; if (int.TryParse(_data, out iRank)) { _changed = Rank != iRank; Rank = iRank; }; break;
					case "Username": _changed = Username != _data; Username = _data; break;
					case "Password": var password = new Password(data); _changed = !password.Match(Password); if (_changed) { Password = password.Value; _data = password.Value; _display = password.Value; } break;

					case "AccessCode": _changed = AccessCode != _data; AccessCode = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "Outcome": _changed = Outcome != _data; Outcome = _data; break;
					case "NameFirst": _changed = NameFirst != _data; NameFirst = _data; break;
					case "NameMiddle": _changed = NameMiddle != _data; NameMiddle = _data; break;
					case "NameLast": _changed = NameLast != _data; NameLast = _data; break;
					case "FullName": _changed = FullName != _data; FullName = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrLine2": _changed = AddrLine2 != _data; AddrLine2 = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZipCode": _changed = AddrZipCode != _data; AddrZipCode = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "PhoneType": _changed = PhoneType != _data; PhoneType = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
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
					case "HasSponsor": bool bHasSponsor = false; if (bool.TryParse(_data, out bHasSponsor)) {  _changed = HasSponsor != bHasSponsor; HasSponsor = bHasSponsor; }; break;
					case "HasRecommendation": bool bHasRecommendation = false; if (bool.TryParse(_data, out bHasRecommendation)) {  _changed = HasRecommendation != bHasRecommendation; HasRecommendation = bHasRecommendation; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 20;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Rank ".PadRight(fieldNameMaxWidth, '.') + " " + Rank.ToString());
			sb.AppendLine("Username ".PadRight(fieldNameMaxWidth, '.') + " " + Username);
			sb.AppendLine("Password ".PadRight(fieldNameMaxWidth, '.') + " " + Password);
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference.ToString());
			sb.AppendLine("AccessCode ".PadRight(fieldNameMaxWidth, '.') + " " + AccessCode);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("Outcome ".PadRight(fieldNameMaxWidth, '.') + " " + Outcome);
			sb.AppendLine("NameFirst ".PadRight(fieldNameMaxWidth, '.') + " " + NameFirst);
			sb.AppendLine("NameMiddle ".PadRight(fieldNameMaxWidth, '.') + " " + NameMiddle);
			sb.AppendLine("NameLast ".PadRight(fieldNameMaxWidth, '.') + " " + NameLast);
			sb.AppendLine("FullName ".PadRight(fieldNameMaxWidth, '.') + " " + FullName);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrLine2 ".PadRight(fieldNameMaxWidth, '.') + " " + AddrLine2);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZipCode);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("PhoneType ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneType);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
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
			sb.AppendLine("HasSponsor ".PadRight(fieldNameMaxWidth, '.') + " " + HasSponsor.ToString());
			sb.AppendLine("HasRecommendation ".PadRight(fieldNameMaxWidth, '.') + " " + HasRecommendation.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Rank [" + Rank.ToString() + "]< ");
			sb.Append(">Username [" + Username + "]< ");
			sb.Append(">Password [" + Password + "]< ");
			sb.Append(">Reference [" + Reference.ToString() + "]< ");
			sb.Append(">AccessCode [" + AccessCode + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">Outcome [" + Outcome + "]< ");
			sb.Append(">NameFirst [" + NameFirst + "]< ");
			sb.Append(">NameMiddle [" + NameMiddle + "]< ");
			sb.Append(">NameLast [" + NameLast + "]< ");
			sb.Append(">FullName [" + FullName + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrLine2 [" + AddrLine2 + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZipCode [" + AddrZipCode + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">PhoneType [" + PhoneType + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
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
			sb.Append(">HasSponsor [" + HasSponsor.ToString() + "]< ");
			sb.Append(">HasRecommendation [" + HasRecommendation.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
