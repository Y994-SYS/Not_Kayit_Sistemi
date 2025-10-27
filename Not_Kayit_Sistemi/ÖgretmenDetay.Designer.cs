namespace Not_Kayit_Sistemi
{
	partial class FrmOgretmenDetay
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
			this.components = new System.ComponentModel.Container();
			this.grpBOgrenciEK = new System.Windows.Forms.GroupBox();
			this.btnOGk = new System.Windows.Forms.Button();
			this.txtSoyad = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txtAd = new System.Windows.Forms.TextBox();
			this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.grpSinavnot1 = new System.Windows.Forms.GroupBox();
			this.txtS3 = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.btnNotG = new System.Windows.Forms.Button();
			this.txt2 = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.txts1 = new System.Windows.Forms.TextBox();
			this.grpSinavNot = new System.Windows.Forms.GroupBox();
			this.lblKalan = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.lblGecen = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.lblOrtalama = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.oGIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.oGRNUMARADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.oGRADDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.oGRSOYADDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.oGRS1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.oGRS2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.oGRS3DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.oRTALAMADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dURUMDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.tblDERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.dbNotKayıtDataSet = new Not_Kayit_Sistemi.DbNotKayıtDataSet();
			this.tbl_DERSTableAdapter = new Not_Kayit_Sistemi.DbNotKayıtDataSetTableAdapters.Tbl_DERSTableAdapter();
			this.grpBOgrenciEK.SuspendLayout();
			this.grpSinavnot1.SuspendLayout();
			this.grpSinavNot.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tblDERSBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dbNotKayıtDataSet)).BeginInit();
			this.SuspendLayout();
			// 
			// grpBOgrenciEK
			// 
			this.grpBOgrenciEK.BackColor = System.Drawing.Color.Khaki;
			this.grpBOgrenciEK.Controls.Add(this.btnOGk);
			this.grpBOgrenciEK.Controls.Add(this.txtSoyad);
			this.grpBOgrenciEK.Controls.Add(this.label3);
			this.grpBOgrenciEK.Controls.Add(this.label2);
			this.grpBOgrenciEK.Controls.Add(this.txtAd);
			this.grpBOgrenciEK.Controls.Add(this.maskedTextBox1);
			this.grpBOgrenciEK.Controls.Add(this.label1);
			this.grpBOgrenciEK.Location = new System.Drawing.Point(3, 12);
			this.grpBOgrenciEK.Name = "grpBOgrenciEK";
			this.grpBOgrenciEK.Size = new System.Drawing.Size(341, 337);
			this.grpBOgrenciEK.TabIndex = 0;
			this.grpBOgrenciEK.TabStop = false;
			this.grpBOgrenciEK.Text = "Öğrenci Ekle";
			// 
			// btnOGk
			// 
			this.btnOGk.Location = new System.Drawing.Point(118, 267);
			this.btnOGk.Name = "btnOGk";
			this.btnOGk.Size = new System.Drawing.Size(204, 50);
			this.btnOGk.TabIndex = 6;
			this.btnOGk.Text = "Öğrenci Kaydet";
			this.btnOGk.UseVisualStyleBackColor = true;
			this.btnOGk.Click += new System.EventHandler(this.btnOGk_Click);
			// 
			// txtSoyad
			// 
			this.txtSoyad.Location = new System.Drawing.Point(154, 202);
			this.txtSoyad.Name = "txtSoyad";
			this.txtSoyad.Size = new System.Drawing.Size(168, 34);
			this.txtSoyad.TabIndex = 5;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(43, 202);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(93, 29);
			this.label3.TabIndex = 4;
			this.label3.Text = "Soyad:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(85, 130);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(51, 29);
			this.label2.TabIndex = 3;
			this.label2.Text = "Ad:";
			// 
			// txtAd
			// 
			this.txtAd.Location = new System.Drawing.Point(154, 130);
			this.txtAd.Name = "txtAd";
			this.txtAd.Size = new System.Drawing.Size(168, 34);
			this.txtAd.TabIndex = 2;
			// 
			// maskedTextBox1
			// 
			this.maskedTextBox1.Location = new System.Drawing.Point(154, 61);
			this.maskedTextBox1.Mask = "0000";
			this.maskedTextBox1.Name = "maskedTextBox1";
			this.maskedTextBox1.Size = new System.Drawing.Size(168, 34);
			this.maskedTextBox1.TabIndex = 1;
			this.maskedTextBox1.ValidatingType = typeof(int);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(25, 61);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(111, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "Numara:";
			// 
			// grpSinavnot1
			// 
			this.grpSinavnot1.BackColor = System.Drawing.Color.Khaki;
			this.grpSinavnot1.Controls.Add(this.txtS3);
			this.grpSinavnot1.Controls.Add(this.label7);
			this.grpSinavnot1.Controls.Add(this.btnNotG);
			this.grpSinavnot1.Controls.Add(this.txt2);
			this.grpSinavnot1.Controls.Add(this.label4);
			this.grpSinavnot1.Controls.Add(this.label5);
			this.grpSinavnot1.Controls.Add(this.txts1);
			this.grpSinavnot1.Location = new System.Drawing.Point(367, 12);
			this.grpSinavnot1.Name = "grpSinavnot1";
			this.grpSinavnot1.Size = new System.Drawing.Size(341, 337);
			this.grpSinavnot1.TabIndex = 7;
			this.grpSinavnot1.TabStop = false;
			this.grpSinavnot1.Text = "Sınav Notları";
			// 
			// txtS3
			// 
			this.txtS3.Location = new System.Drawing.Point(118, 160);
			this.txtS3.Name = "txtS3";
			this.txtS3.Size = new System.Drawing.Size(204, 34);
			this.txtS3.TabIndex = 9;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(14, 165);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(98, 29);
			this.label7.TabIndex = 8;
			this.label7.Text = "Sınav 3";
			// 
			// btnNotG
			// 
			this.btnNotG.Location = new System.Drawing.Point(118, 217);
			this.btnNotG.Name = "btnNotG";
			this.btnNotG.Size = new System.Drawing.Size(204, 50);
			this.btnNotG.TabIndex = 6;
			this.btnNotG.Text = "Not Giriş";
			this.btnNotG.UseVisualStyleBackColor = true;
			this.btnNotG.Click += new System.EventHandler(this.btnNotG_Click);
			// 
			// txt2
			// 
			this.txt2.Location = new System.Drawing.Point(118, 107);
			this.txt2.Name = "txt2";
			this.txt2.Size = new System.Drawing.Size(204, 34);
			this.txt2.TabIndex = 5;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(6, 107);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(98, 29);
			this.label4.TabIndex = 4;
			this.label4.Text = "Sınav 2";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(6, 61);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(98, 29);
			this.label5.TabIndex = 3;
			this.label5.Text = "Sınav 1";
			// 
			// txts1
			// 
			this.txts1.Location = new System.Drawing.Point(118, 58);
			this.txts1.Name = "txts1";
			this.txts1.Size = new System.Drawing.Size(204, 34);
			this.txts1.TabIndex = 2;
			// 
			// grpSinavNot
			// 
			this.grpSinavNot.Controls.Add(this.lblKalan);
			this.grpSinavNot.Controls.Add(this.label11);
			this.grpSinavNot.Controls.Add(this.lblGecen);
			this.grpSinavNot.Controls.Add(this.label9);
			this.grpSinavNot.Controls.Add(this.lblOrtalama);
			this.grpSinavNot.Controls.Add(this.label6);
			this.grpSinavNot.Location = new System.Drawing.Point(714, 24);
			this.grpSinavNot.Name = "grpSinavNot";
			this.grpSinavNot.Size = new System.Drawing.Size(276, 325);
			this.grpSinavNot.TabIndex = 8;
			this.grpSinavNot.TabStop = false;
			this.grpSinavNot.Text = "Sınav Notları";
			// 
			// lblKalan
			// 
			this.lblKalan.AutoSize = true;
			this.lblKalan.Location = new System.Drawing.Point(181, 145);
			this.lblKalan.Name = "lblKalan";
			this.lblKalan.Size = new System.Drawing.Size(41, 29);
			this.lblKalan.TabIndex = 5;
			this.lblKalan.Text = "00";
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(12, 145);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(163, 29);
			this.label11.TabIndex = 4;
			this.label11.Text = "Kalan Sayısı:";
			// 
			// lblGecen
			// 
			this.lblGecen.AutoSize = true;
			this.lblGecen.Location = new System.Drawing.Point(181, 95);
			this.lblGecen.Name = "lblGecen";
			this.lblGecen.Size = new System.Drawing.Size(41, 29);
			this.lblGecen.TabIndex = 3;
			this.lblGecen.Text = "00";
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(2, 92);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(173, 29);
			this.label9.TabIndex = 2;
			this.label9.Text = "Geçen Sayısı:";
			// 
			// lblOrtalama
			// 
			this.lblOrtalama.AutoSize = true;
			this.lblOrtalama.Location = new System.Drawing.Point(181, 46);
			this.lblOrtalama.Name = "lblOrtalama";
			this.lblOrtalama.Size = new System.Drawing.Size(41, 29);
			this.lblOrtalama.TabIndex = 1;
			this.lblOrtalama.Text = "00";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(49, 43);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(126, 29);
			this.label6.TabIndex = 0;
			this.label6.Text = "Ortalama:";
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.dataGridView1);
			this.groupBox3.Location = new System.Drawing.Point(12, 335);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(1038, 240);
			this.groupBox3.TabIndex = 9;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "groupBox3";
			// 
			// dataGridView1
			// 
			this.dataGridView1.AutoGenerateColumns = false;
			this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.oGIDDataGridViewTextBoxColumn,
            this.oGRNUMARADataGridViewTextBoxColumn,
            this.oGRADDataGridViewTextBoxColumn,
            this.oGRSOYADDataGridViewTextBoxColumn,
            this.oGRS1DataGridViewTextBoxColumn,
            this.oGRS2DataGridViewTextBoxColumn,
            this.oGRS3DataGridViewTextBoxColumn,
            this.oRTALAMADataGridViewTextBoxColumn,
            this.dURUMDataGridViewCheckBoxColumn});
			this.dataGridView1.DataSource = this.tblDERSBindingSource;
			this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dataGridView1.Location = new System.Drawing.Point(3, 30);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersWidth = 51;
			this.dataGridView1.RowTemplate.Height = 24;
			this.dataGridView1.Size = new System.Drawing.Size(1032, 207);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			// 
			// oGIDDataGridViewTextBoxColumn
			// 
			this.oGIDDataGridViewTextBoxColumn.DataPropertyName = "OGID";
			this.oGIDDataGridViewTextBoxColumn.HeaderText = "OGID";
			this.oGIDDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oGIDDataGridViewTextBoxColumn.Name = "oGIDDataGridViewTextBoxColumn";
			this.oGIDDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// oGRNUMARADataGridViewTextBoxColumn
			// 
			this.oGRNUMARADataGridViewTextBoxColumn.DataPropertyName = "OGRNUMARA";
			this.oGRNUMARADataGridViewTextBoxColumn.HeaderText = "OGRNUMARA";
			this.oGRNUMARADataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oGRNUMARADataGridViewTextBoxColumn.Name = "oGRNUMARADataGridViewTextBoxColumn";
			// 
			// oGRADDataGridViewTextBoxColumn
			// 
			this.oGRADDataGridViewTextBoxColumn.DataPropertyName = "OGRAD";
			this.oGRADDataGridViewTextBoxColumn.HeaderText = "OGRAD";
			this.oGRADDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oGRADDataGridViewTextBoxColumn.Name = "oGRADDataGridViewTextBoxColumn";
			// 
			// oGRSOYADDataGridViewTextBoxColumn
			// 
			this.oGRSOYADDataGridViewTextBoxColumn.DataPropertyName = "OGRSOYAD";
			this.oGRSOYADDataGridViewTextBoxColumn.HeaderText = "OGRSOYAD";
			this.oGRSOYADDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oGRSOYADDataGridViewTextBoxColumn.Name = "oGRSOYADDataGridViewTextBoxColumn";
			// 
			// oGRS1DataGridViewTextBoxColumn
			// 
			this.oGRS1DataGridViewTextBoxColumn.DataPropertyName = "OGRS1";
			this.oGRS1DataGridViewTextBoxColumn.HeaderText = "OGRS1";
			this.oGRS1DataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oGRS1DataGridViewTextBoxColumn.Name = "oGRS1DataGridViewTextBoxColumn";
			// 
			// oGRS2DataGridViewTextBoxColumn
			// 
			this.oGRS2DataGridViewTextBoxColumn.DataPropertyName = "OGRS2";
			this.oGRS2DataGridViewTextBoxColumn.HeaderText = "OGRS2";
			this.oGRS2DataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oGRS2DataGridViewTextBoxColumn.Name = "oGRS2DataGridViewTextBoxColumn";
			// 
			// oGRS3DataGridViewTextBoxColumn
			// 
			this.oGRS3DataGridViewTextBoxColumn.DataPropertyName = "OGRS3";
			this.oGRS3DataGridViewTextBoxColumn.HeaderText = "OGRS3";
			this.oGRS3DataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oGRS3DataGridViewTextBoxColumn.Name = "oGRS3DataGridViewTextBoxColumn";
			// 
			// oRTALAMADataGridViewTextBoxColumn
			// 
			this.oRTALAMADataGridViewTextBoxColumn.DataPropertyName = "ORTALAMA";
			this.oRTALAMADataGridViewTextBoxColumn.HeaderText = "ORTALAMA";
			this.oRTALAMADataGridViewTextBoxColumn.MinimumWidth = 6;
			this.oRTALAMADataGridViewTextBoxColumn.Name = "oRTALAMADataGridViewTextBoxColumn";
			// 
			// dURUMDataGridViewCheckBoxColumn
			// 
			this.dURUMDataGridViewCheckBoxColumn.DataPropertyName = "DURUM";
			this.dURUMDataGridViewCheckBoxColumn.HeaderText = "DURUM";
			this.dURUMDataGridViewCheckBoxColumn.MinimumWidth = 6;
			this.dURUMDataGridViewCheckBoxColumn.Name = "dURUMDataGridViewCheckBoxColumn";
			// 
			// tblDERSBindingSource
			// 
			this.tblDERSBindingSource.DataMember = "Tbl_DERS";
			this.tblDERSBindingSource.DataSource = this.dbNotKayıtDataSet;
			// 
			// dbNotKayıtDataSet
			// 
			this.dbNotKayıtDataSet.DataSetName = "DbNotKayıtDataSet";
			this.dbNotKayıtDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// tbl_DERSTableAdapter
			// 
			this.tbl_DERSTableAdapter.ClearBeforeFill = true;
			// 
			// FrmOgretmenDetay
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 29F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Khaki;
			this.ClientSize = new System.Drawing.Size(1062, 580);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.grpSinavNot);
			this.Controls.Add(this.grpSinavnot1);
			this.Controls.Add(this.grpBOgrenciEK);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
			this.Name = "FrmOgretmenDetay";
			this.Text = "ÖgretmenDetay";
			this.Load += new System.EventHandler(this.ÖgretmenDetay_Load);
			this.grpBOgrenciEK.ResumeLayout(false);
			this.grpBOgrenciEK.PerformLayout();
			this.grpSinavnot1.ResumeLayout(false);
			this.grpSinavnot1.PerformLayout();
			this.grpSinavNot.ResumeLayout(false);
			this.grpSinavNot.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tblDERSBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dbNotKayıtDataSet)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox grpBOgrenciEK;
		private System.Windows.Forms.MaskedTextBox maskedTextBox1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtSoyad;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtAd;
		private System.Windows.Forms.Button btnOGk;
		private System.Windows.Forms.GroupBox grpSinavnot1;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Button btnNotG;
		private System.Windows.Forms.TextBox txt2;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox txts1;
		private System.Windows.Forms.TextBox txtS3;
		private System.Windows.Forms.GroupBox grpSinavNot;
		private System.Windows.Forms.Label lblKalan;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.Label lblGecen;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label lblOrtalama;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.GroupBox groupBox3;
		private System.Windows.Forms.DataGridView dataGridView1;
		private DbNotKayıtDataSet dbNotKayıtDataSet;
		private System.Windows.Forms.BindingSource tblDERSBindingSource;
		private DbNotKayıtDataSetTableAdapters.Tbl_DERSTableAdapter tbl_DERSTableAdapter;
		private System.Windows.Forms.DataGridViewTextBoxColumn oGIDDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn oGRNUMARADataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn oGRADDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn oGRSOYADDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn oGRS1DataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn oGRS2DataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn oGRS3DataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn oRTALAMADataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewCheckBoxColumn dURUMDataGridViewCheckBoxColumn;
	}
}