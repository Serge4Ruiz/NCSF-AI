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
	public partial class EmailSent : Model, IModel
	{
		public const string FIELD_TO = "To";
		public const string FIELD_FROM = "From";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_SUBJECT = "Subject";
		public const string FIELD_BODY = "Body";
		public const string FIELD_SENTON = "SentOn";
		public const string FIELD_SENT = "Sent";
		public const string FIELD_RECEIPT = "Receipt";
		public const string FIELD_ERROR = "Error";
		public const string FIELD_HANDLED = "Handled";
		public const string FIELD_RELATEDSOID = "RelatedSoid";


		public enum Fields
		{
			To,
			From,
			MemberName,
			MemberSoid,
			Subject,
			Body,
			SentOn,
			Sent,
			Receipt,
			Error,
			Handled,
			RelatedSoid,

		}



		public string To { set; get; }
		public string From { set; get; }
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string Subject { set; get; }
		public string Body { set; get; }
		public DateTime SentOn { set; get; }
		public bool Sent { set; get; }
		public string Receipt { set; get; }
		public string Error { set; get; }
		public bool Handled { set; get; }
		public int? RelatedSoid { set; get; }


		public EmailSent() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "To": return To;
				case "From": return From;
				case "MemberName": return MemberName;
				case "MemberSoid": return MemberSoid;
				case "Subject": return Subject;
				case "Body": return Body;
				case "SentOn": return SentOn;
				case "Sent": return Sent;
				case "Receipt": return Receipt;
				case "Error": return Error;
				case "Handled": return Handled;
				case "RelatedSoid": return RelatedSoid;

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
					case "To": _changed = To != _data; To = _data; break;
					case "From": _changed = From != _data; From = _data; break;
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "Subject": _changed = Subject != _data; Subject = _data; break;
					case "Body": _changed = Body != _data; Body = _data; break;
					case "SentOn": DateTime dateSentOn = new DateTime(); if (DateTime.TryParse(_data, out dateSentOn)) { _changed = SentOn != dateSentOn; SentOn = dateSentOn; }; break;
					case "Sent": bool bSent = false; if (bool.TryParse(_data, out bSent)) {  _changed = Sent != bSent; Sent = bSent; }; break;
					case "Receipt": _changed = Receipt != _data; Receipt = _data; break;
					case "Error": _changed = Error != _data; Error = _data; break;
					case "Handled": bool bHandled = false; if (bool.TryParse(_data, out bHandled)) {  _changed = Handled != bHandled; Handled = bHandled; }; break;
					case "RelatedSoid": int iRelatedSoid = 0; if (int.TryParse(_data, out iRelatedSoid)) { _changed = RelatedSoid != iRelatedSoid; RelatedSoid = iRelatedSoid; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 13;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("To ".PadRight(fieldNameMaxWidth, '.') + " " + To);
			sb.AppendLine("From ".PadRight(fieldNameMaxWidth, '.') + " " + From);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("Subject ".PadRight(fieldNameMaxWidth, '.') + " " + Subject);
			sb.AppendLine("Body ".PadRight(fieldNameMaxWidth, '.') + " " + Body);
			sb.AppendLine("SentOn ".PadRight(fieldNameMaxWidth, '.') + " " + SentOn.ToString());
			sb.AppendLine("Sent ".PadRight(fieldNameMaxWidth, '.') + " " + Sent.ToString());
			sb.AppendLine("Receipt ".PadRight(fieldNameMaxWidth, '.') + " " + Receipt);
			sb.AppendLine("Error ".PadRight(fieldNameMaxWidth, '.') + " " + Error);
			sb.AppendLine("Handled ".PadRight(fieldNameMaxWidth, '.') + " " + Handled.ToString());
			sb.AppendLine("RelatedSoid ".PadRight(fieldNameMaxWidth, '.') + " " + RelatedSoid.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">To [" + To + "]< ");
			sb.Append(">From [" + From + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">Subject [" + Subject + "]< ");
			sb.Append(">Body [" + Body + "]< ");
			sb.Append(">SentOn [" + SentOn.ToString() + "]< ");
			sb.Append(">Sent [" + Sent.ToString() + "]< ");
			sb.Append(">Receipt [" + Receipt + "]< ");
			sb.Append(">Error [" + Error + "]< ");
			sb.Append(">Handled [" + Handled.ToString() + "]< ");
			sb.Append(">RelatedSoid [" + RelatedSoid.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
