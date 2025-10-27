namespace Not_Kayit_Sistemi
{
	partial class Form1
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
			this.btnGrisyap = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(37, 111);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(232, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "ÖĞRENCİ NUMARA";
			// 
			// maskedTextBox1
			// 
			this.maskedTextBox1.Location = new System.Drawing.Point(275, 111);
			this.maskedTextBox1.Mask = "0000";
			this.maskedTextBox1.Name = "maskedTextBox1";
			this.maskedTextBox1.Size = new System.Drawing.Size(164, 34);
			this.maskedTextBox1.TabIndex = 1;
			this.maskedTextBox1.ValidatingType = typeof(int);
			this.maskedTextBox1.TextChanged += new System.EventHandler(this.maskedTextBox1_TextChanged);
			// 
			// btnGrisyap
			// 
			this.btnGrisyap.Location = new System.Drawing.Point(275, 167);
			this.btnGrisyap.Name = "btnGrisyap";
			this.btnGrisyap.Size = new System.Drawing.Size(164, 41);
			this.btnGrisyap.TabIndex = 2;
			this.btnGrisyap.Text = "Giriş Yap";
			this.btnGrisyap.UseVisualStyleBackColor = true;
			this.btnGrisyap.Click += new System.EventHandler(this.btnGrisyap_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Khaki;
			this.ClientSize = new System.Drawing.Size(658, 264);
			this.Controls.Add(this.btnGrisyap);
			this.Controls.Add(this.maskedTextBox1);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.Margin = new System.Windows.Forms.Padding(5);
			this.Name = "Form1";
			this.Text = "Ögrenci Not Kayıt Sistemi";
			this.Load += new System.EventHandler(this.Form1_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.MaskedTextBox maskedTextBox1;
		private System.Windows.Forms.Button btnGrisyap;
	}
}

