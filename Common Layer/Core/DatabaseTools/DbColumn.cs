using System;

namespace NCSF.Portal.CommonLayer.Core.DatabaseTools
{
	/// <summary>
	/// Data class to hold database column information.
	/// </summary>
	public class DbColumn
	{
		public string TableName { set; get; }
		public string ColumnName { set; get; }
		public bool IsPK { set; get; }
		public bool IsIdentity { set; get; }
		public bool IsNullable { set; get; }
		public string SqlDataType { set; get; }
		public int Length { set; get; }
		public int Precision { set; get; }
		public int Scale { set; get; }
		public string FKTableName { set; get; }
		public string FKTablePKName { set; get; }

		public string DataType
		{
			get
			{
				switch (SqlDataType)
				{
					case "bit": return "bool";
					case "smallint": return "short";
					case "int": return "int";
					case "bigint": return "long";
					case "float": return "double";
					case "decimal": return "decimal";
					case "datetime": return "datatime";
					case "uniqueidentifier": return "Guid";
					case "varchar": return "string";
					case "text": return "string";
					case "timestamp": return "Binary";
					default: return "string";
				}
			}
		}

		public string SqlDataTypeAndSize
		{
			get
			{
				if (SqlDataType.ToLower() == "varchar")
					return string.Format("{0}({1})", SqlDataType, Length);
				else if (SqlDataType.ToLower() == "decimal")
					return string.Format("{0}({1},{2})", SqlDataType, Precision, Scale);
				return SqlDataType;
			}
		}

		public string SqlDataTypeSizeAndNullable
		{
			get
			{
				return SqlDataTypeAndSize + (IsNullable ? " NULL" : " NOT NULL");
			}
		}

		public string SqlDataTypeSizeAndConstraints
		{
			get
			{
				return SqlDataTypeSizeAndNullable + (IsIdentity ? " IDENTITY" : string.Empty);
			}
		}

		public string SqlDataTypeDefaultValue
		{
			get
			{
				switch (SqlDataType)
				{
					case "bit": return "false";
					case "smallint": return "0";
					case "int": return "0";
					case "bigint": return "0";
					case "float": return "0";
					case "decimal": return "0";
					case "datetime": return DateTime.Today.ToString();
					case "uniqueidentifier": return new Guid().ToString();
					case "varchar": return string.Empty;
					case "text": return string.Empty;
					default: return null;
				}
			}
		}
	}
}