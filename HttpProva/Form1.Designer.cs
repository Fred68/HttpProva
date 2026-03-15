namespace HttpProva
{
	partial class Form1
	{
		/// <summary>
		/// Variabile di progettazione necessaria.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Pulire le risorse in uso.
		/// </summary>
		/// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
		protected override void Dispose(bool disposing)
		{
			if(disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Codice generato da Progettazione Windows Form

		/// <summary>
		/// Metodo necessario per il supporto della finestra di progettazione. Non modificare
		/// il contenuto del metodo con l'editor di codice.
		/// </summary>
		private void InitializeComponent()
		{
			this.btTestPost = new System.Windows.Forms.Button();
			this.btLogin = new System.Windows.Forms.Button();
			this.btLogout = new System.Windows.Forms.Button();
			this.btStat = new System.Windows.Forms.Button();
			this.btCommand1 = new System.Windows.Forms.Button();
			this.btCommand2 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// btTestPost
			// 
			this.btTestPost.Location = new System.Drawing.Point(12, 97);
			this.btTestPost.Name = "btTestPost";
			this.btTestPost.Size = new System.Drawing.Size(117, 42);
			this.btTestPost.TabIndex = 0;
			this.btTestPost.Text = "Prova POST";
			this.btTestPost.UseVisualStyleBackColor = true;
			this.btTestPost.Click += new System.EventHandler(this.btTestPost_Click);
			// 
			// btLogin
			// 
			this.btLogin.Location = new System.Drawing.Point(12, 25);
			this.btLogin.Name = "btLogin";
			this.btLogin.Size = new System.Drawing.Size(115, 47);
			this.btLogin.TabIndex = 1;
			this.btLogin.Text = "Login";
			this.btLogin.UseVisualStyleBackColor = true;
			this.btLogin.Click += new System.EventHandler(this.btLogin_Click);
			// 
			// btLogout
			// 
			this.btLogout.Location = new System.Drawing.Point(254, 25);
			this.btLogout.Name = "btLogout";
			this.btLogout.Size = new System.Drawing.Size(115, 47);
			this.btLogout.TabIndex = 2;
			this.btLogout.Text = "Logout";
			this.btLogout.UseVisualStyleBackColor = true;
			this.btLogout.Click += new System.EventHandler(this.btLogout_Click);
			// 
			// btStat
			// 
			this.btStat.Location = new System.Drawing.Point(133, 25);
			this.btStat.Name = "btStat";
			this.btStat.Size = new System.Drawing.Size(115, 47);
			this.btStat.TabIndex = 3;
			this.btStat.Text = "Stat";
			this.btStat.UseVisualStyleBackColor = true;
			this.btStat.Click += new System.EventHandler(this.btStat_Click);
			// 
			// btCommand1
			// 
			this.btCommand1.Location = new System.Drawing.Point(135, 97);
			this.btCommand1.Name = "btCommand1";
			this.btCommand1.Size = new System.Drawing.Size(117, 42);
			this.btCommand1.TabIndex = 4;
			this.btCommand1.Text = "Comando 1";
			this.btCommand1.UseVisualStyleBackColor = true;
			this.btCommand1.Click += new System.EventHandler(this.btCommand1_Click);
			// 
			// btCommand2
			// 
			this.btCommand2.Location = new System.Drawing.Point(258, 97);
			this.btCommand2.Name = "btCommand2";
			this.btCommand2.Size = new System.Drawing.Size(117, 42);
			this.btCommand2.TabIndex = 5;
			this.btCommand2.Text = "Comando 2";
			this.btCommand2.UseVisualStyleBackColor = true;
			this.btCommand2.Click += new System.EventHandler(this.btCommand2_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(481, 293);
			this.Controls.Add(this.btCommand2);
			this.Controls.Add(this.btCommand1);
			this.Controls.Add(this.btStat);
			this.Controls.Add(this.btLogout);
			this.Controls.Add(this.btLogin);
			this.Controls.Add(this.btTestPost);
			this.Name = "Form1";
			this.Text = "Form1";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btTestPost;
		private System.Windows.Forms.Button btLogin;
		private System.Windows.Forms.Button btLogout;
		private System.Windows.Forms.Button btStat;
		private System.Windows.Forms.Button btCommand1;
		private System.Windows.Forms.Button btCommand2;
	}
}

