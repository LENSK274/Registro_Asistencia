using Registro_Asistencia.Conexion;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Registro_Asistencia
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                ConexionDB.conectar.Open();

                string consulta = "SELECT * FROM Usuarios WHERE NombreUsuario=@usuario AND PasswordHash=@password";

                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);

                comando.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                comando.Parameters.AddWithValue("@password", txtPassword.Text);

                SqlDataReader lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    MessageBox.Show("Bienvenido al sistema");

                    FrmMenu menu = new FrmMenu();
                    menu.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

       