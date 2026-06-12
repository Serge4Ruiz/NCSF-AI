using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers
{
	[Route("api/Procedures")]
	public class ValuesController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="procedureName"></param>
		/// <param name="fields"></param>
		/// <returns></returns>
		[Route("{procedureName}")]
		[HttpPost]
		public string RunProcedure(string procedureName, List<Models.SQLFilter.Field> fields)
		{
			return null;
		}
	}
}

