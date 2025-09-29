using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; //SQL CONNECTION NESNESI OLULTURABİLMEK İÇİN GEREKLİ REFERANS
namespace KutuphaneYonetimSistemi
{
    public partial class FormGiris : Form
    {
        FormKitaplar formKitaplar;
        public FormGiris()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\;Initial Catalog=DbYTAKutuphane;Integrated Security=True");
        private void buttonGiris_Click(object sender, EventArgs e)
        {
            string sifre="";
            try
            {
                baglanti.Open();
                SqlCommand Sqlkomut = new SqlCommand("SELECT Sifre FROM TableKutuphaneYoneticileri WHERE KullaniciAdi=@p1",baglanti);
                Sqlkomut.Parameters.AddWithValue("@p1",textBoxKullaniciAdi.Text);
                SqlDataReader sqlDataReader = Sqlkomut.ExecuteReader();
               
                while (sqlDataReader.Read())
                {
                    sifre = sqlDataReader[0].ToString();
                }
                //label3.Text = sifre;
                if (sifre == textBoxSifre.Text)
                {
                    label3.Text = "Şifre doğru!!!";
                    formKitaplar = new FormKitaplar();
                    this.Hide();
                    formKitaplar.Show();
                }
                else
                {
                    MessageBox.Show("Kullanıcı Adı veya Şifre Hatalı !!");
                    textBoxKullaniciAdi.Text = "";
                    textBoxSifre.Text = "";
                }
            }
            catch(Exception)
            {
                MessageBox.Show("Bağlantı Hatası !!");
            }
            finally
            {
                baglanti.Close();
            }

        }
    }
}
