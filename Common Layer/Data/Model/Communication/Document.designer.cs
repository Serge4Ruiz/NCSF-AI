using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Communication
{
	public partial class Document : Model, IModel
	{
		public const string FIELD_DOCUMENTBATCHSOID = "DocumentBatchSoid";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_YEAR = "Year";
		public const string FIELD_YEARINCOLLEGE = "YearInCollege";
		public const string FIELD_ADVISORSOID = "AdvisorSoid";
		public const string FIELD_DOCUMENTNAME = "DocumentName";
		public const string FIELD_MAILEDON = "MailedOn";
		public const string FIELD_EMAILEDON = "EmailedOn";
		public const string FIELD_CONTENT = "Content";
		public const string FIELD_EMAILSENTSOID = "EmailSentSoid";
		public const string FIELD_VIEWEDON = "ViewedOn";
		public const string FIELD_COMPLETEDON = "CompletedOn";
		public const string FIELD_REPLIEDON = "RepliedOn";
		public const string FIELD_DUEON = "DueOn";
		public const string FIELD_DUEDATE = "DueDate";
		public const string FIELD_REFERENCE = "Reference";


		public enum Fields
		{
			DocumentBatchSoid,
			MemberSoid,
			Year,
			YearInCollege,
			AdvisorSoid,
			DocumentName,
			MailedOn,
			EmailedOn,
			Content,
			EmailSentSoid,
			ViewedOn,
			CompletedOn,
			RepliedOn,
			DueOn,
			DueDate,
			Reference,

		}



		public string DocumentBatchSoid { set; get; }
		public string MemberSoid { set; get; }
		public int Year { set; get; }
		public string YearInCollege { set; get; }
		public string AdvisorSoid { set; get; }
		public string DocumentName { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? EmailedOn { set; get; }
		public string Content { set; get; }
		public string EmailSentSoid { set; get; }
		public DateTime? ViewedOn { set; get; }
		public DateTime? CompletedOn { set; get; }
		public DateTime? RepliedOn { set; get; }
		public DateTime? DueOn { set; get; }
		public string DueDate { set; get; }
		public Guid Reference { set; get; }


		public Document() {
			Reference = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentBatchSoid": return DocumentBatchSoid;
				case "MemberSoid": return MemberSoid;
				case "Year": return Year;
				case "YearInCollege": return YearInCollege;
				case "AdvisorSoid": return AdvisorSoid;
				case "DocumentName": return DocumentName;
				case "MailedOn": return MailedOn;
				case "EmailedOn": return EmailedOn;
				case "Content": return Content;
				case "EmailSentSoid": return EmailSentSoid;
				case "ViewedOn": return ViewedOn;
				case "CompletedOn": return CompletedOn;
				case "RepliedOn": return RepliedOn;
				case "DueOn": return DueOn;
				case "DueDate": return DueDate;
				case "Reference": return Reference;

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
					case "DocumentBatchSoid": _changed = DocumentBatchSoid != _data; DocumentBatchSoid = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "Year": int iYear = 0; if (int.TryParse(_data, out iYear)) { _changed = Year != iYear; Year = iYear; }; break;
					case "YearInCollege": _changed = YearInCollege != _data; YearInCollege = _data; break;
					case "AdvisorSoid": _changed = AdvisorSoid != _data; AdvisorSoid = _data; break;
					case "DocumentName": _changed = DocumentName != _data; DocumentName = _data; break;
					case "MailedOn": DateTime dateMailedOn = new DateTime(); if (DateTime.TryParse(_data, out dateMailedOn)) { _changed = MailedOn != dateMailedOn; MailedOn = dateMailedOn; }; break;
					case "EmailedOn": DateTime dateEmailedOn = new DateTime(); if (DateTime.TryParse(_data, out dateEmailedOn)) { _changed = EmailedOn != dateEmailedOn; EmailedOn = dateEmailedOn; }; break;
					case "Content": _changed = Content != _data; Content = _data; break;
					case "EmailSentSoid": _changed = EmailSentSoid != _data; EmailSentSoid = _data; break;
					case "ViewedOn": DateTime dateViewedOn = new DateTime(); if (DateTime.TryParse(_data, out dateViewedOn)) { _changed = ViewedOn != dateViewedOn; ViewedOn = dateViewedOn; }; break;
					case "CompletedOn": DateTime dateCompletedOn = new DateTime(); if (DateTime.TryParse(_data, out dateCompletedOn)) { _changed = CompletedOn != dateCompletedOn; CompletedOn = dateCompletedOn; }; break;
					case "RepliedOn": DateTime dateRepliedOn = new DateTime(); if (DateTime.TryParse(_data, out dateRepliedOn)) { _changed = RepliedOn != dateRepliedOn; RepliedOn = dateRepliedOn; }; break;
					case "DueOn": DateTime dateDueOn = new DateTime(); if (DateTime.TryParse(_data, out dateDueOn)) { _changed = DueOn != dateDueOn; DueOn = dateDueOn; }; break;
					case "DueDate": _changed = DueDate != _data; DueDate = _data; break;


				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 19;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("DocumentBatchSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentBatchSoid);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("YearInCollege ".PadRight(fieldNameMaxWidth, '.') + " " + YearInCollege);
			sb.AppendLine("AdvisorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorSoid);
			sb.AppendLine("DocumentName ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentName);
			sb.AppendLine("MailedOn ".PadRight(fieldNameMaxWidth, '.') + " " + MailedOn.ToString());
			sb.AppendLine("EmailedOn ".PadRight(fieldNameMaxWidth, '.') + " " + EmailedOn.ToString());
			sb.AppendLine("Content ".PadRight(fieldNameMaxWidth, '.') + " " + Content);
			sb.AppendLine("EmailSentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + EmailSentSoid);
			sb.AppendLine("ViewedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ViewedOn.ToString());
			sb.AppendLine("CompletedOn ".PadRight(fieldNameMaxWidth, '.') + " " + CompletedOn.ToString());
			sb.AppendLine("RepliedOn ".PadRight(fieldNameMaxWidth, '.') + " " + RepliedOn.ToString());
			sb.AppendLine("DueOn ".PadRight(fieldNameMaxWidth, '.') + " " + DueOn.ToString());
			sb.AppendLine("DueDate ".PadRight(fieldNameMaxWidth, '.') + " " + DueDate);
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentBatchSoid [" + DocumentBatchSoid + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">YearInCollege [" + YearInCollege + "]< ");
			sb.Append(">AdvisorSoid [" + AdvisorSoid + "]< ");
			sb.Append(">DocumentName [" + DocumentName + "]< ");
			sb.Append(">MailedOn [" + MailedOn.ToString() + "]< ");
			sb.Append(">EmailedOn [" + EmailedOn.ToString() + "]< ");
			sb.Append(">Content [" + Content + "]< ");
			sb.Append(">EmailSentSoid [" + EmailSentSoid + "]< ");
			sb.Append(">ViewedOn [" + ViewedOn.ToString() + "]< ");
			sb.Append(">CompletedOn [" + CompletedOn.ToString() + "]< ");
			sb.Append(">RepliedOn [" + RepliedOn.ToString() + "]< ");
			sb.Append(">DueOn [" + DueOn.ToString() + "]< ");
			sb.Append(">DueDate [" + DueDate + "]< ");
			sb.Append(">Reference [" + Reference.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
