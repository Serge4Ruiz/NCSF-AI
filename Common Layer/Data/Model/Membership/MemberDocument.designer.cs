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
	public partial class MemberDocument : Model, IModel
	{
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_DOCUMENTKEY = "DocumentKey";
		public const string FIELD_NAME = "Name";
		public const string FIELD_EMAILEDON = "EmailedOn";
		public const string FIELD_MAILEDON = "MailedOn";
		public const string FIELD_REPLIED = "Replied";


		public enum Fields
		{
			DocumentSoid,
			DocumentKey,
			Name,
			EmailedOn,
			MailedOn,
			Replied,

		}



		public string DocumentSoid { set; get; }
		public string DocumentKey { set; get; }
		public string Name { set; get; }
		public DateTime? EmailedOn { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? Replied { set; get; }


		public MemberDocument() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentSoid": return DocumentSoid;
				case "DocumentKey": return DocumentKey;
				case "Name": return Name;
				case "EmailedOn": return EmailedOn;
				case "MailedOn": return MailedOn;
				case "Replied": return Replied;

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
					case "DocumentKey": _changed = DocumentKey != _data; DocumentKey = _data; break;
					case "Name": _changed = Name != _data; Name = _data; break;
					case "EmailedOn": DateTime dateEmailedOn = new DateTime(); if (DateTime.TryParse(_data, out dateEmailedOn)) { _changed = EmailedOn != dateEmailedOn; EmailedOn = dateEmailedOn; }; break;
					case "MailedOn": DateTime dateMailedOn = new DateTime(); if (DateTime.TryParse(_data, out dateMailedOn)) { _changed = MailedOn != dateMailedOn; MailedOn = dateMailedOn; }; break;
					case "Replied": DateTime dateReplied = new DateTime(); if (DateTime.TryParse(_data, out dateReplied)) { _changed = Replied != dateReplied; Replied = dateReplied; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 14;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid);
			sb.AppendLine("DocumentKey ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentKey);
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("EmailedOn ".PadRight(fieldNameMaxWidth, '.') + " " + EmailedOn.ToString());
			sb.AppendLine("MailedOn ".PadRight(fieldNameMaxWidth, '.') + " " + MailedOn.ToString());
			sb.AppendLine("Replied ".PadRight(fieldNameMaxWidth, '.') + " " + Replied.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">DocumentKey [" + DocumentKey + "]< ");
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">EmailedOn [" + EmailedOn.ToString() + "]< ");
			sb.Append(">MailedOn [" + MailedOn.ToString() + "]< ");
			sb.Append(">Replied [" + Replied.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
