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

		public async Task<Risposta> Comando(string[] lista)
		{
			Risposta r = new Risposta();
			KeyValuePair<string,string>[] kvps = new KeyValuePair<string, string>[lista.Length];
			for(int i=0; i<lista.Length; i++)
			{
				kvps[i] = new KeyValuePair<string, string>("P"+i.ToString(), lista[i]);
			}
			FormUrlEncodedContent stringContent = new FormUrlEncodedContent(kvps);
			r = await SendHttpAndRead(stringContent);
			return r;
		}

		public async Task<Risposta> Status()
		{
			Risposta r = new Risposta();
			FormUrlEncodedContent stringContent = new FormUrlEncodedContent( new[]
			{
				new KeyValuePair<string, string>("P0", "status")
			});
			r = await SendHttpAndRead(stringContent);
			return r;
		}

		public async Task<Risposta> Login(string usr, string pwd)
		{
			Risposta r = new Risposta();
			FormUrlEncodedContent stringContent = new FormUrlEncodedContent( new[]
			{
				new KeyValuePair<string, string>("P0", "login"),
				new KeyValuePair<string, string>("P1", usr),
				new KeyValuePair<string, string>("P2", pwd)
			});
			r = await SendHttpAndRead(stringContent);
			return r;
		}

		public async Task<Risposta> Logout()
		{
			Risposta r = new Risposta();
			FormUrlEncodedContent stringContent = new FormUrlEncodedContent( new[]
			{
				new KeyValuePair<string, string>("P0", "logout")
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
