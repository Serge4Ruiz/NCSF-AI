using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers
{
	[Route("api/Tables")]
	public class TableController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <returns></returns>
		[Route("{tableName}/RowCount")]
		[HttpGet]
		public int GetRecordCount(string tableName)
		{
			var mgrSQL = new Models.SQLManager();
			return mgrSQL.RecordCount(tableName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <returns></returns>
		[Route("{tableName}/Schema")]
		[HttpGet]
		public IEnumerable<Models.SQLFilter.Field> GetSchema(string tableName)
		{
			var mgrSQL = new Models.SQLManager();
			return mgrSQL.Schema(tableName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="fieldName"></param>
		/// <param name="pageSize"></param>
		/// <param name="pageNumber"></param>
		/// <returns></returns>
		[Route("{tableName}")]
		[HttpGet]
		public IEnumerable<DataRow> GetRecords(string tableName, string fieldName, int pageSize, int pageNumber)
		{
			var mgrSQL = new Models.SQLManager();
			DataTable tbl = mgrSQL.GetRecords(tableName, fieldName, pageSize, pageNumber);
			if (tbl != null)
			{
				foreach (DataRow row in tbl.Rows)
					yield return row;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="filter"></param>
		/// <returns></returns>
		[Route("{tableName}")]
		[HttpPost]
		public IEnumerable<DataRow> Search(string tableName, Models.SQLFilter filter)
		{
			var mgrSQL = new Models.SQLManager();
			DataTable tbl = mgrSQL.GetRecords(tableName, filter);
			foreach (DataRow row in tbl.Rows)
				yield return row;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="field"></param>
		/// <param name="filter"></param>
		[Route("{tableName}")]
		[HttpPatch]
		public void Update(string tableName, Models.SQLFilter.Field field, Models.SQLFilter filter)
		{
			var mgrSQL = new Models.SQLManager();
			mgrSQL.UpdateRecord(tableName, field, filter);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="filter"></param>
		[Route("{tableName}")]
		[HttpDelete]
		public void Delete(string tableName, Models.SQLFilter filter)
		{
			var mgrSQL = new Models.SQLManager();
			mgrSQL.DeleteRecord(tableName, filter);
		}
	}
}

