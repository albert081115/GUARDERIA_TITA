using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace GUARDERIA_TITA
{
    public class ConexionBD
    {
        private static string rutaBD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Guarderia.sqlite");
        private static string cadenaConexion = $"Data Source={rutaBD};Version=3;";

        public static void InicializarBaseDeDatos()
        {
            try
            {
                using (var conexion = new SQLiteConnection(cadenaConexion))
                {
                    conexion.Open();

                    // 1. TABLA NIÑOS
                    string sqlNinos = @"CREATE TABLE IF NOT EXISTS Ninos (
                                id_nino INTEGER PRIMARY KEY AUTOINCREMENT,
                                nombre TEXT NOT NULL,
                                apellido_p TEXT,
                                apellido_m TEXT,
                                edad INTEGER,
                                fecha_nacimiento TEXT,
                                curp TEXT UNIQUE,
                                sala TEXT,
                                estatus_pago TEXT,
                                alergias TEXT,
                                activo INTEGER DEFAULT 1
                            );";
                    using (var cmd = new SQLiteCommand(sqlNinos, conexion)) { cmd.ExecuteNonQuery(); }

                    // 2. TABLA PADRES
                    string sqlPadres = @"CREATE TABLE IF NOT EXISTS Padres (
                                id_padre INTEGER PRIMARY KEY AUTOINCREMENT,
                                id_nino INTEGER NOT NULL,
                                nombre TEXT NOT NULL,
                                apellido_p TEXT,
                                telefono TEXT,
                                FOREIGN KEY(id_nino) REFERENCES Ninos(id_nino)
                            );";
                    using (var cmd = new SQLiteCommand(sqlPadres, conexion)) { cmd.ExecuteNonQuery(); }

                    // 3. TABLA TUTORES
                    string sqlTutores = @"CREATE TABLE IF NOT EXISTS Tutores (
                                id_tutor INTEGER PRIMARY KEY AUTOINCREMENT,
                                id_nino INTEGER NOT NULL,
                                nombre TEXT NOT NULL,
                                telefono TEXT,
                                FOREIGN KEY(id_nino) REFERENCES Ninos(id_nino)
                            );";
                    using (var cmd = new SQLiteCommand(sqlTutores, conexion)) { cmd.ExecuteNonQuery(); }

                    // 4. TABLA DOMICILIO
                    string sqlDomicilio = @"CREATE TABLE IF NOT EXISTS Domicilio (
                                id_domicilio INTEGER PRIMARY KEY AUTOINCREMENT,
                                id_padre INTEGER NOT NULL,
                                calle TEXT,
                                colonia TEXT,
                                ciudad TEXT,
                                FOREIGN KEY(id_padre) REFERENCES Padres(id_padre)
                            );";
                    using (var cmd = new SQLiteCommand(sqlDomicilio, conexion)) { cmd.ExecuteNonQuery(); }

                    // 5. TABLA PAGOS (¡LA QUE FALTABA!)
                    string sqlPagos = @"CREATE TABLE IF NOT EXISTS Pagos (
                                id_pago INTEGER PRIMARY KEY AUTOINCREMENT,
                                id_nino INTEGER NOT NULL,
                                fecha_pago TEXT,
                                monto DECIMAL(10,2),
                                concepto TEXT,
                                forma_pago TEXT,
                                FOREIGN KEY(id_nino) REFERENCES Ninos(id_nino)
                            );";
                    using (var cmd = new SQLiteCommand(sqlPagos, conexion)) { cmd.ExecuteNonQuery(); }

                    // --- DATOS DE PRUEBA ---
                    string sqlRevisar = "SELECT COUNT(*) FROM Ninos";
                    using (var cmdRevisar = new SQLiteCommand(sqlRevisar, conexion))
                    {
                        int cantidad = Convert.ToInt32(cmdRevisar.ExecuteScalar());
                        if (cantidad == 0)
                        {
                            string sqlInsertar = @"
                        INSERT INTO Ninos (nombre, edad, fecha_nacimiento, sala, estatus_pago) VALUES 
                        ('Juanito Perez', 1, '2023-04-15', 'Lactantes', 'Pagado'),
                        ('Ana Gomez', 2, '2022-04-20', 'Maternal A', 'Pendiente'),
                        ('Luisito Rey', 2, '2022-04-10', 'Maternal A', 'Pagado'),
                        ('Sofia Castro', 3, '2021-06-30', 'Maternal B', 'Pendiente');";

                            using (var cmdInsertar = new SQLiteCommand(sqlInsertar, conexion))
                            {
                                cmdInsertar.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Este es el método que le falta a tu clase para que el Dashboard funcione
        public static SQLiteConnection GetConexion()
        {
            try
            {
                SQLiteConnection conexion = new SQLiteConnection(cadenaConexion);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
                return null;
            }
        }
    }

}