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
	public partial class Applicant : Model, IModel
	{
		public const string FIELD_LETTERSENTON = "LetterSentOn";
		public const string FIELD_STARTEDON = "StartedOn";
		public const string FIELD_SUBMITTEDON = "SubmittedOn";
		public const string FIELD_COMPLETEDON = "CompletedOn";
		public const string FIELD_REJECTEDON = "RejectedOn";
		public const string FIELD_APPROVEDON = "ApprovedOn";
		public const string FIELD_STATUS = "Status";
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_AGREEDON = "AgreedOn";
		public const string FIELD_AGREEDBY = "AgreedBy";
		public const string FIELD_HASIRSRETURN = "HasIRSReturn";
		public const string FIELD_HASSATACT = "HasSatAct";
		public const string FIELD_HASTRANSCRIPT = "HasTranscript";
		public const string FIELD_HASSTATEMENT = "HasStatement";
		public const string FIELD_HASPICTURE = "HasPicture";
		public const string FIELD_APPLICATIONSELF = "ApplicationSelf";
		public const string FIELD_APPLICATIONFAMILY = "ApplicationFamily";
		public const string FIELD_APPLICATIONPARENT1 = "ApplicationParent1";
		public const string FIELD_APPLICATIONPARENT2 = "ApplicationParent2";
		public const string FIELD_APPLICATIONDEPENDENTS = "ApplicationDependents";


		public enum Fields
		{
			LetterSentOn,
			StartedOn,
			SubmittedOn,
			CompletedOn,
			RejectedOn,
			ApprovedOn,
			Status,
			DocumentSoid,
			AgreedOn,
			AgreedBy,
			HasIRSReturn,
			HasSatAct,
			HasTranscript,
			HasStatement,
			HasPicture,
			ApplicationSelf,
			ApplicationFamily,
			ApplicationParent1,
			ApplicationParent2,
			ApplicationDependents,

		}

		private List<string> _documentSoid;
		private ApplicationSelf _ApplicationSelf;
		private ApplicationFamily _ApplicationFamily;
		private ApplicationParent _ApplicationParent1;
		private ApplicationParent _ApplicationParent2;
		private List<ApplicationDependent> _applicationDependents;


		public string LetterSentOn { set; get; }
		public string StartedOn { set; get; }
		public string SubmittedOn { set; get; }
		public string CompletedOn { set; get; }
		public string RejectedOn { set; get; }
		public string ApprovedOn { set; get; }
		public string Status { set; get; }
		public List<string> DocumentSoid { set { _documentSoid = value; } get { return _documentSoid ?? (_documentSoid = new List<string>()); } }
		public string AgreedOn { set; get; }
		public string AgreedBy { set; get; }
		public bool HasIRSReturn { set; get; }
		public bool HasSatAct { set; get; }
		public bool HasTranscript { set; get; }
		public bool HasStatement { set; get; }
		public bool HasPicture { set; get; }
		public ApplicationSelf ApplicationSelf { set { _ApplicationSelf = value; } get { return _ApplicationSelf ?? (_ApplicationSelf = new ApplicationSelf()); } }
		public ApplicationFamily ApplicationFamily { set { _ApplicationFamily = value; } get { return _ApplicationFamily ?? (_ApplicationFamily = new ApplicationFamily()); } }
		public ApplicationParent ApplicationParent1 { set { _ApplicationParent1 = value; } get { return _ApplicationParent1 ?? (_ApplicationParent1 = new ApplicationParent()); } }
		public ApplicationParent ApplicationParent2 { set { _ApplicationParent2 = value; } get { return _ApplicationParent2 ?? (_ApplicationParent2 = new ApplicationParent()); } }
		public List<ApplicationDependent> ApplicationDependents { set { _applicationDependents = value; } get { return _applicationDependents ?? (_applicationDependents = new List<ApplicationDependent>()); } }


		public Applicant() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "LetterSentOn": return LetterSentOn;
				case "StartedOn": return StartedOn;
				case "SubmittedOn": return SubmittedOn;
				case "CompletedOn": return CompletedOn;
				case "RejectedOn": return RejectedOn;
				case "ApprovedOn": return ApprovedOn;
				case "Status": return Status;
				case "DocumentSoid": return DocumentSoid;
				case "AgreedOn": return AgreedOn;
				case "AgreedBy": return AgreedBy;
				case "HasIRSReturn": return HasIRSReturn;
				case "HasSatAct": return HasSatAct;
				case "HasTranscript": return HasTranscript;
				case "HasStatement": return HasStatement;
				case "HasPicture": return HasPicture;
				case "ApplicationSelf": return ApplicationSelf;
				case "ApplicationFamily": return ApplicationFamily;
				case "ApplicationParent1": return ApplicationParent1;
				case "ApplicationParent2": return ApplicationParent2;
				case "ApplicationDependents": return ApplicationDependents;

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
					case "LetterSentOn": _changed = LetterSentOn != _data; LetterSentOn = _data; break;
					case "StartedOn": _changed = StartedOn != _data; StartedOn = _data; break;
					case "SubmittedOn": _changed = SubmittedOn != _data; SubmittedOn = _data; break;
					case "CompletedOn": _changed = CompletedOn != _data; CompletedOn = _data; break;
					case "RejectedOn": _changed = RejectedOn != _data; RejectedOn = _data; break;
					case "ApprovedOn": _changed = ApprovedOn != _data; ApprovedOn = _data; break;
					case "Status": _changed = Status != _data; Status = _data; break;
					case "AgreedOn": _changed = AgreedOn != _data; AgreedOn = _data; break;
					case "AgreedBy": _changed = AgreedBy != _data; AgreedBy = _data; break;
					case "HasIRSReturn": bool bHasIRSReturn = false; if (bool.TryParse(_data, out bHasIRSReturn)) {  _changed = HasIRSReturn != bHasIRSReturn; HasIRSReturn = bHasIRSReturn; }; break;
					case "HasSatAct": bool bHasSatAct = false; if (bool.TryParse(_data, out bHasSatAct)) {  _changed = HasSatAct != bHasSatAct; HasSatAct = bHasSatAct; }; break;
					case "HasTranscript": bool bHasTranscript = false; if (bool.TryParse(_data, out bHasTranscript)) {  _changed = HasTranscript != bHasTranscript; HasTranscript = bHasTranscript; }; break;
					case "HasStatement": bool bHasStatement = false; if (bool.TryParse(_data, out bHasStatement)) {  _changed = HasStatement != bHasStatement; HasStatement = bHasStatement; }; break;
					case "HasPicture": bool bHasPicture = false; if (bool.TryParse(_data, out bHasPicture)) {  _changed = HasPicture != bHasPicture; HasPicture = bHasPicture; }; break;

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
			sb.AppendLine("LetterSentOn ".PadRight(fieldNameMaxWidth, '.') + " " + LetterSentOn);
			sb.AppendLine("StartedOn ".PadRight(fieldNameMaxWidth, '.') + " " + StartedOn);
			sb.AppendLine("SubmittedOn ".PadRight(fieldNameMaxWidth, '.') + " " + SubmittedOn);
			sb.AppendLine("CompletedOn ".PadRight(fieldNameMaxWidth, '.') + " " + CompletedOn);
			sb.AppendLine("RejectedOn ".PadRight(fieldNameMaxWidth, '.') + " " + RejectedOn);
			sb.AppendLine("ApprovedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ApprovedOn);
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status);
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid.Count() + " items");
			sb.AppendLine("AgreedOn ".PadRight(fieldNameMaxWidth, '.') + " " + AgreedOn);
			sb.AppendLine("AgreedBy ".PadRight(fieldNameMaxWidth, '.') + " " + AgreedBy);
			sb.AppendLine("HasIRSReturn ".PadRight(fieldNameMaxWidth, '.') + " " + HasIRSReturn.ToString());
			sb.AppendLine("HasSatAct ".PadRight(fieldNameMaxWidth, '.') + " " + HasSatAct.ToString());
			sb.AppendLine("HasTranscript ".PadRight(fieldNameMaxWidth, '.') + " " + HasTranscript.ToString());
			sb.AppendLine("HasStatement ".PadRight(fieldNameMaxWidth, '.') + " " + HasStatement.ToString());
			sb.AppendLine("HasPicture ".PadRight(fieldNameMaxWidth, '.') + " " + HasPicture.ToString());
			sb.AppendLine("ApplicationSelf ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationSelf.ToRowString());
			sb.AppendLine("ApplicationFamily ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationFamily.ToRowString());
			sb.AppendLine("ApplicationParent1 ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationParent1.ToRowString());
			sb.AppendLine("ApplicationParent2 ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationParent2.ToRowString());
			sb.AppendLine("ApplicationDependents ".PadRight(fieldNameMaxWidth, '.') + " " + ApplicationDependents.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">LetterSentOn [" + LetterSentOn + "]< ");
			sb.Append(">StartedOn [" + StartedOn + "]< ");
			sb.Append(">SubmittedOn [" + SubmittedOn + "]< ");
			sb.Append(">CompletedOn [" + CompletedOn + "]< ");
			sb.Append(">RejectedOn [" + RejectedOn + "]< ");
			sb.Append(">ApprovedOn [" + ApprovedOn + "]< ");
			sb.Append(">Status [" + Status + "]< ");
			sb.Append(">DocumentSoid [" + DocumentSoid.Count() + " items]< ");
			sb.Append(">AgreedOn [" + AgreedOn + "]< ");
			sb.Append(">AgreedBy [" + AgreedBy + "]< ");
			sb.Append(">HasIRSReturn [" + HasIRSReturn.ToString() + "]< ");
			sb.Append(">HasSatAct [" + HasSatAct.ToString() + "]< ");
			sb.Append(">HasTranscript [" + HasTranscript.ToString() + "]< ");
			sb.Append(">HasStatement [" + HasStatement.ToString() + "]< ");
			sb.Append(">HasPicture [" + HasPicture.ToString() + "]< ");
			sb.Append(">ApplicationSelf [" + ApplicationSelf.ToRowString() + "]< ");
			sb.Append(">ApplicationFamily [" + ApplicationFamily.ToRowString() + "]< ");
			sb.Append(">ApplicationParent1 [" + ApplicationParent1.ToRowString() + "]< ");
			sb.Append(">ApplicationParent2 [" + ApplicationParent2.ToRowString() + "]< ");
			sb.Append(">ApplicationDependents [" + ApplicationDependents.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
