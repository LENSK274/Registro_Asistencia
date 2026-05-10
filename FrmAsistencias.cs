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
    public partial class FrmAsistencias : Form
    {
        public FrmAsistencias()
        {
            InitializeComponent();
            MostrarEstudianteCurso();
            MostrarAsistencias();
            cbEstado.Items.Add("Presente");
            cbEstado.Items.Add("Ausente");
            cbEstado.Items.Add("Tarde");

        }

        public void MostrarEstudianteCurso()
        {
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "SELECT * FROM Asistencias";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, ConexionDB.conectar);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                cbEstudianteCurso.DataSource = tabla;
                cbEstudianteCurso.DisplayMember = "Detalle";
                cbEstudianteCurso.ValueMember = "EstudianteCursoID";
                dgvAsistencias.DataSource = tabla;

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


        public void MostrarAsistencias()
        {
            try
            {
                if (ConexionDB.conectar.State == ConnectionState.Open)
                {
                    ConexionDB.conectar.Close();
                }
                ConexionDB.conectar.Open();
                string consulta = "SELECT * FROM Asistencias";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, ConexionDB.conectar);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvAsistencias.DataSource = tabla;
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

                string consulta = @"INSERT INTO Asistencias(EstudianteCursoID, Fecha, HoraEntrada, HoraSalida, Estado) VALUES (@EC, @Fecha, @Entrada, @Salida, @Estado)";

                SqlCommand cmd = new SqlCommand(consulta, ConexionDB.conectar);

                cmd.Parameters.AddWithValue("@EC", cbEstudianteCurso.SelectedValue);
                cmd.Parameters.AddWithValue("@Fecha", dtpFecha.Value.Date);
                cmd.Parameters.AddWithValue("@Entrada", dtpEntrada.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@Salida", dtpSalida.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@Estado", cbEstado.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Asistencia registrada");
                MostrarAsistencias();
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

        private void dgvAsistencias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            cbEstado.Text = dgvAsistencias.CurrentRow.Cells[6].Value.ToString();
            cbEstudianteCurso.Text = dgvAsistencias.CurrentRow.Cells[1].Value.ToString();
            dtpFecha.Value = Convert.ToDateTime(dgvAsistencias.CurrentRow.Cells[3].Value);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
           
            try
            {
                ConexionDB.conectar.Open();

                string consulta = @"UPDATE Asistencias SET EstudianteCursoID=@EC Fecha=@Fecha, HoraEntrada=@Entrada, HoraSalida=@Salida,Estado=@EstadoWHERE AsistenciaID=@ID";

                SqlCommand cmd = new SqlCommand(consulta, ConexionDB.conectar);

                int id = Convert.ToInt32(dgvAsistencias.CurrentRow.Cells[0].Value);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@EC", cbEstudianteCurso.SelectedValue);
                cmd.Parameters.AddWithValue("@Fecha", dtpFecha.Value.Date);
                cmd.Parameters.AddWithValue("@Entrada", dtpEntrada.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@Salida", dtpSalida.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@Estado", cbEstado.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Asistencia actualizada");

                MostrarAsistencias();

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

                string consulta = "DELETE FROM Asistencias WHERE AsistenciaID=@ID";

                SqlCommand cmd = new SqlCommand(consulta, ConexionDB.conectar);

                int id = Convert.ToInt32(dgvAsistencias.CurrentRow.Cells[0].Value);

                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Asistencia eliminada");

                MostrarAsistencias();

                ConexionDB.conectar.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cbEstudianteCurso.SelectedIndex = -1;
            cbEstado.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
        }

       
    }
    
    
    
}
