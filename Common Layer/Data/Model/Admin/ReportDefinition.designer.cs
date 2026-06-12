using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Admin
{
	public partial class ReportDefinition : Model, IModel
	{
		public const string FIELD_NAME = "Name";
		public const string FIELD_PATH = "Path";
		public const string FIELD_LASTRUNON = "LastRunOn";
		public const string FIELD_NEXTRUNON = "NextRunOn";


		public enum Fields
		{
			Name,
			Path,
			LastRunOn,
			NextRunOn,

		}



		public string Name { set; get; }
		public string Path { set; get; }
		public DateTime? LastRunOn { set; get; }
		public DateTime? NextRunOn { set; get; }


		public ReportDefinition() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Name": return Name;
				case "Path": return Path;
				case "LastRunOn": return LastRunOn;
				case "NextRunOn": return NextRunOn;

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
					case "Path": _changed = Path != _data; Path = _data; break;
					case "LastRunOn": DateTime dateLastRunOn = new DateTime(); if (DateTime.TryParse(_data, out dateLastRunOn)) { _changed = LastRunOn != dateLastRunOn; LastRunOn = dateLastRunOn; }; break;
					case "NextRunOn": DateTime dateNextRunOn = new DateTime(); if (DateTime.TryParse(_data, out dateNextRunOn)) { _changed = NextRunOn != dateNextRunOn; NextRunOn = dateNextRunOn; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 11;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("Path ".PadRight(fieldNameMaxWidth, '.') + " " + Path);
			sb.AppendLine("LastRunOn ".PadRight(fieldNameMaxWidth, '.') + " " + LastRunOn.ToString());
			sb.AppendLine("NextRunOn ".PadRight(fieldNameMaxWidth, '.') + " " + NextRunOn.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">Path [" + Path + "]< ");
			sb.Append(">LastRunOn [" + LastRunOn.ToString() + "]< ");
			sb.Append(">NextRunOn [" + NextRunOn.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
