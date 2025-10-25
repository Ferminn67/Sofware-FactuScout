using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_FactuScout
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Validar que los TextBox no estén vacíos
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Por favor, llena todos los campos antes de agregar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Agregar una nueva fila al DataGridView
            dataGridView1.Rows.Add(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text,
                textBox4.Text,
                textBox5.Text,
                textBox6.Text
            );

            // Limpiar los TextBox después de agregar los datos
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            // Colocar el foco en el primer TextBox
            textBox7.Focus();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Validar que el campo de búsqueda no esté vacío
            if (string.IsNullOrWhiteSpace(textBox7.Text))
            {
                MessageBox.Show("Por favor, ingresa un ID para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el ID a eliminar
            string idEliminar = textBox7.Text;

            // Variable para indicar si se encontró el registro
            bool eliminado = false;

            // Recorrer las filas del DataGridView
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                // Verificar si el valor de la columna "Id" coincide con el ID a eliminar
                if (fila.Cells["Id"].Value?.ToString() == idEliminar)
                {
                    // Eliminar la fila del DataGridView
                    dataGridView1.Rows.Remove(fila);

                    eliminado = true;
                    MessageBox.Show("El registro ha sido eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break; // Salir del bucle después de eliminar
                }
            }

            // Si no se encontró el ID
            if (!eliminado)
            {
                MessageBox.Show("No se encontró un registro con el ID ingresado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Limpiar el campo de búsqueda
            textBox7.Clear();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox7.Text))
            {
                MessageBox.Show("Por favor, ingresa un ID para buscar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el ID a buscar
            string idBuscado = textBox7.Text;

            // Variable para indicar si se encontró el registro
            bool encontrado = false;

            // Recorrer las filas del DataGridView
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                // Verificar si el valor de la columna "Id" coincide con el ID buscado
                if (fila.Cells["Id"].Value?.ToString() == idBuscado)
                {
                    // Mostrar los datos encontrados en los TextBox correspondientes
                    textBox1.Text = fila.Cells["Id"].Value?.ToString();
                    textBox2.Text = fila.Cells["Nombre"].Value?.ToString();
                    textBox3.Text = fila.Cells["Edad"].Value?.ToString();
                    textBox4.Text = fila.Cells["Telefono"].Value?.ToString();
                    textBox5.Text = fila.Cells["Provincia"].Value?.ToString();
                    textBox6.Text = fila.Cells["Fecha_Reclutamiento"].Value?.ToString();

                    encontrado = true;
                    break; // Salir del bucle al encontrar el registro
                }
            }

            // Si no se encontró el ID
            if (!encontrado)
            {
                MessageBox.Show("No se encontró un registro con el ID ingresado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Form formulario = new Form2();
            formulario.Show();
            Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {

          
        }

        private void button3_Click(object sender, EventArgs e)
        {

            Form formulario = new Form3();
            formulario.Show();
            Show();
        }
    }
}

