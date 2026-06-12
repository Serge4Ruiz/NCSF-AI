using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace NCSF.Portal.Web.MvcApp.Controllers
{
	public class BanquetController : Controller
	{
		/// <summary>
		/// private CommonLayer.Model.Admin.User _user;
		/// </summary>
		/// <returns></returns>
		public ActionResult Index()
		{
			return View();
		}

		/// <summary>
		/// public ActionResult AreaList()
		///public ActionResult Area(string id)
		/// </summary>
		/// <returns></returns>
		public ActionResult BanquetProcess()
		{
			return View();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public ActionResult Banquet()
		{
			return View();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public ActionResult AreaList()
		{
			return View();
		}

		public ActionResult DirectAccess()
		{
			return View();
		}

		public ActionResult Data()
		{
			return View();
		}
	}
}
