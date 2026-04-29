using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRG
{
    public partial class staty : Form
    {
        List<string> hranice = new List<string>();
        Random nahoda = new Random();

        int currentIndex = 0;
        int skore = 0;

        Dictionary<string, string> nazvy = new Dictionary<string, string>()
        {
            { "al", "Albánie" },
            { "az", "Ázerbájdžán" },
            { "be", "Belgie" },
            { "cz", "Česká republika" },
            { "de", "Německo" },
            { "dk", "Dánsko" },
            { "fr", "Francie" },
            { "gb", "Velká Británie" },
            { "gr", "Řecko" },
            { "hu", "Maďarsko" },
            { "ch", "Švýcarsko" },
            { "ie", "Irsko" },
            { "is", "Island" },
            { "it", "Itálie" },
            { "li", "Lichtenštejnsko" },
            { "mk", "Severní Makedonie" },
            { "pl", "Polsko" },
            { "ua", "Ukrajina" },
            { "va", "Vatikán" }
        };

        public staty()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            NactiObrazky();
            ZamichejHranice();
            ZobrazHranici();
        }

        void NactiObrazky()
        {
            string slozka = Path.Combine(Application.StartupPath, "Resources", "states");

            if (Directory.Exists(slozka) == false)
            {
                MessageBox.Show("Složka s obrázky neexistuje.");
                return;
            }

            string[] soubory = Directory.GetFiles(slozka, "*.png");

            for (int i = 0; i < soubory.Length; i++)
            {
                hranice.Add(soubory[i]);
            }
        }

        void ZamichejHranice()
        {
            for (int i = 0; i < hranice.Count; i++)
            {
                int nahodneCislo = nahoda.Next(0, hranice.Count);

                string pomocna = hranice[i];
                hranice[i] = hranice[nahodneCislo];
                hranice[nahodneCislo] = pomocna;
            }
        }

        void ZobrazHranici()
        {
            if (currentIndex >= hranice.Count)
            {
                MessageBox.Show("Konec hry. Tvoje skóre je: " + skore + " / " + hranice.Count);
                return;
            }

            Image staryObrazek = pictureBox1.Image;
            pictureBox1.Image = null;

            if (staryObrazek != null)
            {
                staryObrazek.Dispose();
            }

            pictureBox1.Image = Image.FromFile(hranice[currentIndex]);

            string kod = Path.GetFileNameWithoutExtension(hranice[currentIndex]);

            string spravnaOdpoved = kod;

            if (nazvy.ContainsKey(kod))
            {
                spravnaOdpoved = nazvy[kod];
            }

            List<string> odpovedi = new List<string>();
            odpovedi.Add(spravnaOdpoved);

            while (odpovedi.Count < 4)
            {
                int cislo = nahoda.Next(0, hranice.Count);

                string jinaHranice = hranice[cislo];
                string jinyKod = Path.GetFileNameWithoutExtension(jinaHranice);

                if (nazvy.ContainsKey(jinyKod))
                {
                    string jmenoStatu = nazvy[jinyKod];

                    if (odpovedi.Contains(jmenoStatu) == false)
                    {
                        odpovedi.Add(jmenoStatu);
                    }
                }
            }

            ZamichejOdpovedi(odpovedi);

            button1.Text = odpovedi[0];
            button2.Text = odpovedi[1];
            button3.Text = odpovedi[2];
            button4.Text = odpovedi[3];

            button1.BackColor = SystemColors.Control;
            button2.BackColor = SystemColors.Control;
            button3.BackColor = SystemColors.Control;
            button4.BackColor = SystemColors.Control;

            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;

            label1.Text = "Skóre: " + skore + " / " + hranice.Count;

            this.Text = "Hranice | Otázka: " + (currentIndex + 1) + " / " + hranice.Count;
        }

        void ZamichejOdpovedi(List<string> odpovedi)
        {
            for (int i = 0; i < odpovedi.Count; i++)
            {
                int cislo = nahoda.Next(0, odpovedi.Count);

                string pomocna = odpovedi[i];
                odpovedi[i] = odpovedi[cislo];
                odpovedi[cislo] = pomocna;
            }
        }

        async void Odpoved(Button tlacitko)
        {
            string kod = Path.GetFileNameWithoutExtension(hranice[currentIndex]);

            string spravnaOdpoved = kod;

            if (nazvy.ContainsKey(kod))
            {
                spravnaOdpoved = nazvy[kod];
            }

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;

            if (tlacitko.Text == spravnaOdpoved)
            {
                tlacitko.BackColor = Color.LightGreen;
                skore = skore + 1;
            }
            else
            {
                tlacitko.BackColor = Color.Salmon;

                if (button1.Text == spravnaOdpoved)
                {
                    button1.BackColor = Color.LightGreen;
                }

                if (button2.Text == spravnaOdpoved)
                {
                    button2.BackColor = Color.LightGreen;
                }

                if (button3.Text == spravnaOdpoved)
                {
                    button3.BackColor = Color.LightGreen;
                }

                if (button4.Text == spravnaOdpoved)
                {
                    button4.BackColor = Color.LightGreen;
                }
            }

            label1.Text = "Skóre: " + skore + " / " + hranice.Count;

            await Task.Delay(1000);

            currentIndex = currentIndex + 1;
            ZobrazHranici();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Odpoved(button1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Odpoved(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Odpoved(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Odpoved(button4);
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }
    }
}