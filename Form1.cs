using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ejercicio_clientes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        string cadena = "Server=localhost;Port=3306;Database=ejercicio_clientes;Uid=root;Pwd=*A123456789*;";


        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            try
            {
                using (var cn = new MySqlConnection(cadena))
                {
                    cn.Open();
                    MessageBox.Show("Conexión exitosa");
                } // se cierra al salir del using
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }
            try
            {
                using (var cn = new MySqlConnection(cadena))
                {
                    cn.Open();
                    var cmd = new MySqlCommand("INSERT INTO Clientes (nombre, correo) VALUES (@n, @c)", cn);
                    cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", txtCorreo.Text.Trim());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente insertado");
                    txtNombre.Clear();
                    txtCorreo.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var cn = new MySqlConnection(cadena))
                {
                    cn.Open();
                    var cmd = new MySqlCommand("SELECT correo FROM Clientes WHERE nombre=@n", cn);
                    cmd.Parameters.AddWithValue("@n", txtBuscar.Text.Trim());
                    object r = cmd.ExecuteScalar();
                    if (r != null)
                        txtCorreo.Text = r.ToString();
                    else
                    {
                        txtCorreo.Clear();
                        MessageBox.Show("Cliente no encontrado");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                MessageBox.Show("Escriba el nombre del cliente a eliminar");
                return;
            }

            DialogResult r = MessageBox.Show("¿Eliminar este cliente?", "Confirmar",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;

            try
            {
                using (var cn = new MySqlConnection(cadena))
                {
                    cn.Open();
                    var cmd = new MySqlCommand("DELETE FROM Clientes WHERE nombre=@n", cn);
                    cmd.Parameters.AddWithValue("@n", txtBuscar.Text.Trim());
                    int filas = cmd.ExecuteNonQuery();
                    MessageBox.Show(filas > 0 ? "Cliente eliminado" : "No se encontró el cliente");
                    if (filas > 0)
                    {
                        txtBuscar.Clear();
                        txtCorreo.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtCorreoBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

        }
    }
}
