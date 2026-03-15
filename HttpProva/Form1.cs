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
		
		string url = "https://localhost/LoginPage/server.php";
		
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

		private async void Login()
		{
			if(conn != null)
			{
				string[] desc = new string[]{"Utente","password"};
				string[] ini = new string[]{"pippo","*"};
				MultiForm fl = new MultiForm(desc,ini);
				if(fl.ShowDialog() == DialogResult.OK )
				{
					Risposta res = await conn.Login(fl.GetValue(0),fl.GetValue(1));
					MessageBox.Show($"{res.ToString()}",$"{url}");
				}
			}	
		}
		private async void Status()
		{
			if(conn != null)
			{
				Risposta res = await conn.Status();
				MessageBox.Show($"{res.ToString()}",$"{url}");
			}		
		}

		private async void Comando(string[] lista)
		{
			if(conn != null)
			{
				Risposta res = await conn.Comando(lista);
				MessageBox.Show($"{res.ToString()}",$"{url}");
			}	
		}

		private async void Logout()
		{
			if(conn != null)
			{
				Risposta res = await conn.Logout();
				MessageBox.Show($"{res.ToString()}",$"{url}");
			}	
		}

		private void btTestPost_Click(object sender,EventArgs e)
		{
			PostSemplice();
		}

		private void btLogin_Click(object sender,EventArgs e)
		{
			Login();
		}
		private void btStat_Click(object sender,EventArgs e)
		{
			Status();
		}

		private void btLogout_Click(object sender,EventArgs e)
		{
			Logout();
		}
		private void btCommand1_Click(object sender,EventArgs e)
		{
			Comando(new string[]{"comando1","pippo","pluto"});
		}
		private void btCommand2_Click(object sender,EventArgs e)
		{
			Comando(new string[]{"comando2","paperino"});
		}
		private void Form1_FormClosing(object sender,FormClosingEventArgs e)
		{
			if(MessageBox.Show("Disconnettersi ed uscire dal programma ?","Chiusura...",MessageBoxButtons.OKCancel) != DialogResult.OK)
			{
				e.Cancel = true;
			}
			
		}

		private void Form1_FormClosed(object sender,FormClosedEventArgs e)
		{
			Logout();
		
		}

		
	}
}
