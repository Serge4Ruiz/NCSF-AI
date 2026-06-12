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
	public partial class BlogPost : Model, IModel
	{
		public const string FIELD_ACTIVE = "Active";
		public const string FIELD_AUTHOR = "Author";
		public const string FIELD_PUBLISHON = "PublishOn";
		public const string FIELD_SUBJECT = "Subject";
		public const string FIELD_SYNOPSIS = "Synopsis";
		public const string FIELD_BODY = "Body";
		public const string FIELD_TAGS = "Tags";
		public const string FIELD_CATEGORY = "Category";
		public const string FIELD_COMMENTS = "Comments";


		public enum Fields
		{
			Active,
			Author,
			PublishOn,
			Subject,
			Synopsis,
			Body,
			Tags,
			Category,
			Comments,

		}

		private List<string> _tags;
		private List<BlogPostComment> _comments;


		public bool Active { set; get; }
		public string Author { set; get; }
		public DateTime? PublishOn { set; get; }
		public string Subject { set; get; }
		public string Synopsis { set; get; }
		public string Body { set; get; }
		public List<string> Tags { set { _tags = value; } get { return _tags ?? (_tags = new List<string>()); } }
		public string Category { set; get; }
		public List<BlogPostComment> Comments { set { _comments = value; } get { return _comments ?? (_comments = new List<BlogPostComment>()); } }


		public BlogPost() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Active": return Active;
				case "Author": return Author;
				case "PublishOn": return PublishOn;
				case "Subject": return Subject;
				case "Synopsis": return Synopsis;
				case "Body": return Body;
				case "Tags": return Tags;
				case "Category": return Category;
				case "Comments": return Comments;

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
					case "Active": bool bActive = false; if (bool.TryParse(_data, out bActive)) {  _changed = Active != bActive; Active = bActive; }; break;
					case "Author": _changed = Author != _data; Author = _data; break;
					case "PublishOn": DateTime datePublishOn = new DateTime(); if (DateTime.TryParse(_data, out datePublishOn)) { _changed = PublishOn != datePublishOn; PublishOn = datePublishOn; }; break;
					case "Subject": _changed = Subject != _data; Subject = _data; break;
					case "Synopsis": _changed = Synopsis != _data; Synopsis = _data; break;
					case "Body": _changed = Body != _data; Body = _data; break;
					case "Category": _changed = Category != _data; Category = _data; break;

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
			sb.AppendLine("Active ".PadRight(fieldNameMaxWidth, '.') + " " + Active.ToString());
			sb.AppendLine("Author ".PadRight(fieldNameMaxWidth, '.') + " " + Author);
			sb.AppendLine("PublishOn ".PadRight(fieldNameMaxWidth, '.') + " " + PublishOn.ToString());
			sb.AppendLine("Subject ".PadRight(fieldNameMaxWidth, '.') + " " + Subject);
			sb.AppendLine("Synopsis ".PadRight(fieldNameMaxWidth, '.') + " " + Synopsis);
			sb.AppendLine("Body ".PadRight(fieldNameMaxWidth, '.') + " " + Body);
			sb.AppendLine("Tags ".PadRight(fieldNameMaxWidth, '.') + " " + Tags.Count() + " items");
			sb.AppendLine("Category ".PadRight(fieldNameMaxWidth, '.') + " " + Category);
			sb.AppendLine("Comments ".PadRight(fieldNameMaxWidth, '.') + " " + Comments.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Active [" + Active.ToString() + "]< ");
			sb.Append(">Author [" + Author + "]< ");
			sb.Append(">PublishOn [" + PublishOn.ToString() + "]< ");
			sb.Append(">Subject [" + Subject + "]< ");
			sb.Append(">Synopsis [" + Synopsis + "]< ");
			sb.Append(">Body [" + Body + "]< ");
			sb.Append(">Tags [" + Tags.Count() + " items]< ");
			sb.Append(">Category [" + Category + "]< ");
			sb.Append(">Comments [" + Comments.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
