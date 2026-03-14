using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HttpProva
{
	public partial class Form1:Form
	{
		
		string url = "http://localhost/LoginPage/server.php";

		static Connessione conn = null;
		
		public Form1()
		{
			InitializeComponent();
			conn = new Connessione(url);
		}

		private async void PostSemplice()
		{
			if(conn != null)
			{
				Risposta res = await conn.PostSemplice("pippo");
				MessageBox.Show($"{res.ToString()}",$"{url}");
			}
		}

		private void btExePost_Click(object sender,EventArgs e)
		{
			PostSemplice();
		}
	}
}
