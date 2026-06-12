using Microsoft.Data.SqlClient;

namespace NCSF.Portal.CommonLayer.Core.DatabaseTools
{
	/// <summary>
	/// Stores a sql script with self-contained methods to execute it.
	/// </summary>
	public class DatabaseScript
	{
		public DatabaseConnection DatabaseConnection { private set; get; }
		public string Script { set; get; }
		public bool IsPooling { set; get; }

		public DatabaseScript(string script, DatabaseConnection databaseConnection, bool isPooling = false)
		{
			DatabaseConnection = databaseConnection;
			Script = script;
			IsPooling = isPooling;
		}

		/// <summary>
		/// 
		/// </summary>
		public void Execute()
		{
			using (var connection = new SqlConnection(DatabaseConnection.GetConnectionString()))
			{
				connection.Open();
				using (var command = new SqlCommand(Script, connection))
					command.ExecuteNonQuery();
			}
		}

		public override string ToString()
		{
			return Script;
		}
	}
}