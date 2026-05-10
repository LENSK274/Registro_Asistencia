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
using Registro_Asistencia.Conexion;

namespace Registro_Asistencia
{
    public partial class FrmEstudiantes : Form
    {
        public FrmEstudiantes()
        {
            InitializeComponent();
            MostrarEstudiantes();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "INSERT INTO Estudiantes(Nombre, Apellido, Email, Carrera) VALUES(@Nombre, @Apellido, @Email, @Carrera)";
                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                comando.Parameters.AddWithValue("@Email", txtEmail.Text);
                comando.Parameters.AddWithValue("@Carrera", txtCarrera.Text);
                comando.ExecuteNonQuery();
                MessageBox.Show("Estudiante guardado correctamente");

                MostrarEstudiantes();

                txtNombre.Clear();
                txtApellido.Clear();
                txtEmail.Clear();
                txtCarrera.Clear();

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);

                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
            }
        }

        public void MostrarEstudiantes()
        {
            try
            {
                ConexionDB.conectar.Open();
                string consulta = "SELECT * FROM Estudiantes";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, ConexionDB.conectar);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvEstudiantes.DataSource = tabla;
                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

      
        private void dgvEstudiantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombre.Text = dgvEstudiantes.CurrentRow.Cells[1].Value.ToString();
            txtApellido.Text = dgvEstudiantes.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text = dgvEstudiantes.CurrentRow.Cells[3].Value.ToString();
            txtCarrera.Text = dgvEstudiantes.CurrentRow.Cells[4].Value.ToString();
        }


        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEstudiantes.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un estudiante");
                    return;
                }
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "UPDATE Estudiantes SET Nombre=@Nombre, Apellido=@Apellido, Email=@Email, Carrera=@Carrera WHERE EstudianteID=@ID";
                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);
                int id = Convert.ToInt32(dgvEstudiantes.CurrentRow.Cells[0].Value);
                comando.Parameters.AddWithValue("@ID", id);
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                comando.Parameters.AddWithValue("@Email", txtEmail.Text);
                comando.Parameters.AddWithValue("@Carrera", txtCarrera.Text);
                comando.ExecuteNonQuery();
                MessageBox.Show("Estudiante actualizado correctamente");
                MostrarEstudiantes();
                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEstudiantes.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un estudiante");
                    return;
                }
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "DELETE FROM Estudiantes WHERE EstudianteID=@ID";
                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);
                int id = Convert.ToInt32(dgvEstudiantes.CurrentRow.Cells[0].Value);
                comando.Parameters.AddWithValue("@ID", id);
                comando.ExecuteNonQuery();
                MessageBox.Show("Estudiante eliminado correctamente");
                MostrarEstudiantes();
                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            txtCarrera.Clear();

            txtNombre.Focus();
        }

      
    }
    
    
}
