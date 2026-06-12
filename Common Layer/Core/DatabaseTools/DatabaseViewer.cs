using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;

namespace NCSF.Portal.CommonLayer.Core.DatabaseTools
{
	/// <summary>
	/// Utility class that provides convenience methods to view database structures.
	/// </summary>
	public class DatabaseViewer
	{
		public DatabaseConnection DatabaseConnection { set; get; }

		public DatabaseViewer(DatabaseConnection databaseConnection)
		{
			DatabaseConnection = databaseConnection;
		}

		/// <summary>
		/// Returns the names of all of the databases present.  This includes the system databases: master, tempdb, model, and msdb.
		/// </summary>
		/// <returns></returns>
		public IEnumerable<string> GetDatabaseNames()
		{
			using (var connection = new SqlConnection(DatabaseConnection.GetConnectionString(includeDatabaseName: false)))
			{
				connection.Open();
				SqlDataReader dataReader = new SqlCommand("SELECT sys.databases.name AS name FROM sys.databases", connection).ExecuteReader();
				while (dataReader.Read())
				{
					yield return dataReader["name"].ToString();
				}
			}
		}

		/// <summary>
		/// Returns all of the column information for all of the tables in the given database.  If desired, DBColumns can be easily filtered and grouped
		/// by table with GroupBy and Where calls against the DBColumn.TableName property.
		/// </summary>
		/// <param name="databaseName">If null, defaults to whatever DatabaseName is in the DatabaseConnection.</param>
		/// <returns></returns>
		public IEnumerable<DbColumn> GetDbColumnsFor(string databaseName = null)
		{
			using (var connection = new SqlConnection(DatabaseConnection.GetConnectionString(databaseName)))
			{
				connection.Open();
				var dataReader = new SqlCommand(
					"SELECT sys.tables.name AS tableName, sys.columns.name AS columnName, sys.columns.is_identity, sys.columns.is_nullable, sys.types.name AS typeName, sys.columns.max_length, sys.columns.precision, sys.columns.scale, fkTable.name AS fkTableName, fkColumn.name AS fkColumnName, CASE WHEN sys.index_columns.column_id IS NULL THEN 0 ELSE 1 END AS isPK " +
					"FROM sys.columns " +
					"JOIN sys.tables ON sys.columns.object_id = sys.tables.object_id " +
					"JOIN sys.types ON sys.columns.system_type_id = sys.types.system_type_id " +
					"LEFT OUTER JOIN sys.foreign_key_columns ON sys.tables.object_id = sys.foreign_key_columns.parent_object_id AND sys.columns.column_id = sys.foreign_key_columns.parent_column_id " +
					"LEFT OUTER JOIN sys.tables AS fkTable ON sys.foreign_key_columns.referenced_object_id = fkTable.object_id " +
					"LEFT OUTER JOIN sys.columns AS fkColumn ON sys.foreign_key_columns.referenced_column_id = fkColumn.column_id AND sys.foreign_key_columns.referenced_object_id = fkColumn.object_id " +
					"LEFT OUTER JOIN sys.key_constraints ON sys.tables.object_id = sys.key_constraints.parent_object_id " +
					"LEFT OUTER JOIN sys.index_columns ON sys.key_constraints.parent_object_id = sys.index_columns.object_id AND sys.columns.column_id = sys.index_columns.column_id " +
					"ORDER BY sys.tables.name, sys.columns.column_id", connection).ExecuteReader();
				while (dataReader.Read())
				{
					yield return new DbColumn
					{
						TableName = dataReader["tableName"].ToString(),
						ColumnName = dataReader["columnName"].ToString(),
						IsPK = int.Parse(dataReader["isPK"].ToString()) == 1,
						IsIdentity = bool.Parse(dataReader["is_identity"].ToString()),
						IsNullable = bool.Parse(dataReader["is_nullable"].ToString()),
						SqlDataType = dataReader["typeName"].ToString(),
						Length = int.Parse(dataReader["max_length"].ToString()),
						Precision = int.Parse(dataReader["precision"].ToString()),
						Scale = int.Parse(dataReader["scale"].ToString()),
						FKTableName = dataReader["fkTableName"] != DBNull.Value ? dataReader["fkTableName"].ToString() : null,
						FKTablePKName = dataReader["fkColumnName"] != DBNull.Value ? dataReader["fkColumnName"].ToString() : null
					};
				}
			}
		}

		/// <summary>
		/// Returns all of the stored procedure names that are tied to the given database and table.
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="databaseName">If null, defaults to whatever DatabaseName is in the DatabaseConnection.</param>
		/// <returns></returns>
		public IEnumerable<string> GetStoredProceduresNamesFor(string tableName, string databaseName = null)
		{
			if (tableName == null)
				throw new ArgumentNullException("tableName");

			using (var connection = new SqlConnection(DatabaseConnection.GetConnectionString(databaseName)))
			{
				connection.Open();
				var dataReader = new SqlCommand(
					"SELECT sys.procedures.name " +
					"FROM sys.procedures " +
					"JOIN sys.tables ON sys.procedures.parent_object_id = sys.tables.object_id " +
					"WHERE sys.tables.name = '" + tableName + "'", connection).ExecuteReader();
				while (dataReader.Read())
				{
					yield return dataReader["name"].ToString();
				}
			}
		}

		/// <summary>
		/// Returns the number of rows in the given table of the given database.
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="databaseName">If null, defaults to whatever DatabaseName is in the DatabaseConnection.</param>
		/// <returns></returns>
		public int GetRowCount(string tableName, string databaseName = null)
		{
			if (tableName == null)
				throw new ArgumentNullException("tableName");

			using (var connection = new SqlConnection(DatabaseConnection.GetConnectionString(databaseName)))
			{
				connection.Open();
				SqlDataReader dataReader = new SqlCommand("SELECT COUNT(*) AS 'RowCount' FROM " + tableName, connection).ExecuteReader();
				while (dataReader.Read())
				{
					return int.Parse(dataReader["RowCount"].ToString());
				}
			}
			return -1;
		}

		/// <summary>
		/// Returns whether the given table of the given database has any rows present.
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="databaseName">If null, defaults to whatever DatabaseName is in the DatabaseConnection.</param>
		/// <returns></returns>
		public bool HasData(string tableName, string databaseName = null)
		{
			return GetRowCount(tableName, databaseName) > 0;
		}
	}
}
