using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Registro_Asistencia
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }


        private void btnEstudiantes_Click(object sender, EventArgs e)
        {
            FrmEstudiantes estudiantes = new FrmEstudiantes();
            estudiantes.Show();
        }

        private void btnDocentes_Click(object sender, EventArgs e)
        {
            FrmDocentes docentes = new FrmDocentes();
            docentes.Show();
        }

        private void btnCursos_Click(object sender, EventArgs e)
        {
            FrmCursos cursos = new FrmCursos();
            cursos.Show();
        }

        private void btnAsistencias_Click(object sender, EventArgs e)
        {
            FrmAsistencias asistencias = new FrmAsistencias();
            asistencias.Show();

        }
    }
}
