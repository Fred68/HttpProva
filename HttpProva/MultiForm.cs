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
	public partial class MultiForm:Form
	{

		readonly int nRowS = 5;
		readonly string pwd = "*";

		public MultiForm(string[] labels, string[] val)
		{
			InitializeComponent();
			int n = Math.Min(labels.Length, val.Length);		// Numero minimo
			for(int i=0; i<nRowS; i++)							// Percorre tutto
			{
				Control[] lbls = this.Controls.Find($"label{idFromNum(i,2)}" ,false);
				Control[] tbxs = this.Controls.Find($"tb{idFromNum(i,2)}" ,false);
				if( (lbls.Length == 1) && (tbxs.Length == 1) )
				{
					if(i<n)
					{
						((Label)lbls[0]).Text = labels[i];
						((TextBox)tbxs[0]).Text = val[i];
						((TextBox)tbxs[0]).PasswordChar = '\0';
						lbls[0].Visible = tbxs[0].Visible = true;
						if(val[i].StartsWith(pwd))
						{
							((TextBox)tbxs[0]).Text = string.Empty;
							((TextBox)tbxs[0]).PasswordChar = pwd[0];
						}
					}
					else
					{
						lbls[0].Visible = tbxs[0].Visible = false;
					}
				}
			}
		}

		string idFromNum(int num,int lmax)
		{
			string s = $"{num}";
			int add = lmax-s.Length;
			if(add > 0)
			{
				s = (new string('0',add)) + s;
			}
			if( (s.Length>lmax) || (s.Length < 1))
				s = "ERR";

			return s;
		}

		public string GetValue(int i)
		{
			string s = "";
			Control [] ctrls = this.Controls.Find($"tb{idFromNum(i,2)}" ,false);
			if(ctrls.Length == 1)
			{
				s = ((TextBox)ctrls[0]).Text;
			}
			return s;
		}

	}
}
