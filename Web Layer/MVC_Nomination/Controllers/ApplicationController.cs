using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Configuration;

namespace NCSF.Portal.Web.MvcPortal.Controllers
{
	public class ApplicationController : Controller
	{
		public ActionResult Index()
		{
			return View();
		}
	}
}
