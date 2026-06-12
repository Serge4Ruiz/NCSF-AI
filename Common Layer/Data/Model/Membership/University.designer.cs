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
	public partial class University : Model, IModel
	{
		public const string FIELD_NAME = "Name";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIPCODE = "AddrZipCode";
		public const string FIELD_STUDENTS = "Students";
		public const string FIELD_ADVISORS = "Advisors";


		public enum Fields
		{
			Name,
			AddrStreet,
			AddrCity,
			AddrState,
			AddrZipCode,
			Students,
			Advisors,

		}



		public string Name { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public int Students { set; get; }
		public int Advisors { set; get; }


		public University() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Name": return Name;
				case "AddrStreet": return AddrStreet;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZipCode": return AddrZipCode;
				case "Students": return Students;
				case "Advisors": return Advisors;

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
					case "Name": _changed = Name != _data; Name = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZipCode": _changed = AddrZipCode != _data; AddrZipCode = _data; break;
					case "Students": int iStudents = 0; if (int.TryParse(_data, out iStudents)) { _changed = Students != iStudents; Students = iStudents; }; break;
					case "Advisors": int iAdvisors = 0; if (int.TryParse(_data, out iAdvisors)) { _changed = Advisors != iAdvisors; Advisors = iAdvisors; }; break;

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
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZipCode ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZipCode);
			sb.AppendLine("Students ".PadRight(fieldNameMaxWidth, '.') + " " + Students.ToString());
			sb.AppendLine("Advisors ".PadRight(fieldNameMaxWidth, '.') + " " + Advisors.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZipCode [" + AddrZipCode + "]< ");
			sb.Append(">Students [" + Students.ToString() + "]< ");
			sb.Append(">Advisors [" + Advisors.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
