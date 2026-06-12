using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.Web.MvcPortal.Controllers
{
	public class AdminController : Controller
	{
		public ActionResult Index()
		{
			return View();
		}

		public ActionResult Documents()
		{
			return View();
		}

		public ActionResult Backup()
		{
			return View();
		}

		public ActionResult Restore()
		{
			return View();
		}

		public ActionResult Console()
		{
			return View();
		}

		public ActionResult EmailsSent()
		{
			return View();
		}
	}
}
