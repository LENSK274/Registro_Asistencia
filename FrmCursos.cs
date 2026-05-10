using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Registro_Asistencia.Conexion;

namespace Registro_Asistencia
{
    public partial class FrmCursos : Form
    {
        public FrmCursos()
        {
            InitializeComponent();

            CargarDocentes();
            MostrarCursos();

        }


        public void CargarDocentes()
        {
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                    ConexionDB.conectar.Close();

                ConexionDB.conectar.Open();

                string consulta = "SELECT DocenteID, Nombre FROM Docentes";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, ConexionDB.conectar);

                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);

                cbDocentes.DataSource = tabla;
                cbDocentes.DisplayMember = "Nombre";
                cbDocentes.ValueMember = "DocenteID";

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }



        public void MostrarCursos()
        {
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                    ConexionDB.conectar.Close();

                ConexionDB.conectar.Open();

                string consulta = @"SELECT c.CursoID, c.NombreCurso, c.Codigo, d.Nombre AS Docente FROM Cursos c INNER JOIN Docentes d ON c.DocenteID = d.DocenteID";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, ConexionDB.conectar);

                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);

                dgvCursos.DataSource = tabla;

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
           
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                    ConexionDB.conectar.Close();

                ConexionDB.conectar.Open();

                string consulta = "INSERT INTO Cursos(NombreCurso, Codigo, DocenteID) VALUES(@Nombre, @Codigo, @DocenteID)";

                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);

                comando.Parameters.AddWithValue("@Nombre", txtNombreCurso.Text);
                comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
                comando.Parameters.AddWithValue("@DocenteID", cbDocentes.SelectedValue);

                comando.ExecuteNonQuery();

                MessageBox.Show("Curso guardado correctamente");

                MostrarCursos();

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvCursos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombreCurso.Text = dgvCursos.CurrentRow.Cells[1].Value.ToString();
            txtCodigo.Text = dgvCursos.CurrentRow.Cells[2].Value.ToString();
            cbDocentes.Text = dgvCursos.CurrentRow.Cells[3].Value.ToString();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
           
            try
            {
                ConexionDB.conectar.Open();

                string consulta = "UPDATE Cursos SET NombreCurso=@Nombre, Codigo=@Codigo, DocenteID=@DocenteID WHERE CursoID=@ID";

                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);

                int id = Convert.ToInt32(dgvCursos.CurrentRow.Cells[0].Value);

                comando.Parameters.AddWithValue("@ID", id);
                comando.Parameters.AddWithValue("@Nombre", txtNombreCurso.Text);
                comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
                comando.Parameters.AddWithValue("@DocenteID", cbDocentes.SelectedValue);

                comando.ExecuteNonQuery();

                MessageBox.Show("Curso actualizado");

                MostrarCursos();

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
          
            try
            {
                ConexionDB.conectar.Open();

                string consulta = "DELETE FROM Cursos WHERE CursoID=@ID";

                SqlCommand comando = new SqlCommand(consulta, ConexionDB.conectar);

                int id = Convert.ToInt32(dgvCursos.CurrentRow.Cells[0].Value);

                comando.Parameters.AddWithValue("@ID", id);

                comando.ExecuteNonQuery();

                MessageBox.Show("Curso eliminado");

                MostrarCursos();

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombreCurso.Clear();
            txtCodigo.Clear();
            cbDocentes.SelectedIndex = -1;
        }
    }
    
    
    
}




       