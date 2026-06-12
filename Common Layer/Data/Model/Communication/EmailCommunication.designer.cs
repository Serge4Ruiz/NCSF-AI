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
	public partial class EmailCommunication : Model, IModel
	{
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_SUBJECT = "Subject";
		public const string FIELD_BODY = "Body";
		public const string FIELD_EMAILEDON = "EmailedOn";
		public const string FIELD_MAILEDON = "MailedOn";
		public const string FIELD_RESPONSEDUEON = "ResponseDueOn";
		public const string FIELD_RESPONSE = "Response";


		public enum Fields
		{
			DocumentSoid,
			Subject,
			Body,
			EmailedOn,
			MailedOn,
			ResponseDueOn,
			Response,

		}



		public string DocumentSoid { set; get; }
		public string Subject { set; get; }
		public string Body { set; get; }
		public DateTime? EmailedOn { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? ResponseDueOn { set; get; }
		public string Response { set; get; }


		public EmailCommunication() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentSoid": return DocumentSoid;
				case "Subject": return Subject;
				case "Body": return Body;
				case "EmailedOn": return EmailedOn;
				case "MailedOn": return MailedOn;
				case "ResponseDueOn": return ResponseDueOn;
				case "Response": return Response;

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
					case "DocumentSoid": _changed = DocumentSoid != _data; DocumentSoid = _data; break;
					case "Subject": _changed = Subject != _data; Subject = _data; break;
					case "Body": _changed = Body != _data; Body = _data; break;
					case "EmailedOn": DateTime dateEmailedOn = new DateTime(); if (DateTime.TryParse(_data, out dateEmailedOn)) { _changed = EmailedOn != dateEmailedOn; EmailedOn = dateEmailedOn; }; break;
					case "MailedOn": DateTime dateMailedOn = new DateTime(); if (DateTime.TryParse(_data, out dateMailedOn)) { _changed = MailedOn != dateMailedOn; MailedOn = dateMailedOn; }; break;
					case "ResponseDueOn": DateTime dateResponseDueOn = new DateTime(); if (DateTime.TryParse(_data, out dateResponseDueOn)) { _changed = ResponseDueOn != dateResponseDueOn; ResponseDueOn = dateResponseDueOn; }; break;
					case "Response": _changed = Response != _data; Response = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 15;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid);
			sb.AppendLine("Subject ".PadRight(fieldNameMaxWidth, '.') + " " + Subject);
			sb.AppendLine("Body ".PadRight(fieldNameMaxWidth, '.') + " " + Body);
			sb.AppendLine("EmailedOn ".PadRight(fieldNameMaxWidth, '.') + " " + EmailedOn.ToString());
			sb.AppendLine("MailedOn ".PadRight(fieldNameMaxWidth, '.') + " " + MailedOn.ToString());
			sb.AppendLine("ResponseDueOn ".PadRight(fieldNameMaxWidth, '.') + " " + ResponseDueOn.ToString());
			sb.AppendLine("Response ".PadRight(fieldNameMaxWidth, '.') + " " + Response);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">Subject [" + Subject + "]< ");
			sb.Append(">Body [" + Body + "]< ");
			sb.Append(">EmailedOn [" + EmailedOn.ToString() + "]< ");
			sb.Append(">MailedOn [" + MailedOn.ToString() + "]< ");
			sb.Append(">ResponseDueOn [" + ResponseDueOn.ToString() + "]< ");
			sb.Append(">Response [" + Response + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
