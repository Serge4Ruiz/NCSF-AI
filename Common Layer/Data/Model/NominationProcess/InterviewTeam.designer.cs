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
	public partial class InterviewTeam : Model, IModel
	{
		public const string FIELD_INTERVIEWSOID = "InterviewSoid";
		public const string FIELD_ORDER = "Order";
		public const string FIELD_NAME = "Name";
		public const string FIELD_COLOR = "Color";
		public const string FIELD_INTERVIEWERS = "Interviewers";


		public enum Fields
		{
			InterviewSoid,
			Order,
			Name,
			Color,
			Interviewers,

		}

		private List<Interviewer> _interviewers;


		public string InterviewSoid { set; get; }
		public int Order { set; get; }
		public string Name { set; get; }
		public string Color { set; get; }
		public List<Interviewer> Interviewers { set { _interviewers = value; } get { return _interviewers ?? (_interviewers = new List<Interviewer>()); } }


		public InterviewTeam() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "InterviewSoid": return InterviewSoid;
				case "Order": return Order;
				case "Name": return Name;
				case "Color": return Color;
				case "Interviewers": return Interviewers;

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
					case "InterviewSoid": _changed = InterviewSoid != _data; InterviewSoid = _data; break;
					case "Order": int iOrder = 0; if (int.TryParse(_data, out iOrder)) { _changed = Order != iOrder; Order = iOrder; }; break;
					case "Name": _changed = Name != _data; Name = _data; break;
					case "Color": _changed = Color != _data; Color = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 15;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("InterviewSoid ".PadRight(fieldNameMaxWidth, '.') + " " + InterviewSoid);
			sb.AppendLine("Order ".PadRight(fieldNameMaxWidth, '.') + " " + Order.ToString());
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("Color ".PadRight(fieldNameMaxWidth, '.') + " " + Color);
			sb.AppendLine("Interviewers ".PadRight(fieldNameMaxWidth, '.') + " " + Interviewers.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">InterviewSoid [" + InterviewSoid + "]< ");
			sb.Append(">Order [" + Order.ToString() + "]< ");
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">Color [" + Color + "]< ");
			sb.Append(">Interviewers [" + Interviewers.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
