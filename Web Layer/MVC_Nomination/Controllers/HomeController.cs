using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.Web.MvcPortal.Controllers
{
	public class HomeController : Controller
	{
		public ActionResult Index()
		{
			return View();
		}

		public ActionResult History()
		{
			return View();
		}

		public ActionResult ApplicationProcess()
		{
			return View();
		}

		public ActionResult Responsibilities()
		{
			return View();
		}

		public ActionResult Requirements()
		{
			return View();
		}

		public ActionResult FAQ()
		{
			return View();
		}

		public ActionResult Contact()
		{
			return View();
		}

		public ActionResult AccessDenied()
		{
			return View();
		}
	}
}
