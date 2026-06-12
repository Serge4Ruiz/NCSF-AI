using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NCSF.Portal.WebLayer.ReST_API.Models
{
	public class SQLFilter
	{
		public List<Field> fields { set; get; }

		public SQLFilter()
		{
			fields = new List<Field>();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ToFilterString()
		{
			if (fields.Any())
			{
				List<string> criteria = new List<string>();
				foreach (var field in fields)
					criteria.Add(field.ToFilterString());
				return string.Format(" WHERE {0}", string.Join(" AND ", criteria));
			}
			else
				return string.Empty;
		}

		public class Field
		{
			public string FieldName { set; get; }
			public string DataType { set; get; }
			public object Value { set; get; }

			/// <summary>
			/// 
			/// </summary>
			/// <returns></returns>
			public string ToFilterString()
			{
				string filter = "[" + FieldName + "] = ";
				switch (DataType)
				{
					case "Numerical":
						break;
					default:
						filter = filter + "'{0}'";
						break;
				}
				filter = string.Format(filter, Value.ToString());
				return filter;
			}

			/// <summary>
			/// 
			/// </summary>
			/// <returns></returns>
			public string ToUpdateString()
			{
				string set = "SET [" + FieldName + "] = ";
				switch (DataType)
				{
					case "Numerical":
						break;
					default:
						set = set + "'{0}'";
						break;
				}
				set = string.Format(set, Value.ToString());
				return set;
			}
		}
	}
}
