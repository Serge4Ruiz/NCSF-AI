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
	public partial class StatusHistory : Model, IModel
	{
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_CHANGEDON = "ChangedOn";
		public const string FIELD_STATUS = "Status";
		public const string FIELD_NOTES = "Notes";


		public enum Fields
		{
			MemberSoid,
			ChangedOn,
			Status,
			Notes,

		}



		public string MemberSoid { set; get; }
		public DateTime ChangedOn { set; get; }
		public string Status { set; get; }
		public string Notes { set; get; }


		public StatusHistory() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberSoid": return MemberSoid;
				case "ChangedOn": return ChangedOn;
				case "Status": return Status;
				case "Notes": return Notes;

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
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "ChangedOn": DateTime dateChangedOn = new DateTime(); if (DateTime.TryParse(_data, out dateChangedOn)) { _changed = ChangedOn != dateChangedOn; ChangedOn = dateChangedOn; }; break;
					case "Status": _changed = Status != _data; Status = _data; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 12;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("ChangedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ChangedOn.ToString());
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status);
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">ChangedOn [" + ChangedOn.ToString() + "]< ");
			sb.Append(">Status [" + Status + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
