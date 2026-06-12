using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model
{
	public class Model
	{
		public const string FIELD_CREATEDON = "CreatedOn";
		public const string FIELD_CREATEDID = "CreatedID";
		public const string FIELD_CREATEDBY = "CreatedBy";
		public const string FIELD_CREATEDAT = "CreatedAt";
		public const string FIELD_LASTSAVEDON = "LastSavedOn";
		public const string FIELD_MODIFICATIONS = "Modifications";

		protected string _userName;
		protected string _userSoid;
		protected string _fieldName;
		protected string _value;
		protected string _data;
		protected string _display;
		protected bool _changed;

		public enum BaseFields
		{
			Soid,
			SqlId,
			CreatedOn,
			CreatedID,
			CreatedBy,
			CreatedAt,
			LastSavedOn,
			Modifications
		}

		private List<UpdateResult> _Modifications;

		public string Soid { set; get; }
		public int SqlId { set; get; }
		public List<UpdateResult> Updates = new List<UpdateResult>();
		public DateTime CreatedOn { set; get; }
		public string CreatedID { set; get; }
		public string CreatedBy { set; get; }
		public string CreatedAt { set; get; }
		public DateTime LastSavedOn { set; get; }
		public List<UpdateResult> Modifications { set { _Modifications = value; } get { return _Modifications ?? (_Modifications = new List<UpdateResult>()); } }

		public Model() { }

		public Model(string createdBy, string createdID, string createdAt) : this()
		{
			CreatedBy = createdBy;
			CreatedID = createdID;
			CreatedAt = createdAt;
		}

		public DateTime ModifiedOn
		{
			get
			{
				if (Modifications.Any())
					return Modifications.Last().CreatedOn;
				else
				{
					if (CreatedOn == DateTime.MinValue)
						CreatedOn = DateTime.UtcNow;
					return CreatedOn;
				}
			}
		}

		public string ModifiedBy
		{
			get
			{
				if (Modifications.Any())
					return Modifications.Last().CreatedBy;
				else
					return CreatedBy;
			}
		}

		public string ModifiedID
		{
			get
			{
				if (Modifications.Any())
					return Modifications.Last().CreatedID;
				else
					return CreatedID;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <returns></returns>
		public virtual object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Soid": return Soid;
				case "SqlId": return SqlId;
				case "CreatedOn": return CreatedOn;
				case "CreatedID": return CreatedID;
				case "CreatedBy": return CreatedBy;
				case "CreatedAt": return CreatedAt;
				case "LastSavedOn": return LastSavedOn;
				case "Modifications": return Modifications;
				default: return null;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		[JsonIgnore]
		public virtual List<string> FieldNames
		{
			get
			{
				List<string> fieldNames = new List<string>();
				fieldNames.Add("Soid");
				fieldNames.Add("SqlId");
				fieldNames.Add("CreatedOn");
				fieldNames.Add("CreatedID");
				fieldNames.Add("CreatedBy");
				fieldNames.Add("CreatedAt");
				fieldNames.Add("LastSavedOn");
				fieldNames.Add("Modifications");
				return fieldNames;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public void AdjustData()
		{
			foreach (var fieldName in FieldNames)
			{
				var fieldValue = GetValue(fieldName);
				if (fieldValue != null && fieldValue is string)
				{
					Update(null, null, fieldName, fieldValue.ToString().Trim());
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="username"></param>
		/// <param name="userSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public virtual UpdateResult Update(string username, string userSoid, string fieldName, string data)
		{
			var updateResult = new UpdateResult();
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="updateResult"></param>
		public void RecordChange(UpdateResult updateResult)
		{
			if (updateResult.Changed)
			{
				Modifications.Add(new UpdateResult()
				{
					Changed = updateResult.Changed,
					CreatedOn = DateTime.UtcNow,
					CreatedBy = _userName,
					CreatedID = _userSoid,
					Data = updateResult.Data,
					Display = updateResult.Display,
					FieldName = updateResult.FieldName,
					Soid = updateResult.Soid,
					Value = updateResult.Value
				});
				Log.Access.Record("UPDATE : Model.Community.Company", Modifications.Last().ToString());
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public virtual string ToCardString()
		{
			int fieldNameMaxWidth = 21;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("Soid ".PadRight(fieldNameMaxWidth, '.') + " " + Soid);
			sb.AppendLine("SqlId ".PadRight(fieldNameMaxWidth, '.') + " " + SqlId.ToString());
			sb.AppendLine("CreatedOn ".PadRight(fieldNameMaxWidth, '.') + " " + CreatedOn.ToString());
			sb.AppendLine("CreatedID ".PadRight(fieldNameMaxWidth, '.') + " " + CreatedID);
			sb.AppendLine("CreatedBy ".PadRight(fieldNameMaxWidth, '.') + " " + CreatedBy);
			sb.AppendLine("CreatedAt ".PadRight(fieldNameMaxWidth, '.') + " " + CreatedAt);
			sb.AppendLine("LastSavedOn ".PadRight(fieldNameMaxWidth, '.') + " " + LastSavedOn.ToString());
			sb.AppendLine("Modifications ".PadRight(fieldNameMaxWidth, '.') + " " + Modifications.Count() + " items");
			return sb.ToString();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public virtual string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(">Soid [" + Soid + "]< ");
			sb.Append(">SqlId [" + SqlId.ToString() + "]< ");
			sb.Append(">CreatedOn [" + CreatedOn.ToString() + "]< ");
			sb.Append(">CreatedID [" + CreatedID + "]< ");
			sb.Append(">CreatedBy [" + CreatedBy + "]< ");
			sb.Append(">CreatedAt [" + CreatedAt + "]< ");
			sb.Append(">LastSavedOn [" + LastSavedOn.ToString() + "]< ");
			sb.Append(">Modifications [" + Modifications.Count() + " items]< ");
			return sb.ToString();
		}
	}
}
