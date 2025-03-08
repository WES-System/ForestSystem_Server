using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
	public class HTTPClientBll
	{
		public string HttpSend(string url, string json)
		{
			return new HttpClientAsync().SendAsync(url, json).Result;
		}
	}
}
