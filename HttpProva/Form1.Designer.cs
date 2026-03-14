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
			this.btExePost = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// btExePost
			// 
			this.btExePost.Location = new System.Drawing.Point(64, 78);
			this.btExePost.Name = "btExePost";
			this.btExePost.Size = new System.Drawing.Size(151, 70);
			this.btExePost.TabIndex = 0;
			this.btExePost.Text = "Esegui POST";
			this.btExePost.UseVisualStyleBackColor = true;
			this.btExePost.Click += new System.EventHandler(this.btExePost_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(481, 293);
			this.Controls.Add(this.btExePost);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btExePost;
	}
}

