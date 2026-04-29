namespace PRG
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            var quiz = new staty();
            quiz.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

            MessageBox.Show(
            "Vítej v GEO QUIZU!\n\n" +
            "STÁTY - hádáš státy podle hranic.\n" +
            "VLAJKY - poznáváš státy podle vlajek.\n\n" +
            "Za správnou odpovìï získáš bod.",
            "Nápovìda",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            var quiz = new vlajky();
            quiz.Show();
            this.Hide();
        }
    }
}
