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
		public async Task<string> HttpSend(string url, string json, string token = "", string wimes = "")
		{
			return await HttpClientAsync.Instance.SendAsync(url, json, token, wimes);
		}
	}
}
