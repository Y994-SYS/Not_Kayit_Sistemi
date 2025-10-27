using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Not_Kayit_Sistemi
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}
		
		private void btnGrisyap_Click(object sender, EventArgs e)
		{
			FrmOgrenciDetay frm = new FrmOgrenciDetay();
			frm.numara = maskedTextBox1.Text;
			frm.Show();
	

		}


		private void maskedTextBox1_TextChanged(object sender, EventArgs e)
		{
			if (maskedTextBox1.Text == "1111")
			{
				FrmOgretmenDetay frm = new FrmOgretmenDetay();
				frm.Show();
			}
		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}
	}
}
