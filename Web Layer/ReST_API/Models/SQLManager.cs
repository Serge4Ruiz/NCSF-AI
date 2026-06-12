using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Web;
using NCSF.Portal.CommonLayer.Core.Utility;


namespace NCSF.Portal.WebLayer.ReST_API.Models
{
	public class SQLManager
	{
		static string ConnectionString = "";

		static SQLManager()
		{
			string schemaName = Config.Instance.GetAppSetting("DBTarget");
			string connectionString = Config.Instance.GetAppSetting(schemaName);
			if (connectionString != null)
				ConnectionString = connectionString;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <returns></returns>
		public IEnumerable<SQLFilter.Field> Schema(string tableName)
		{
			using (var conn = new SqlConnection(ConnectionString))
			{
				string cmdText = string.Format("SELECT * FROM {0}", tableName);
				var dad = new SqlDataAdapter(cmdText, conn);
				var ds = new DataSet();
				dad.FillSchema(ds, SchemaType.Mapped);
				foreach (DataColumn col in ds.Tables[0].Columns)
				{
					var field = new SQLFilter.Field();
					field.FieldName = col.ColumnName;
					field.DataType = col.DataType.FullName;
					yield return field;
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="fieldName"></param>
		/// <param name="pageSize"></param>
		/// <param name="pageNumber"></param>
		/// <returns></returns>
		public DataTable GetRecords(string tableName, string fieldName, int pageSize, int pageNumber)
		{
			if (tableName == null || fieldName == null)
				return null;
			using (var conn = new SqlConnection(ConnectionString))
			{
				int offset = pageSize * pageNumber;
				string cmdText = string.Format("SELECT * FROM {0} ORDER BY [{1}] OFFSET {2} ROWS FETCH NEXT {3} ROWS ONLY", tableName, fieldName, offset, pageSize);
				var dad = new SqlDataAdapter(cmdText, conn);
				var ds = new DataSet();
				dad.Fill(ds);
				return ds.Tables[0];
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <returns></returns>
		public int RecordCount(string tableName)
		{
			string cmdText = string.Format("SELECT COUNT(*) FROM {0}", tableName);
			using (var conn = new SqlConnection(ConnectionString))
			{
				conn.Open();
				var cmd = new SqlCommand(cmdText, conn);
				int count = (int)cmd.ExecuteScalar();
				return count;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="filter"></param>
		/// <returns></returns>
		public DataTable GetRecords(string tableName, SQLFilter filter)
		{
			using (var conn = new SqlConnection(ConnectionString))
			{
				string cmdText = string.Format("SELECT * FROM {0}{1}", tableName, filter.ToFilterString());
				var dad = new SqlDataAdapter(cmdText, conn);
				var ds = new DataSet();
				dad.Fill(ds);
				return ds.Tables[0];
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="field"></param>
		/// <param name="filter"></param>
		public void UpdateRecord(string tableName, SQLFilter.Field field, SQLFilter filter)
		{
			string cmdText = string.Format("UPDATE {0} SET {1}{2}", tableName, field.ToUpdateString(), filter.ToFilterString());
			using (var conn = new SqlConnection(ConnectionString))
			{
				conn.Open();
				var cmd = new SqlCommand(cmdText, conn);
				cmd.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="filter"></param>
		public void DeleteRecord(string tableName, SQLFilter filter)
		{
			string cmdText = string.Format("DELETE FROM {0}{1}", tableName, filter.ToFilterString());
			using (var conn = new SqlConnection(ConnectionString))
			{
				conn.Open();
				var cmd = new SqlCommand(cmdText, conn);
				cmd.ExecuteNonQuery();
			}
		}
	}
}
