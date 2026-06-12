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
	public partial class AlumniGroupMember : Model, IModel
	{
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";


		public enum Fields
		{
			MemberSoid,
			MemberName,

		}



		public string MemberSoid { set; get; }
		public string MemberName { set; get; }


		public AlumniGroupMember() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;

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
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
