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
	public partial class SchoolStudent : Model, IModel
	{
		public const string FIELD_NOMINATIONSOID = "NominationSoid";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_FULLNAME = "FullName";
		public const string FIELD_STATUS = "Status";
		public const string FIELD_YEARINNCSF = "YearInNCSF";


		public enum Fields
		{
			NominationSoid,
			MemberSoid,
			FullName,
			Status,
			YearInNCSF,

		}



		public string NominationSoid { set; get; }
		public string MemberSoid { set; get; }
		public string FullName { set; get; }
		public string Status { set; get; }
		public int YearInNCSF { set; get; }


		public SchoolStudent() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "NominationSoid": return NominationSoid;
				case "MemberSoid": return MemberSoid;
				case "FullName": return FullName;
				case "Status": return Status;
				case "YearInNCSF": return YearInNCSF;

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
					case "NominationSoid": _changed = NominationSoid != _data; NominationSoid = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "FullName": _changed = FullName != _data; FullName = _data; break;
					case "Status": _changed = Status != _data; Status = _data; break;
					case "YearInNCSF": int iYearInNCSF = 0; if (int.TryParse(_data, out iYearInNCSF)) { _changed = YearInNCSF != iYearInNCSF; YearInNCSF = iYearInNCSF; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 16;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("NominationSoid ".PadRight(fieldNameMaxWidth, '.') + " " + NominationSoid);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("FullName ".PadRight(fieldNameMaxWidth, '.') + " " + FullName);
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status);
			sb.AppendLine("YearInNCSF ".PadRight(fieldNameMaxWidth, '.') + " " + YearInNCSF.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">NominationSoid [" + NominationSoid + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">FullName [" + FullName + "]< ");
			sb.Append(">Status [" + Status + "]< ");
			sb.Append(">YearInNCSF [" + YearInNCSF.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
