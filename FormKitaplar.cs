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
namespace KutuphaneYonetimSistemi
{
    public partial class FormKitaplar : Form
    {   
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\;Initial Catalog=DbYTAKutuphane;Integrated Security=True");
        public FormKitaplar()
        {
            InitializeComponent();
        }
     
        private void buttonKitapEkle_Click(object sender, EventArgs e)
        {

            try
            {
                baglanti.Open();
                SqlCommand sqlCommand = new SqlCommand("INSERT INTO TableKitaplar(KitapAdi,YazarAdi,YazarSoyadi,ISBN,Durum,KitapTurKodu) VALUES (@P1,@P2,@P3,@P4,@P6)", baglanti);
                sqlCommand.Parameters.AddWithValue("@P1", textBoxKitapAdi.Text);
                sqlCommand.Parameters.AddWithValue("@P2", textBoxYazarAdi.Text);
                sqlCommand.Parameters.AddWithValue("@P3", textBoxYazarSoyad.Text);
                sqlCommand.Parameters.AddWithValue("@P4", textBoxISBN.Text);
                sqlCommand.Parameters.AddWithValue("@P5", "True");
                sqlCommand.Parameters.AddWithValue("@P6", textBoxKitapTurKodu.Text);
               
                sqlCommand.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("KİTAP EKLENİRKEN HATA OLUŞTU.LÜTFEN VERİTABANINI KONTROL EDİNİZ!!");
            }
            finally
            {
                baglanti.Close();
            }
            verileriGoster();
        }

        private void verileriGoster()
        {
            try
            {
                string q = "SELECT * FROM TableKitaplar";
                SqlDataAdapter da = new SqlDataAdapter(q, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    dataGridViewKitaplar.DataSource = dt;
                }
            }
            catch
            {
                MessageBox.Show("KİTAP GÜNCELLENİRKEN HATA OLUŞTU!!!");
            }
           
        }

        private void FormKitaplar_Load(object sender, EventArgs e)
        {
            verileriGoster();
        }

        private void dataGridViewKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            labelGecikmeBedeli.Text = "0";
            int secilenSatir = dataGridViewKitaplar.SelectedCells[0].RowIndex;
            labelID.Text = dataGridViewKitaplar.Rows[secilenSatir].Cells[0].Value.ToString();
            textBoxKitapAdi.Text = dataGridViewKitaplar.Rows[secilenSatir].Cells[1].Value.ToString();
            textBoxYazarAdi.Text = dataGridViewKitaplar.Rows[secilenSatir].Cells[2].Value.ToString();
            textBoxYazarSoyad.Text = dataGridViewKitaplar.Rows[secilenSatir].Cells[3].Value.ToString();
            textBoxISBN.Text = dataGridViewKitaplar.Rows[secilenSatir].Cells[4].Value.ToString();
            textBoxKitapTurKodu.Text = dataGridViewKitaplar.Rows[secilenSatir].Cells[8].Value.ToString();

            textBoxOduncAlan.Text = dataGridViewKitaplar.Rows[secilenSatir].Cells[6].Value.ToString();
            if (dataGridViewKitaplar.Rows[secilenSatir].Cells[7].Value != DBNull.Value)
            {
                dateTimePickerOduncAlmaTarihi.Value = (DateTime)dataGridViewKitaplar.Rows[secilenSatir].Cells[7].Value;
            }
        }

        private void buttonKitapBilgiGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand sqlCommand = new SqlCommand("UPDATE TableKitaplar SET KitapAdi=@P1,YazarAdi=@P2,YazarSoyad=@P3,ISBN=@P4,KitapTurKodu=@P5 WHERE KitapID=@P6", baglanti);
                sqlCommand.Parameters.AddWithValue("@P1", textBoxKitapAdi.Text);
                sqlCommand.Parameters.AddWithValue("@P2", textBoxYazarAdi.Text);
                sqlCommand.Parameters.AddWithValue("@P3", textBoxYazarSoyad.Text);
                sqlCommand.Parameters.AddWithValue("@P4", textBoxISBN.Text);
                sqlCommand.Parameters.AddWithValue("@P5", textBoxKitapTurKodu.Text);
                sqlCommand.Parameters.AddWithValue("@P6", labelID.Text);

