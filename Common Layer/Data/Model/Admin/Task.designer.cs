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
	public partial class Task : Model, IModel
	{
		public const string FIELD_ORIGINATORSOID = "OriginatorSoid";
		public const string FIELD_ORIGINATORNAME = "OriginatorName";
		public const string FIELD_ASSIGNEESOID = "AssigneeSoid";
		public const string FIELD_ASSIGNEENAME = "AssigneeName";
		public const string FIELD_STATUS = "Status";
		public const string FIELD_PRIORITY = "Priority";
		public const string FIELD_UPDATEDON = "UpdatedOn";
		public const string FIELD_DUEON = "DueOn";
		public const string FIELD_CATEGORY = "Category";
		public const string FIELD_TAGS = "Tags";
		public const string FIELD_SUBJECT = "Subject";
		public const string FIELD_DESCRIPTION = "Description";
		public const string FIELD_RESOLUTION = "Resolution";
		public const string FIELD_VERSIONFOUND = "VersionFound";
		public const string FIELD_VERSIONFIXED = "VersionFixed";
		public const string FIELD_COMMENTS = "Comments";
		public const string FIELD_HISTORY = "History";
		public const string FIELD_ATTCHMENTS = "Attchments";


		public enum Fields
		{
			OriginatorSoid,
			OriginatorName,
			AssigneeSoid,
			AssigneeName,
			Status,
			Priority,
			UpdatedOn,
			DueOn,
			Category,
			Tags,
			Subject,
			Description,
			Resolution,
			VersionFound,
			VersionFixed,
			Comments,
			History,
			Attchments,

		}

		private List<TaskComment> _comments;
		private List<TaskHistory> _history;
		private List<TaskAttachment> _attchments;


		public string OriginatorSoid { set; get; }
		public string OriginatorName { set; get; }
		public string AssigneeSoid { set; get; }
		public string AssigneeName { set; get; }
		public string Status { set; get; }
		public int Priority { set; get; }
		public DateTime UpdatedOn { set; get; }
		public DateTime? DueOn { set; get; }
		public string Category { set; get; }
		public string Tags { set; get; }
		public string Subject { set; get; }
		public string Description { set; get; }
		public string Resolution { set; get; }
		public string VersionFound { set; get; }
		public string VersionFixed { set; get; }
		public List<TaskComment> Comments { set { _comments = value; } get { return _comments ?? (_comments = new List<TaskComment>()); } }
		public List<TaskHistory> History { set { _history = value; } get { return _history ?? (_history = new List<TaskHistory>()); } }
		public List<TaskAttachment> Attchments { set { _attchments = value; } get { return _attchments ?? (_attchments = new List<TaskAttachment>()); } }


		public Task() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "OriginatorSoid": return OriginatorSoid;
				case "OriginatorName": return OriginatorName;
				case "AssigneeSoid": return AssigneeSoid;
				case "AssigneeName": return AssigneeName;
				case "Status": return Status;
				case "Priority": return Priority;
				case "UpdatedOn": return UpdatedOn;
				case "DueOn": return DueOn;
				case "Category": return Category;
				case "Tags": return Tags;
				case "Subject": return Subject;
				case "Description": return Description;
				case "Resolution": return Resolution;
				case "VersionFound": return VersionFound;
				case "VersionFixed": return VersionFixed;
				case "Comments": return Comments;
				case "History": return History;
				case "Attchments": return Attchments;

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
					case "OriginatorSoid": _changed = OriginatorSoid != _data; OriginatorSoid = _data; break;
					case "OriginatorName": _changed = OriginatorName != _data; OriginatorName = _data; break;
					case "AssigneeSoid": _changed = AssigneeSoid != _data; AssigneeSoid = _data; break;
					case "AssigneeName": _changed = AssigneeName != _data; AssigneeName = _data; break;
					case "Status": _changed = Status != _data; Status = _data; break;
					case "Priority": int iPriority = 0; if (int.TryParse(_data, out iPriority)) { _changed = Priority != iPriority; Priority = iPriority; }; break;
					case "UpdatedOn": DateTime dateUpdatedOn = new DateTime(); if (DateTime.TryParse(_data, out dateUpdatedOn)) { _changed = UpdatedOn != dateUpdatedOn; UpdatedOn = dateUpdatedOn; }; break;
					case "DueOn": DateTime dateDueOn = new DateTime(); if (DateTime.TryParse(_data, out dateDueOn)) { _changed = DueOn != dateDueOn; DueOn = dateDueOn; }; break;
					case "Category": _changed = Category != _data; Category = _data; break;
					case "Tags": _changed = Tags != _data; Tags = _data; break;
					case "Subject": _changed = Subject != _data; Subject = _data; break;
					case "Description": _changed = Description != _data; Description = _data; break;
					case "Resolution": _changed = Resolution != _data; Resolution = _data; break;
					case "VersionFound": _changed = VersionFound != _data; VersionFound = _data; break;
					case "VersionFixed": _changed = VersionFixed != _data; VersionFixed = _data; break;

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
			sb.AppendLine("OriginatorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + OriginatorSoid);
			sb.AppendLine("OriginatorName ".PadRight(fieldNameMaxWidth, '.') + " " + OriginatorName);
			sb.AppendLine("AssigneeSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AssigneeSoid);
			sb.AppendLine("AssigneeName ".PadRight(fieldNameMaxWidth, '.') + " " + AssigneeName);
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status);
			sb.AppendLine("Priority ".PadRight(fieldNameMaxWidth, '.') + " " + Priority.ToString());
			sb.AppendLine("UpdatedOn ".PadRight(fieldNameMaxWidth, '.') + " " + UpdatedOn.ToString());
			sb.AppendLine("DueOn ".PadRight(fieldNameMaxWidth, '.') + " " + DueOn.ToString());
			sb.AppendLine("Category ".PadRight(fieldNameMaxWidth, '.') + " " + Category);
			sb.AppendLine("Tags ".PadRight(fieldNameMaxWidth, '.') + " " + Tags);
			sb.AppendLine("Subject ".PadRight(fieldNameMaxWidth, '.') + " " + Subject);
			sb.AppendLine("Description ".PadRight(fieldNameMaxWidth, '.') + " " + Description);
			sb.AppendLine("Resolution ".PadRight(fieldNameMaxWidth, '.') + " " + Resolution);
			sb.AppendLine("VersionFound ".PadRight(fieldNameMaxWidth, '.') + " " + VersionFound);
			sb.AppendLine("VersionFixed ".PadRight(fieldNameMaxWidth, '.') + " " + VersionFixed);
			sb.AppendLine("Comments ".PadRight(fieldNameMaxWidth, '.') + " " + Comments.Count() + " items");
			sb.AppendLine("History ".PadRight(fieldNameMaxWidth, '.') + " " + History.Count() + " items");
			sb.AppendLine("Attchments ".PadRight(fieldNameMaxWidth, '.') + " " + Attchments.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">OriginatorSoid [" + OriginatorSoid + "]< ");
			sb.Append(">OriginatorName [" + OriginatorName + "]< ");
			sb.Append(">AssigneeSoid [" + AssigneeSoid + "]< ");
			sb.Append(">AssigneeName [" + AssigneeName + "]< ");
			sb.Append(">Status [" + Status + "]< ");
			sb.Append(">Priority [" + Priority.ToString() + "]< ");
			sb.Append(">UpdatedOn [" + UpdatedOn.ToString() + "]< ");
			sb.Append(">DueOn [" + DueOn.ToString() + "]< ");
			sb.Append(">Category [" + Category + "]< ");
			sb.Append(">Tags [" + Tags + "]< ");
			sb.Append(">Subject [" + Subject + "]< ");
			sb.Append(">Description [" + Description + "]< ");
			sb.Append(">Resolution [" + Resolution + "]< ");
			sb.Append(">VersionFound [" + VersionFound + "]< ");
			sb.Append(">VersionFixed [" + VersionFixed + "]< ");
			sb.Append(">Comments [" + Comments.Count() + " items]< ");
			sb.Append(">History [" + History.Count() + " items]< ");
			sb.Append(">Attchments [" + Attchments.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
