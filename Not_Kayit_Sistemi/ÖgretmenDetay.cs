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
using System.Security.Cryptography;

namespace Not_Kayit_Sistemi
{
	public partial class FrmOgretmenDetay : Form
	{
		public FrmOgretmenDetay()
		{
			InitializeComponent();
		}
		SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-PJFK8C4;Initial Catalog=DbNotKayıt;Integrated Security=True; TrustServerCertificate=True");
		

		private void ÖgretmenDetay_Load(object sender, EventArgs e)
		{
            // TODO: This line of code loads data into the 'dbNotKayıtDataSet.Tbl_DERS' table. You can move, or remove it, as needed.
            this.tbl_DERSTableAdapter.Fill(this.dbNotKayıtDataSet.Tbl_DERS);

        }

		private void btnOGk_Click(object sender, EventArgs e)
		{
			baglanti.Open();
			SqlCommand komut = new SqlCommand("insert into Tbl_Ders (OGRNUMARA,OGRAD,OGRSOYAD) values (@p1,@p2,@p3)", baglanti);
			komut.Parameters.AddWithValue("@p1", maskedTextBox1.Text);
			komut.Parameters.AddWithValue("@p2", txtAd.Text);
			komut.Parameters.AddWithValue("@p3", txtSoyad.Text);
			komut.ExecuteNonQuery();
			baglanti.Close();
			MessageBox.Show("Öğrenci Sisteme Eklendi");
			this.tbl_DERSTableAdapter.Fill(this.dbNotKayıtDataSet.Tbl_DERS);
		}

		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int secilen = dataGridView1.SelectedCells[0].RowIndex;

			maskedTextBox1.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
			txtAd.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
			txtSoyad.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
			txts1.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
			txt2.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
			txtS3.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();

		}

		private void btnNotG_Click(object sender, EventArgs e)
		{
			double ortalama, s1, s2, s3;
			string durum;

			// 1. Önce değerleri al ve ortalamayı hesapla
			try
			{
				s1 = Convert.ToDouble(txts1.Text);
				s2 = Convert.ToDouble(txt2.Text); // Kodunuzda 'txt2' yazıyordu, 'txts2' olabilir
				s3 = Convert.ToDouble(txtS3.Text);
				ortalama = (s1 + s2 + s3) / 3;
			}
			catch (FormatException)
			{
				MessageBox.Show("Lütfen sınav notlarını geçerli bir sayı olarak girin.", "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return; // Sayısal olmayan bir giriş varsa işlemi durdur
			}

			// 2. Yeni ortalamaya göre durumu BELİRLE (MANTIK HATASI DÜZELTİLDİ)
			if (ortalama >= 50)
				durum = "True";
			else
				durum = "False";

			// 3. Yeni ortalamayı etikete yaz
			// Virgülden sonra 2 basamak göstermek için "F2" formatını kullanmak daha iyidir
			lblOrtalama.Text = ortalama.ToString("F2");

			// 4. Veritabanı işlemlerini GÜVENLİ BLOK içinde yap
			// 'try...finally' bloğu, hata olsa bile bağlantının kapanmasını GARANTİLER.
			try
			{
				// Bağlantıyı SADECE BİR KEZ aç
				baglanti.Open();

				// === GÜNCELLEME İŞLEMİ ===
				// SQL YAZIM HATALARI DÜZELTİLDİ: 'güncelleme' -> 'update', 'burada' -> 'where'
				string updateQuery = "update Tbl_Ders set OGRS1=@p1, OGRS2=@p2, OGRS3=@p3, ORTALAMA=@p4, DURUM=@p5 where OGRNUMARA=@p6";

				// 'using' bloğu, 'komut' nesnesinin işi bitince hafızadan atılmasını sağlar.
				using (SqlCommand komut = new SqlCommand(updateQuery, baglanti))
				{
					// Parametreler eklendi
					komut.Parameters.AddWithValue("@p1", s1);
					komut.Parameters.AddWithValue("@p2", s2);
					komut.Parameters.AddWithValue("@p3", s3);

					// Not: Etiketten (lblOrtalama.Text) okumak yerine, 
					// hesapladığımız 'ortalama' değişkenini göndermek daha doğrudur.
					// Veritabanı sütununuz 'decimal' ise Convert.ToDecimal kullanın.
					komut.Parameters.AddWithValue("@p4", Convert.ToDecimal(ortalama));

					komut.Parameters.AddWithValue("@p5", durum);

					komut.Parameters.AddWithValue("@p6", maskedTextBox1.Text);

					// Komutu çalıştır
					komut.ExecuteNonQuery();
				} // 'komut' burada otomatik olarak sonlanır

				MessageBox.Show("Notlar Güncellendi");

				// DataSet'i yenile
				this.tbl_DERSTableAdapter.Fill(this.dbNotKayıtDataSet.Tbl_DERS);

				// === ORTALAMAYI FORMATLI ÇEKME İŞLEMİ ===
				// 'using' ile 'komut2' ve 'dr' için güvenli blok
				string selectAvgQuery = "Select CAST(ORTALAMA AS DECIMAL(5,2)) From Tbl_Ders where OGRNUMARA=@p1";
				using (SqlCommand komut2 = new SqlCommand(selectAvgQuery, baglanti))
				{
					komut2.Parameters.AddWithValue("@p1", maskedTextBox1.Text);
					using (SqlDataReader dr = komut2.ExecuteReader())
					{
						// Bu sorgu tek bir sonuç döndüreceği için 'while' yerine 'if' kullanmak daha doğrudur.
						if (dr.Read())
						{
							lblOrtalama.Text = Convert.ToString(dr[0]);
						}
					} // 'dr' burada otomatik olarak kapanır
				} // 'komut2' burada otomatik olarak sonlanır

				// === GEÇEN VE KALAN SAYISINI TEK SEFERDE ÇEKME (VERİMLİ YÖNTEM) ===
				// SQL YAZIM HATALARI DÜZELTİLDİ ve iki sorgu birleştirildi
				string countQuery = "SELECT COUNT(CASE WHEN DURUM = 'True' THEN 1 END) AS GecenSayisi, " +
									"COUNT(CASE WHEN DURUM = 'False' THEN 1 END) AS KalanSayisi " +
									"FROM Tbl_Ders";

				using (SqlCommand komut3 = new SqlCommand(countQuery, baglanti))
				{
					using (SqlDataReader dr2 = komut3.ExecuteReader())
					{
						// Bu sorgu da tek satır döndürür (GecenSayisi, KalanSayisi)
						if (dr2.Read())
						{
							lblGecen.Text = Convert.ToString(dr2[0]); // İlk sütun (Geçen Sayısı)
							lblKalan.Text = Convert.ToString(dr2[1]); // İkinci sütun (Kalan Sayısı)
						}
					} // 'dr2' burada otomatik olarak kapanır
				} // 'komut3' burada otomatik olarak sonlanır

				// 'komut4'e artık gerek kalmadı!
			}
			catch (Exception ex)
			{
				// Bir hata olursa kullanıcıya göster
				MessageBox.Show("Bir veritabanı hatası oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				// 'finally' bloğu, kod hata alsa BİLE çalışır.
				// Bu sayede bağlantının her zaman kapanmasını garantilersin.
				if (baglanti.State == System.Data.ConnectionState.Open)
				{
					baglanti.Close();
				}
			}
		}
	}
}
