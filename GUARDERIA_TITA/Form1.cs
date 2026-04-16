using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUARDERIA_TITA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            ConexionBD.InicializarBaseDeDatos();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            // 1. Limpiamos cualquier otra pantalla que esté abierta en el panel
            this.pnlContenedorMaster.Controls.Clear();

            // 2. Creamos la pantalla de Inicio
            UC_Inicio pantallaInicio = new UC_Inicio();

            // 3. Hacemos que se estire para llenar todo el espacio blanco
            pantallaInicio.Dock = DockStyle.Fill;

            // 4. La agregamos al panel principal
            this.pnlContenedorMaster.Controls.Add(pantallaInicio);
            pantallaInicio.BringToFront();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
