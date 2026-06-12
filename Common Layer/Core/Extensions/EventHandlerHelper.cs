using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class EventHandlerHelper
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="handler"></param>
		public static void Raise(this EventHandler handler)
		{
			Raise(handler, null, EventArgs.Empty);
		}
	
		/// <summary>
		/// 
		/// </summary>
		/// <param name="handler"></param>
		/// <param name="sender"></param>
		public static void Raise(this EventHandler handler, object sender)
		{
			Raise(handler, sender, EventArgs.Empty);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="handler"></param>
		/// <param name="args"></param>
		public static void Raise(this EventHandler handler, EventArgs args)
		{
			Raise(handler, null, args);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="handler"></param>
		/// <param name="sender"></param>
		/// <param name="args"></param>
		public static void Raise(this EventHandler handler, object sender, EventArgs args)
		{
			if (handler != null)
				handler(sender, args);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="handler"></param>
		/// <param name="sender"></param>
		/// <param name="args"></param>
		public static void Raise<T>(this EventHandler<T> handler, object sender, T args) where T : EventArgs
		{
			if (handler != null)
				handler(sender, args);
		}
	}
}
