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

namespace EntityOrnek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        DbSinavOgrenciEntities db = new DbSinavOgrenciEntities();

        private void btnDersListesi_Click(object sender, EventArgs e)
        {
            SqlConnection bgl =
                new SqlConnection(
                    "Data Source=BARBAROS;Initial Catalog=Db.SınavOgrenci;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand("select * from Tbl_Dersler", bgl);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnOgrenciListele_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBL_OGRENCI.ToList();
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].Visible = false;
        }

        private void btnNotListesi_Click(object sender, EventArgs e)
        {
            // Linq Sorgusu oluşturma

            var query = from item in db.TBL_NOTLAR
                select new
                {
                    item.NOTID,
                    item.OGR,
                    item.DERS,
                    item.SINAV1,
                    item.SINAV2,
                    item.SINAV3,
                    item.ORTALAMA,
                    item.DURUM
                };

            dataGridView1.DataSource = query.ToList();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            TBL_OGRENCI t = new TBL_OGRENCI();
            t.AD = txtOgrenciAd.Text;
            t.SOYAD = txtOgrenciSoyad.Text;
            db.TBL_OGRENCI.Add(t);
            db.SaveChanges();
            MessageBox.Show("Öğrenci Listeye Eklenmiştir!");
        }

        private void btnDersEkle_Click(object sender, EventArgs e)
        {
            TBL_DERSLER d = new TBL_DERSLER();
            d.DERSAD = txtDersAd.Text;
            db.TBL_DERSLER.Add(d);
            db.SaveChanges();
            MessageBox.Show("Ders Listeye Eklenmiştir!");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtOgrenciId.Text);
            var x = db.TBL_OGRENCI.Find(id);
            db.TBL_OGRENCI.Remove(x);
            db.SaveChanges();
            MessageBox.Show("Öğrenci Sistemden Silindi!");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Güncelleme metodu yok, onun yerine bir "atama" yapılması gerekiyor.
            int id = Convert.ToInt16(txtOgrenciId.Text);
            var x = db.TBL_OGRENCI.Find(id);
            x.AD = txtOgrenciAd.Text;
            x.SOYAD = txtOgrenciSoyad.Text;
            x.FOTOGRAF = txtOgrenciFotograf.Text;
            db.SaveChanges();
            MessageBox.Show("Öğrenci Bilgileri Başarıyla Güncellendi");
        }

        private void btnProsedur_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.NOTLISTESI();
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            // Lambda yöntemini öğreniyorum. LinQ'lerde çok kolaylık sağlıyor.

            dataGridView1.DataSource = db.TBL_OGRENCI
                .Where(x => x.AD == txtOgrenciAd.Text & x.SOYAD == txtOgrenciSoyad.Text).ToList();
        }

        private void txtOgrenciAd_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtOgrenciAd.Text;
            var degerler = from item in db.TBL_OGRENCI
                where item.AD.Contains(aranan)
                select item;
            dataGridView1.DataSource = degerler.ToList();
        }
    }
}