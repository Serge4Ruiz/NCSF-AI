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
	public partial class AlumniGroup : Model, IModel
	{
		public const string FIELD_YEAR = "Year";
		public const string FIELD_ORDER = "Order";
		public const string FIELD_GROUPNAME = "GroupName";
		public const string FIELD_CHECKCOUNT = "CheckCount";
		public const string FIELD_CHECKAMOUNT = "CheckAmount";
		public const string FIELD_MEMBERS = "Members";


		public enum Fields
		{
			Year,
			Order,
			GroupName,
			CheckCount,
			CheckAmount,
			Members,

		}

		private List<AlumniGroupMember> _members;


		public int Year { set; get; }
		public int Order { set; get; }
		public string GroupName { set; get; }
		public int CheckCount { set; get; }
		public float CheckAmount { set; get; }
		public List<AlumniGroupMember> Members { set { _members = value; } get { return _members ?? (_members = new List<AlumniGroupMember>()); } }


		public AlumniGroup() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Year": return Year;
				case "Order": return Order;
				case "GroupName": return GroupName;
				case "CheckCount": return CheckCount;
				case "CheckAmount": return CheckAmount;
				case "Members": return Members;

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
					case "Order": int iOrder = 0; if (int.TryParse(_data, out iOrder)) { _changed = Order != iOrder; Order = iOrder; }; break;
					case "GroupName": _changed = GroupName != _data; GroupName = _data; break;
					case "CheckCount": int iCheckCount = 0; if (int.TryParse(_data, out iCheckCount)) { _changed = CheckCount != iCheckCount; CheckCount = iCheckCount; }; break;
					case "CheckAmount": float fCheckAmount = 0f; if (float.TryParse(_data, out fCheckAmount)) { _changed = CheckAmount != fCheckAmount; CheckAmount = fCheckAmount; }; break;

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
			sb.AppendLine("Year ".PadRight(fieldNameMaxWidth, '.') + " " + Year.ToString());
			sb.AppendLine("Order ".PadRight(fieldNameMaxWidth, '.') + " " + Order.ToString());
			sb.AppendLine("GroupName ".PadRight(fieldNameMaxWidth, '.') + " " + GroupName);
			sb.AppendLine("CheckCount ".PadRight(fieldNameMaxWidth, '.') + " " + CheckCount.ToString());
			sb.AppendLine("CheckAmount ".PadRight(fieldNameMaxWidth, '.') + " " + CheckAmount.ToString());
			sb.AppendLine("Members ".PadRight(fieldNameMaxWidth, '.') + " " + Members.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Year [" + Year.ToString() + "]< ");
			sb.Append(">Order [" + Order.ToString() + "]< ");
			sb.Append(">GroupName [" + GroupName + "]< ");
			sb.Append(">CheckCount [" + CheckCount.ToString() + "]< ");
			sb.Append(">CheckAmount [" + CheckAmount.ToString() + "]< ");
			sb.Append(">Members [" + Members.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
