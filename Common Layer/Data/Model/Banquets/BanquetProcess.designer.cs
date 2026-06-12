using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Banquets
{
	public partial class BanquetProcess : Model, IModel
	{
		public const string FIELD_YEAR = "Year";
		public const string FIELD_PLANNINGDUEON = "PlanningDueOn";
		public const string FIELD_NOTIFICATIONNOTE = "NotificationNote";
		public const string FIELD_EMAILNOTE = "EmailNote";
		public const string FIELD_BANQUETS = "Banquets";


		public enum Fields
		{
			Year,
			PlanningDueOn,
			NotificationNote,
			EmailNote,
			Banquets,

		}

		private List<Banquet> _banquets;


		public int Year { set; get; }
		public DateTime? PlanningDueOn { set; get; }
		public string NotificationNote { set; get; }
		public string EmailNote { set; get; }
		public List<Banquet> Banquets { set { _banquets = value; } get { return _banquets ?? (_banquets = new List<Banquet>()); } }


		public BanquetProcess() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Year": return Year;
				case "PlanningDueOn": return PlanningDueOn;
				case "NotificationNote": return NotificationNote;
				case "EmailNote": return EmailNote;
				case "Banquets": return Banquets;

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
					case "Year": int iYear = 0; if (int.TryParse(_data, out iYear)) { _changed = Year != iYear; Year = iYear; }; break;
					case "PlanningDueOn": DateTime datePlanningDueOn = new DateTime(); if (DateTime.TryParse(_data, out datePlanningDueOn)) { _changed = PlanningDueOn != datePlanningDueOn; PlanningDueOn = datePlanningDueOn; }; break;
					case "NotificationNote": _changed = NotificationNote != _data; NotificationNote = _data; break;
					case "EmailNote": _changed = EmailNote != _data; EmailNote = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 18;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("PlanningDueOn ".PadRight(fieldNameMaxWidth, '.') + " " + PlanningDueOn.ToString());
			sb.AppendLine("NotificationNote ".PadRight(fieldNameMaxWidth, '.') + " " + NotificationNote);
			sb.AppendLine("EmailNote ".PadRight(fieldNameMaxWidth, '.') + " " + EmailNote);
			sb.AppendLine("Banquets ".PadRight(fieldNameMaxWidth, '.') + " " + Banquets.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">PlanningDueOn [" + PlanningDueOn.ToString() + "]< ");
			sb.Append(">NotificationNote [" + NotificationNote + "]< ");
			sb.Append(">EmailNote [" + EmailNote + "]< ");
			sb.Append(">Banquets [" + Banquets.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
