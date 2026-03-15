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
	public partial class LoginForm:Form
	{
		public LoginForm()
		{
			InitializeComponent();
		}

		public string User
		{
			get {return tbUsr.Text; }
		}
		public string Password
		{
			get {return tbPwd.Text; }
		}

	}
}
