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
	public partial class Note : Model, IModel
	{
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_ACCOUNTSOID = "AccountSoid";
		public const string FIELD_TAKENON = "TakenOn";
		public const string FIELD_CONTENT = "Content";


		public enum Fields
		{
			MemberSoid,
			MemberName,
			AccountSoid,
			TakenOn,
			Content,

		}



		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string AccountSoid { set; get; }
		public DateTime TakenOn { set; get; }
		public string Content { set; get; }


		public Note() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;
				case "AccountSoid": return AccountSoid;
				case "TakenOn": return TakenOn;
				case "Content": return Content;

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
					case "AccountSoid": _changed = AccountSoid != _data; AccountSoid = _data; break;
					case "TakenOn": DateTime dateTakenOn = new DateTime(); if (DateTime.TryParse(_data, out dateTakenOn)) { _changed = TakenOn != dateTakenOn; TakenOn = dateTakenOn; }; break;
					case "Content": _changed = Content != _data; Content = _data; break;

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
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("AccountSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AccountSoid);
			sb.AppendLine("TakenOn ".PadRight(fieldNameMaxWidth, '.') + " " + TakenOn.ToString());
			sb.AppendLine("Content ".PadRight(fieldNameMaxWidth, '.') + " " + Content);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">AccountSoid [" + AccountSoid + "]< ");
			sb.Append(">TakenOn [" + TakenOn.ToString() + "]< ");
			sb.Append(">Content [" + Content + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
