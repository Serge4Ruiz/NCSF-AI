using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers
{
	[Route("api/Views")]
	public class ViewController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="viewName"></param>
		/// <returns></returns>
		[Route("{viewName}/RowCount")]
		[HttpGet]
		public int GetRecordCount(string viewName)
		{
			var mgrSQL = new Models.SQLManager();
			return mgrSQL.RecordCount(viewName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="viewName"></param>
		/// <returns></returns>
		[Route("{viewName}/Schema")]
		[HttpGet]
		public IEnumerable<Models.SQLFilter.Field> GetSchema(string viewName)
		{
			var mgrSQL = new Models.SQLManager();
			return mgrSQL.Schema(viewName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="viewName"></param>
		/// <param name="fieldName"></param>
		/// <param name="pageSize"></param>
		/// <param name="pageNumber"></param>
		/// <returns></returns>
		[Route("{viewName}")]
		[HttpGet]
		public IEnumerable<DataRow> GetRecords(string viewName, string fieldName, int pageSize, int pageNumber)
		{
			var mgrSQL = new Models.SQLManager();
			DataTable tbl = mgrSQL.GetRecords(viewName, fieldName, pageSize, pageNumber);
			foreach (DataRow row in tbl.Rows)
				yield return row;
		}
	}
}

