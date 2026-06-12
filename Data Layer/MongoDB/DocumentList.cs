using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using NCSF.Portal.CommonLayer.Core.Serialization;

namespace NCSF.Portal.DataLayer.MongoDB
{
	public class DocumentList<T>
	{
		private static string _collectionName;

		public void Clear()
		{
			DataContext.Database.DropCollection(_collectionName);
		}

		private DocumentList()
		{
		}


		internal DocumentList(BaseDocument collection)
		{
			_collectionName = collection.GetType().FullName
				.Replace(".Model.", "."); //Keep this for live DB
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public long GetDocumentsCount()
		{
			var collection = GetCollection();
			return collection.CountDocuments(_ => true);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="document"></param>
		public void Insert(T document)
		{
			LogDB.Access.Record(DataContext._connectionString, DataContext._databaseSchema, _collectionName, "Insert");
			var collection = GetCollection();
			collection.InsertOne(document);
			//collection.Save(document);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		protected IMongoCollection<T> GetCollection()
		{
			LogDB.Access.Record(DataContext._connectionString, DataContext._databaseSchema, _collectionName, "GetCollection");
			string conn = DataContext._connectionString;
			string schema = DataContext._databaseSchema;
			return DataContext.Database.GetCollection<T>(_collectionName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="oid"></param>
		/// <returns></returns>
		public T GetDocument(ObjectId oid)
		{
			var collection = GetCollection();
			var fdb = new FilterDefinitionBuilder<T>();
			var document = collection.Find(fdb.Eq("_id", oid)).Limit(1).ToList();
			return document.FirstOrDefault();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IQueryable<T> GetDocuments()
		{
			return GetCollection().AsQueryable<T>();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="pageSize"></param>
		/// <param name="pageNumber"></param>
		/// <returns></returns>
		public IQueryable<T> GetDocuments(int pageSize, int pageNumber)
		{
			return GetCollection().AsQueryable<T>().Skip(pageSize * pageNumber).Take(pageSize);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="document"></param>
		/// <param name="id"></param>
		public void Save(T document, string id)
		{
			LogDB.Access.Record(DataContext._connectionString, DataContext._databaseSchema, _collectionName, "Save");
			var collection = GetCollection();
			if (id != null)
			{
				var fdb = new FilterDefinitionBuilder<T>();
				var filter = fdb.Eq("_id", new ObjectId(id));
				collection.ReplaceOne(filter, document, new ReplaceOptions { IsUpsert = true });
			}
			else
			{
				collection.InsertOne(document);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="oid"></param>
		public void Delete(ObjectId oid)
		{
			LogDB.Access.Record(DataContext._connectionString, DataContext._databaseSchema, _collectionName, "Delete");
			var collection = GetCollection();
			var fdb = new FilterDefinitionBuilder<T>();
			collection.DeleteOne(fdb.Eq("_id", oid));
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		public void Delete(string soid)
		{
			LogDB.Access.Record(DataContext._connectionString, DataContext._databaseSchema, _collectionName, "Delete");
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
				Delete(oid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Drop()
		{
			DataContext.Database.DropCollection(_collectionName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="caption"></param>
		/// <param name="captions"></param>
		/// <param name="url"></param>
		public void AddTableProperties(string tableName, string caption, string captions, string url)
		{
			var collection = DataContext.Database.GetCollection<TableProperty>("tableProperties");
			TableProperty tableProperty = new TableProperty()
			{
				Name = tableName,
				Caption = caption,
				Captions = captions,
				UrlTemplate = url
			};
			collection.InsertOne(tableProperty);
		}
	}
}
