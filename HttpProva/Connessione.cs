using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http;


namespace HttpProva
{
	public class Connessione
	{
		static HttpClient _httpClient;
		Uri _uri;	
		

		public Connessione(string url)
		{
			_uri = new Uri(url);
			_httpClient = new HttpClient();
		}

		public async Task<Risposta> PostSemplice(string msg)
		{
			Risposta r = new Risposta();
			FormUrlEncodedContent stringContent = new FormUrlEncodedContent( new[]
			{
				new KeyValuePair<string, string>("P0", "MSG"),
				new KeyValuePair<string, string>("P1", msg)
			});
			r = await SendHttpAndRead(stringContent);
			return r;
		}

		protected async Task<Risposta> SendHttpAndRead(FormUrlEncodedContent post)
		{
			Risposta r = new Risposta();
			string res = string.Empty;
			try
			{
				HttpResponseMessage msgResp = await _httpClient.PostAsync(_uri, post);
				res = await msgResp.Content.ReadAsStringAsync();
			}
			catch (Exception ex)
			{
				res = $"Errore: {ex.ToString()}";
			}
			r.SetRisposta(res);
			return r;
		}
	}
}
