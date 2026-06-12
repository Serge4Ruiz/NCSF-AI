using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.Web.MvcPortal.Controllers
{
	public class SchoolController : Controller
	{
		public ActionResult Index()
		{
			return View();
		}
	}
}
