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
	public partial class MemberChange : Model, IModel
	{
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_OBJECTNAME = "ObjectName";
		public const string FIELD_RECORDSOID = "RecordSoid";
		public const string FIELD_FIELDNAME = "FieldName";
		public const string FIELD_OLDVALUE = "OldValue";
		public const string FIELD_NEWVALUE = "NewValue";
		public const string FIELD_MEMBERCHANGEREVIEWERS = "MemberChangeReviewers";


		public enum Fields
		{
			MemberSoid,
			MemberName,
			ObjectName,
			RecordSoid,
			FieldName,
			OldValue,
			NewValue,
			MemberChangeReviewers,

		}

		private List<MemberChangeReviewer> _memberChangeReviewers;


		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string ObjectName { set; get; }
		public string RecordSoid { set; get; }
		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }
		public List<MemberChangeReviewer> MemberChangeReviewers { set { _memberChangeReviewers = value; } get { return _memberChangeReviewers ?? (_memberChangeReviewers = new List<MemberChangeReviewer>()); } }


		public MemberChange() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;
				case "ObjectName": return ObjectName;
				case "RecordSoid": return RecordSoid;
				case "FieldName": return FieldName;
				case "OldValue": return OldValue;
				case "NewValue": return NewValue;
				case "MemberChangeReviewers": return MemberChangeReviewers;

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
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "ObjectName": _changed = ObjectName != _data; ObjectName = _data; break;
					case "RecordSoid": _changed = RecordSoid != _data; RecordSoid = _data; break;
					case "FieldName": _changed = FieldName != _data; FieldName = _data; break;
					case "OldValue": _changed = OldValue != _data; OldValue = _data; break;
					case "NewValue": _changed = NewValue != _data; NewValue = _data; break;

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
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("ObjectName ".PadRight(fieldNameMaxWidth, '.') + " " + ObjectName);
			sb.AppendLine("RecordSoid ".PadRight(fieldNameMaxWidth, '.') + " " + RecordSoid);
			sb.AppendLine("FieldName ".PadRight(fieldNameMaxWidth, '.') + " " + FieldName);
			sb.AppendLine("OldValue ".PadRight(fieldNameMaxWidth, '.') + " " + OldValue);
			sb.AppendLine("NewValue ".PadRight(fieldNameMaxWidth, '.') + " " + NewValue);
			sb.AppendLine("MemberChangeReviewers ".PadRight(fieldNameMaxWidth, '.') + " " + MemberChangeReviewers.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">ObjectName [" + ObjectName + "]< ");
			sb.Append(">RecordSoid [" + RecordSoid + "]< ");
			sb.Append(">FieldName [" + FieldName + "]< ");
			sb.Append(">OldValue [" + OldValue + "]< ");
			sb.Append(">NewValue [" + NewValue + "]< ");
			sb.Append(">MemberChangeReviewers [" + MemberChangeReviewers.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
