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
	public partial class TaskComment : Model, IModel
	{
		public const string FIELD_AUTHORSOID = "AuthorSoid";
		public const string FIELD_AUTHORNAME = "AuthorName";
		public const string FIELD_CONTENT = "Content";


		public enum Fields
		{
			AuthorSoid,
			AuthorName,
			Content,

		}



		public string AuthorSoid { set; get; }
		public string AuthorName { set; get; }
		public string Content { set; get; }


		public TaskComment() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "AuthorSoid": return AuthorSoid;
				case "AuthorName": return AuthorName;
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
					case "AuthorSoid": _changed = AuthorSoid != _data; AuthorSoid = _data; break;
					case "AuthorName": _changed = AuthorName != _data; AuthorName = _data; break;
					case "Content": _changed = Content != _data; Content = _data; break;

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
			sb.AppendLine("AuthorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AuthorSoid);
			sb.AppendLine("AuthorName ".PadRight(fieldNameMaxWidth, '.') + " " + AuthorName);
			sb.AppendLine("Content ".PadRight(fieldNameMaxWidth, '.') + " " + Content);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">AuthorSoid [" + AuthorSoid + "]< ");
			sb.Append(">AuthorName [" + AuthorName + "]< ");
			sb.Append(">Content [" + Content + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
