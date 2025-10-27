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
	public partial class FrmOgrenciDetay : Form
	{
		public FrmOgrenciDetay()
		{
			InitializeComponent();
		}
		//Data Source = DESKTOP - PJFK8C4; Initial Catalog = DbNotKayıt; Integrated Security = True; Trust Server Certificate=True
		public string numara;
		SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-PJFK8C4;Initial Catalog=DbNotKayıt;Integrated Security=True; TrustServerCertificate=True");
		private void FrmOgrenciDetay_Load(object sender, EventArgs e)
		{
			lblNumara.Text = numara;
			baglanti.Open();

			SqlCommand komut = new SqlCommand("Select * From Tbl_Ders where OGRNUMARA=@p1", baglanti);
			komut.Parameters.AddWithValue("@p1", numara);
			SqlDataReader dr = komut.ExecuteReader();
			while (dr.Read())
			{
				lblAdSoyad.Text = dr[2] + " " + dr[3].ToString();
				lblSinav1.Text = dr[4].ToString();
				lblSinav2.Text = dr[5].ToString();
				lblSinav3.Text = dr[6].ToString();
				lblOrtalama.Text = dr[7].ToString();
				bool durum = Convert.ToBoolean(dr[8]);
				lblDurum.Text = durum ? "Geçti" : "Kaldı";
			}
			baglanti.Close();
		}
	}
}
