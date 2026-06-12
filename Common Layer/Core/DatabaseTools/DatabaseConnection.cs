namespace NCSF.Portal.CommonLayer.Core.DatabaseTools
{
	public struct DatabaseConnection
	{
		public readonly DatabaseTypes DatabaseType;
		public readonly string DataSource;
		public readonly string DatabaseName;
		public readonly string UserName;
		public readonly string Password;

		public DatabaseConnection(DatabaseTypes databaseType, string dataSource = null, string databaseName = null, string username = null, string password = null)
		{
			DatabaseType = databaseType;
			DataSource = dataSource ?? "(local)";
			DatabaseName = databaseName;
			UserName = username;
			Password = password;
		}

		/// <summary>
		/// Builds a connection string based on the database info provided.
		/// </summary>
		/// <param name="databaseName">Allows for optional overriding of the database name.  If null, then database name passed in through the constructor is used.</param>
		/// <param name="includeDatabaseName">If false, then the connect string returned does not specify a database and just connects to the described data source.</param>
		/// <returns></returns>
		public string GetConnectionString(string databaseName = null, bool includeDatabaseName = true)
		{
			switch (DatabaseType)
			{
				case DatabaseTypes.SqlServer2008Serge:
					return string.Format(@"Data Source=JANUS\JANUS;{0}Integrated Security=True", includeDatabaseName ? "Initial Catalog=" + (databaseName ?? DatabaseName) + ";" : string.Empty);
				case DatabaseTypes.SqlServer2008:
					return string.Format(@"Data Source={1};{0}Integrated Security=True", includeDatabaseName ? "Initial Catalog=" + (databaseName ?? DatabaseName) + ";" : string.Empty, DataSource);
				case DatabaseTypes.SqlAzure:
					return string.Format("Server={0};{1}User ID={2};Password={3}", DataSource, includeDatabaseName ? "Database=" + (databaseName ?? DatabaseName) + ";" : string.Empty, UserName, Password);
				default:
					return null;
			}
		}

		public override string ToString()
		{
			return GetConnectionString();
		}
	}
}
