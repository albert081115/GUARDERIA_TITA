using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUARDERIA_TITA
{
    public partial class UC_Inicio : UserControl
    {
        public UC_Inicio()
        {
            InitializeComponent();

            // 1. Cargamos los datos de las gráficas
            ActualizarGraficaNinos();
            ActualizarGraficaPagos();
            CargarCumpleanios();

            // 2. Redondeamos TODAS las tarjetas del Dashboard
            // El número 30 es el radio, puedes subirlo a 40 si quieres que se vean más curvas
            RedondearPanel(pnlCardCumple, 30);
            RedondearPanel(pnlCardNinos, 30);
            RedondearPanel(pnlCardPagos, 30);
            RedondearPanel(pnlCardCumple, 30);
        }

        // --- FUNCIÓN PARA LA GRÁFICA DE BARRAS (NIÑOS) ---
        public void ActualizarGraficaNinos()
        {
            try
            {
                using (var conexion = ConexionBD.GetConexion())
                {
                    // Contador del número grande
                    string sqlTotal = "SELECT COUNT(*) FROM Ninos";
                    using (var cmdTotal = new SQLiteCommand(sqlTotal, conexion))
                    {
                        int total = Convert.ToInt32(cmdTotal.ExecuteScalar());
                        lblTotalNinos.Text = total.ToString();
                    }

                    // Gráfica de Barras
                    string sql = "SELECT sala, COUNT(*) as Total FROM Ninos GROUP BY sala";
                    using (var cmd = new SQLiteCommand(sql, conexion))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            chartSalas.Series[0].Points.Clear();
                            chartSalas.Titles.Clear();
                            chartSalas.Titles.Add("Distribución por Salas");

                            while (reader.Read())
                            {
                                string nombreSala = reader["sala"].ToString();
                                int cantidad = Convert.ToInt32(reader["Total"]);
                                chartSalas.Series[0].Points.AddXY(nombreSala, cantidad);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error Ninos: " + ex.Message); }
        }

        // --- FUNCIÓN PARA LA GRÁFICA DE PASTEL (PAGOS) ---
        public void ActualizarGraficaPagos()
        {
            try
            {
                using (var conexion = ConexionBD.GetConexion())
                {
                    // Nota: Usamos 'estatus_pago' en minúsculas como en la nueva base
                    string sql = "SELECT estatus_pago, COUNT(*) as Total FROM Ninos GROUP BY estatus_pago";
                    using (var cmd = new SQLiteCommand(sql, conexion))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            chartPagos.Series[0].Points.Clear();
                            chartPagos.Titles.Clear();
                            chartPagos.Titles.Add("Estado de Pagos");

                            while (reader.Read())
                            {
                                // Aquí también en minúsculas
                                string estatus = reader["estatus_pago"].ToString();
                                int cantidad = Convert.ToInt32(reader["Total"]);
                                chartPagos.Series[0].Points.AddXY(estatus, cantidad);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error Pagos: " + ex.Message); }
        }

        // --- FUNCIONES PARA EL DISEÑO REDONDEADO ---
        private void RedondearPanel(Panel pnl, int radio)
        {
            if (pnl != null)
            {
                IntPtr ptr = CreateRoundRectRgn(0, 0, pnl.Width, pnl.Height, radio, radio);
                pnl.Region = System.Drawing.Region.FromHrgn(ptr);
            }
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        public void CargarCumpleanios()
        {
            try
            {
                using (var conexion = ConexionBD.GetConexion())
                {
                    // Buscamos niños que cumplen años en el mes actual
                    // strftime('%m', ...) saca el mes de la fecha
                    string mesActual = DateTime.Now.ToString("mm");
                    // Cambia el SQL de los cumpleaños a este:
                    string sql = "SELECT nombre, strftime('%d', fecha_nacimiento) || ' de ' || strftime('%m', fecha_nacimiento) as Dia FROM Ninos WHERE strftime('%m', fecha_nacimiento) = strftime('%m', 'now') ORDER BY strftime('%d', fecha_nacimiento) ASC";

                    using (var cmd = new SQLiteCommand(sql, conexion))
                    {
                        DataTable dt = new DataTable();
                        using (var adapter = new SQLiteDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                            dgvCumples.DataSource = dt;
                        }
                    }

                    // Ajuste estético para que no se vean bordes de tabla
                    dgvCumples.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    // --- DISEÑO ESTILO LISTA MINIMALISTA ---
                    dgvCumples.BackgroundColor = Color.White;
                    dgvCumples.BorderStyle = BorderStyle.None;
                    dgvCumples.CellBorderStyle = DataGridViewCellBorderStyle.None;
                    dgvCumples.RowHeadersVisible = false; // Quita la flechita de la izquierda
                    dgvCumples.ColumnHeadersVisible = false; // Quita el encabezado gris de arriba
                    dgvCumples.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvCumples.ReadOnly = true;
                    dgvCumples.AllowUserToAddRows = false;
                    dgvCumples.ScrollBars = ScrollBars.None;

                    // --- COLORES Y FUENTE ---
                    dgvCumples.DefaultCellStyle.BackColor = Color.White;
                    dgvCumples.DefaultCellStyle.ForeColor = Color.DimGray;
                    dgvCumples.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgvCumples.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 255);
                    dgvCumples.DefaultCellStyle.SelectionForeColor = Color.FromArgb(45, 45, 45);

                    // --- AJUSTE DE COLUMNAS ---
                    dgvCumples.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Nombre
                    dgvCumples.Columns[1].Width = 100; // Fecha
                    dgvCumples.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                    dgvCumples.RowTemplate.Height = 40; // Espaciado entre nombres
                }
            }
            catch (Exception ex) { Console.WriteLine("Error Cumples: " + ex.Message); }
        }

        private void dgvCumples_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}