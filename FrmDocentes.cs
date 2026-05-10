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
    public partial class FrmDocentes : Form
    {
        public FrmDocentes()
        {
            InitializeComponent();
            MostrarDocentes();
        }

        public void MostrarDocentes()
        {
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "SELECT * FROM Docentes";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, ConexionDB.conectar);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvDocentes.DataSource = tabla;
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
           
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "INSERT INTO Docentes(Nombre, Email, Telefono, Departamento) VALUES(@Nombre, @Email, @Telefono, @Departamento)";
                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@Email", txtEmail.Text);
                comando.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                comando.Parameters.AddWithValue("@Departamento", txtDepartamento.Text);
                comando.ExecuteNonQuery();
                MessageBox.Show("Docente guardado correctamente");

                MostrarDocentes();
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

        private void dgvDocentes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombre.Text = dgvDocentes.CurrentRow.Cells[1].Value.ToString();
            txtEmail.Text = dgvDocentes.CurrentRow.Cells[2].Value.ToString();
            txtTelefono.Text = dgvDocentes.CurrentRow.Cells[3].Value.ToString();
            txtDepartamento.Text = dgvDocentes.CurrentRow.Cells[4].Value.ToString();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "UPDATE Docentes SET Nombre=@Nombre, Email=@Email, Telefono=@Telefono, Departamento=@Departamento WHERE DocenteID=@ID";
                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);
                int id = Convert.ToInt32(dgvDocentes.CurrentRow.Cells[0].Value);
                comando.Parameters.AddWithValue("@ID", id);
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@Email", txtEmail.Text);
                comando.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                comando.Parameters.AddWithValue("@Departamento", txtDepartamento.Text);

                comando.ExecuteNonQuery();

                MessageBox.Show("Docente actualizado correctamente");
                MostrarDocentes();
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
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "DELETE FROM Docentes WHERE DocenteID=@ID";
                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);
                int id = Convert.ToInt32(dgvDocentes.CurrentRow.Cells[0].Value);
                comando.Parameters.AddWithValue("@ID", id);
                comando.ExecuteNonQuery();
                MessageBox.Show("Docente eliminado correctamente");
                MostrarDocentes();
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
            txtEmail.Clear();
            txtTelefono.Clear();
            txtDepartamento.Clear();
            txtNombre.Focus();
        }
    }
    
    
    
}
