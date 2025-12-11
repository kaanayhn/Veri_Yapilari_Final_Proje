using System;
using System.Threading;
using System.Windows.Forms;

namespace Veri_Yapilari_Final_Proje
{
    //243908065 KAAN AYHAN
    public partial class Form1 : System.Windows.Forms.Form
    {
        
        OncelikKuyrugu pq = new OncelikKuyrugu(5000);
        Random rnd = new Random();
        int siradakiProses = 1;
        bool sistemCalisiyor = false;
     
        ProsesIstek[] p1_dizi = new ProsesIstek[5000];
        int p1_sayac = 0;

        ProsesIstek[] p2_dizi = new ProsesIstek[5000];
        int p2_sayac = 0;

        ProsesIstek[] p3_dizi = new ProsesIstek[5000]; 
        int p3_sayac = 0;
            
        public Form1()
        {
            InitializeComponent();
        }
        public class ProsesIstek
        {
            public string ad;
            public int oncelik;

            public ProsesIstek(string a, int o)
            {
                ad = a;
                oncelik = o;
            }

            public override string ToString()
            {
                return ad + "-" + oncelik;
            }
        }
        public class OncelikKuyrugu
        {
            public ProsesIstek[] dizi;
            public int size;

            public OncelikKuyrugu(int kapasite)
            {
                dizi = new ProsesIstek[kapasite];
                size = 0;
            }

            public void Ekle(ProsesIstek p)
            {
                //sıralı
                if (size == dizi.Length)
                {
                    return;
                }

                int i = size - 1;

                while (i >= 0 && dizi[i].oncelik < p.oncelik)
                {
                    dizi[i + 1] = dizi[i];
                    i--;
                }

                dizi[i + 1] = p;
                size++;
            }
        }
        private void ProsesKuyruguYazdir()
        {
            txtProsesKuyrugu.Clear();

            for (int i = 0; i < pq.size; i++)
            {
                txtProsesKuyrugu.Text += pq.dizi[i].ToString() + " --> ";
            }
        }

        private void ProsesUret()
        {
            string ad;
            if (siradakiProses == 1)
            {
                ad = "P1";
            }
            else if (siradakiProses == 2)
            {
                ad = "P2";
            }
            else
            {
                ad = "P3";
            }
            int oncelik = rnd.Next(0, 6);
            ProsesIstek yeni = new ProsesIstek(ad, oncelik);
            pq.Ekle(yeni);
            siradakiProses++;
            if (siradakiProses > 3)
            {
                siradakiProses = 1;
            }
            this.Invoke(new Action(() =>
            {
                ProsesKuyruguYazdir();

                if (ad == "P1")
                {
                    p1_dizi[p1_sayac++] = yeni;
                    txtProses1.AppendText(yeni.ToString() + Environment.NewLine);
                }

                if (ad == "P2")
                {
                    p2_dizi[p2_sayac++] = yeni;
                    txtProses2.AppendText(yeni.ToString() + Environment.NewLine);
                }

                if (ad == "P3")
                {
                    p3_dizi[p3_sayac++] = yeni;
                    txtProses3.AppendText(yeni.ToString() + Environment.NewLine);
                }

            }));

        }
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            sistemCalisiyor = true;
            Thread t = new Thread(() =>
            {
                while (sistemCalisiyor)
                {
                    ProsesUret();
                    Thread.Sleep(500);
                }
            });

            t.IsBackground = true;
            t.Start();
        }
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            sistemCalisiyor = false;
        }
        private void btnBiteneler_Click(object sender, EventArgs e)
        {
            txtBitenProsesler.Clear();
            if (checkBoxProses1.Checked)
            {
                //txtBitenProsesler.AppendText("---P1---\n");
                //for (int i = pq.size - 1; i >= 0; i--)
                //{
                //    txtBitenProsesler.AppendText(p1_dizi[i].ToString() + Environment.NewLine);
                //}
                txtBitenProsesler.AppendText("\n");
                for (int i = 0; i < p1_sayac; i++)
                {
                    txtBitenProsesler.AppendText(p1_dizi[i].ToString() + Environment.NewLine);
                }
                txtBitenProsesler.AppendText("\n");
            }
            if (checkBoxProses2.Checked)
            {
                txtBitenProsesler.AppendText("---P2---\n");
                for (int i = 0; i < p2_sayac; i++)
                {
                    txtBitenProsesler.AppendText(p2_dizi[i].ToString() + Environment.NewLine);
                }
                txtBitenProsesler.AppendText("\n");
            }
            if (checkBoxProses3.Checked)
            {
                txtBitenProsesler.AppendText("---P3---\n");
                for (int i = 0; i < p3_sayac; i++)
                {
                    txtBitenProsesler.AppendText(p3_dizi[i].ToString() + Environment.NewLine);
                }
                txtBitenProsesler.AppendText("\n");
            }
        }
    }
}
