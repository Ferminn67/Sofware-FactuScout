namespace Software_FactuScout
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = textBox1.Text;
            string contraseña = textBox2.Text;

            if (usuario == "Nicolas" && contraseña == "12345")
            {
                MessageBox.Show("Inicio de sesión exitoso");
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }

            Form formulario = new Form2();
            formulario.Show();
            Show();

            
        }
    }
}
