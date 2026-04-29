using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Formats.Asn1.AsnWriter;

namespace PRG
{
    public partial class vlajky : Form
    {
        List<string> vlajka = new List<string>();
        Random nahoda = new Random();

        int currentIndex = 0;
        int skore = 0;

        Dictionary<string, string> nazvy = new Dictionary<string, string>()
        {
            { "ba", "Bosna a Hercegovina" },
            { "bg", "Bulharsko" },
            { "br", "Brazílie" },
            { "bt", "Bhútán" },
            { "ca", "Kanada" },
            { "cz", "Česká republika" },
            { "de", "Německo" },
            { "ee", "Estonsko" },
            { "es", "Španělsko" },
            { "fi", "Finsko" },
            { "fr", "Francie" },
            { "gb", "Velká Británie" },
            { "gl", "Grónsko" },
            { "gr", "Řecko" },
            { "hu", "Maďarsko" },
            { "ch", "Švýcarsko" },
            { "ie", "Irsko" },
            { "is", "Island" },
            { "it", "Itálie" },
            { "jp", "Japonsko" },
            { "lr", "Libérie" },
            { "lv", "Lotyšsko" },
            { "no", "Norsko" },
            { "pl", "Polsko" },
            { "pt", "Portugalsko" },
            { "ru", "Rusko" },
            { "se", "Švédsko" },
            { "si", "Slovinsko" },
            { "sk", "Slovensko" },
            { "sy", "Sýrie" },
            { "td", "Čad" },
            { "tv", "Tuvalu" },
            { "tz", "Tanzanie" },
            { "us", "USA" },
            { "vn", "Vietnam" }
        };

        public vlajky()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            NactiVlajky();
            Zamichej();
            ZobrazVlajku();
        }

        void NactiVlajky()
        {
            string slozka = Path.Combine(Application.StartupPath, "Resources", "flags");

            if (Directory.Exists(slozka) == false)
            {
                MessageBox.Show("Složka neexistuje");
                return;
            }

            string[] soubory = Directory.GetFiles(slozka, "*.png");

            for (int i = 0; i < soubory.Length; i++)
            {
                vlajka.Add(soubory[i]);
            }
        }

        void Zamichej()
        {
            for (int i = 0; i < vlajka.Count; i++)
            {
                int r = nahoda.Next(vlajka.Count);

                string temp = vlajka[i];
                vlajka[i] = vlajka[r];
                vlajka[r] = temp;
            }
        }

        void ZobrazVlajku()
        {
            if (currentIndex >= vlajka.Count)
            {
                MessageBox.Show("Konec! Skóre: " + skore);
                return;
            }

            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
            }

            pictureBox1.Image = Image.FromFile(vlajka[currentIndex]);

            string kod = Path.GetFileNameWithoutExtension(vlajka[currentIndex]);

            string spravna = kod;
            if (nazvy.ContainsKey(kod))
            {
                spravna = nazvy[kod];
            }

            List<string> odpovedi = new List<string>();
            odpovedi.Add(spravna);

            while (odpovedi.Count < 4)
            {
                int r = nahoda.Next(vlajka.Count);
                string jinyKod = Path.GetFileNameWithoutExtension(vlajka[r]);

                if (nazvy.ContainsKey(jinyKod))
                {
                    string jmeno = nazvy[jinyKod];

                    if (odpovedi.Contains(jmeno) == false)
                    {
                        odpovedi.Add(jmeno);
                    }
                }
            }

            
            for (int i = 0; i < odpovedi.Count; i++)
            {
                int r = nahoda.Next(odpovedi.Count);

                string temp = odpovedi[i];
                odpovedi[i] = odpovedi[r];
                odpovedi[r] = temp;
            }

            button2.Text = odpovedi[0];
            button3.Text = odpovedi[1];
            button4.Text = odpovedi[2];
            button5.Text = odpovedi[3];

            button2.BackColor = SystemColors.Control;
            button3.BackColor = SystemColors.Control;
            button4.BackColor = SystemColors.Control;
            button5.BackColor = SystemColors.Control;

            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;

            label1.Text = "Skóre: " + skore + " / " + vlajka.Count;
            this.Text = "Vlajky | Otázka: " + (currentIndex + 1);
        }

        async void ZkontrolujOdpoved(Button btn)
        {
            string kod = Path.GetFileNameWithoutExtension(vlajka[currentIndex]);

            string spravna = kod;
            if (nazvy.ContainsKey(kod))
            {
                spravna = nazvy[kod];
            }

            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;

            if (btn.Text == spravna)
            {
                btn.BackColor = Color.LightGreen;
                skore++;
            }
            else
            {
                btn.BackColor = Color.Salmon;

                if (button2.Text == spravna) button2.BackColor = Color.LightGreen;
                if (button3.Text == spravna) button3.BackColor = Color.LightGreen;
                if (button4.Text == spravna) button4.BackColor = Color.LightGreen;
                if (button5.Text == spravna) button5.BackColor = Color.LightGreen;
            }

            label1.Text = "Skóre: " + skore + " / " + vlajka.Count;

            await Task.Delay(1000);

            currentIndex++;
            ZobrazVlajku();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ZkontrolujOdpoved(button2);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ZkontrolujOdpoved(button3);
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            ZkontrolujOdpoved(button4);
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            ZkontrolujOdpoved(button5);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }
    }
}