                sqlCommand.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("KİTAP GÜNCELLENİRKEN HATA OLUŞTU.LÜTFEN VERİTABANINI KONTROL EDİNİZ!!");
            }
            finally
            {
                baglanti.Close();
            }
            verileriGoster();
        }

        private void buttonKitapOduncVer_Click(object sender, EventArgs e)
        {
            if (labelID.Text != "-")
            {
                try
                {
                    baglanti.Open();
                    SqlCommand sqlCommand = new SqlCommand("UPDATE TableKitaplar SET OduncAlan=@P1,OduncAlmaTarihi=@P2,Durum=@P3,ID=@P4", baglanti);
                    sqlCommand.Parameters.AddWithValue("@P1", textBoxOduncAlan.Text);
                    sqlCommand.Parameters.Add("@P2", SqlDbType.Date).Value = dateTimePickerOduncAlmaTarihi.Value.Date;
                    sqlCommand.Parameters.AddWithValue("@P3", "False");
                    sqlCommand.Parameters.AddWithValue("@P4", labelID.Text);
                    sqlCommand.ExecuteNonQuery();
                }
                catch
                {
                    MessageBox.Show("KİTAP ÖDÜNÇ ALMA SIRASINDA HATA OLUŞTU.LÜTFEN VERİTABANINI KONTROL EDİNİZ!!");
                }
                finally
                {
                    baglanti.Close();
                }
                verileriGoster();
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir kitap seçiniz!!");
            }
        }

        private void buttonGecikmeBedeliHesapla_Click(object sender, EventArgs e)
        {
            if (labelID.Text != "-")
            {
                DateTime bugununTarihi = DateTime.Now;
                int gunFarki =(int) (bugununTarihi - dateTimePickerOduncAlmaTarihi.Value.Date).TotalDays;
                if (gunFarki > 10)
                {
                    int gecikmeBedeli = (gunFarki - 10) * 1;
                }
                labelGecikmeBedeli.Text = labelGecikmeBedeli.Text.ToString();

            }
        }

        private void buttonKitabiIadeEt_Click(object sender, EventArgs e)
        {
            if (labelID.Text != "-")
            {
                try
                {
                    baglanti.Open();
                    SqlCommand sqlCommand = new SqlCommand("UPDATE TableKitaplar SET OduncAlan=@P1,OduncAlmaTarihi=@P2,Durum=@P3,ID=@P4", baglanti);
                    sqlCommand.Parameters.AddWithValue("@P1", "");
                    sqlCommand.Parameters.Add("@P2", SqlDbType.Date).Value = DBNull.Value;
                    sqlCommand.Parameters.AddWithValue("@P3", "True");
                    sqlCommand.Parameters.AddWithValue("@P4", labelID.Text);
                    sqlCommand.ExecuteNonQuery();
                }
                catch
                {
                    MessageBox.Show("KİTAP İADE ETME SIRASINDA HATA OLUŞTU.LÜTFEN VERİTABANINI KONTROL EDİNİZ!!");
                }
                finally
                {
                    baglanti.Close();
                }
                verileriGoster();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            metinKutulariniTemizle();
        }

        public void metinKutulariniTemizle()
        {
            labelID.Text = "-";
            textBoxKitapAdi.Text = "";
            textBoxYazarAdi.Text = "";
            textBoxYazarSoyad.Text = "";
            textBoxISBN.Text = "";
            textBoxKitapTurKodu.Text = "";
            textBoxOduncAlan.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            aramaSonuclariniGoster();
        }
        private void aramaSonuclariniGoster()
        {
            try
            {
                string q = "Select * FROM TableKitaplar WHERE KitapAdi LIKE '" + textBoxKitapAdi.Text
                                                                               + "%'AND YazarAdi LIKE '" + textBoxYazarAdi.Text + "%' "
                                                                                + " AND YazarSoyadi LIKE '" + textBoxYazarSoyad.Text + "%' "
                                                                                + " AND ISBN LIKE '" + textBoxISBN.Text + "%' "
                                                                                + " AND KitapTurKodu LIKE '" + textBoxKitapTurKodu.Text + "%' "
                                                                                + " AND OduncAlan LIKE '" + textBoxOduncAlan.Text + "%' ";
                SqlDataAdapter da = new SqlDataAdapter(q, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    dataGridViewKitaplar.DataSource = dt;
                }
            }
            catch
            {
                MessageBox.Show("KİTAP GÜNCELLENİRKEN HATA OLUŞTU!!!");
            }

        }

        private void buttonTumKitaplariGoster_Click(object sender, EventArgs e)
        {
            verileriGoster();
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            if (labelID.Text == "-" || labelID.Text == "")
            {
                MessageBox.Show("LÜTFEN LİSTEDEN SİLİNECEK KİTABI SEÇİNİZ!!");
            }
            else
            { 
            try
            {
                baglanti.Open(); //DELETE FROM TableKitaplar WHERE ID=1004            
                SqlCommand sqlCommand = new SqlCommand("DELETE FROM TableKitaplar WHERE ID= @P1",baglanti);
                sqlCommand.Parameters.AddWithValue("@P6", labelID.Text);

                sqlCommand.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("KİTAP SİLİNİRKEN HATA OLUŞTU.LÜTFEN VERİTABANINI KONTROL EDİNİZ!!");
            }
            finally
            {
                baglanti.Close();
            }
            verileriGoster();
            metinKutulariniTemizle();
            }
        }

        private void FormKitaplar_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
