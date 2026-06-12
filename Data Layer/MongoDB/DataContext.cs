using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.DataLayer.MongoDB
{
	public class DataContext
	{
		internal const string CONNECTION_STRING = "mongodb://localhost/?safe=true";
		internal const string DATABASE_SCHEMA = "Dev";

		internal static IMongoDatabase Database;
		internal static List<TableProperty> TableProperties = new List<TableProperty>();

		internal static string _connectionString = "";
		internal static string _databaseSchema = "";

		static DataContext()
		{
			global::MongoDB.Bson.Serialization.BsonSerializer.RegisterSerializer(new global::MongoDB.Bson.Serialization.Serializers.GuidSerializer(global::MongoDB.Bson.GuidRepresentation.Standard));

			MongoClient client = null;
			_connectionString = Config.Instance.GetAppSetting("MongoConnection");
			if (_connectionString.IsNullOrEmpty())
				client = new MongoClient();
			else
				client = new MongoClient(_connectionString);
			_databaseSchema = Config.Instance.GetAppSetting("DatabaseSchema");
			Database = client.GetDatabase(_databaseSchema);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetDB()
		{

			foreach (string name in Database.ListCollectionNames().ToList())
			{
				if (name == "system.indexes")
					continue;
				Database.DropCollection(name);
			}
		}
	}
}
