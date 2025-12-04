using Google.GenAI;
using LiveChartsCore.VisualElements;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace Proyecto_finanzas.Balance_y_estado
{
    public class BalanceEstado
    {

        string connectionString = "Server=Francisco-PC;Database=Finanzas;User ID=Francisco;Password=123456;TrustServerCertificate=True;"; 
        // Balance general
        public DataTable GetAllBalance()
        {
            
            // 1. Preparamos el objeto DataTable que vamos a devolver
            DataTable dataTable = new DataTable();

            // 2. Cadena de Conexión (la misma de siempre)
            

            // 3. Consulta SQL - "SELECT *" trae todas las columnas
            // El ID es importante para que el usuario pueda ver qué registro eliminar/actualizar
            string query = "SELECT * FROM [Balance general];";

            try
            {
                // 4. Usar un SqlDataAdapter es la forma más fácil
                // de "vaciar" los resultados de una consulta en un DataTable.
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    // 5. El método .Fill() abre la conexión, ejecuta la
                    // consulta, llena el DataTable y cierra la conexión.
                    adapter.Fill(dataTable);
                }

                // 6. Devolvemos la tabla llena
                return dataTable;
            }
            catch (Exception ex)
            {
                // 7. Manejo de errores
                MessageBox.Show("Error al obtener los datos de la base de datos:\n" + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; // Devolvemos null para avisar al formulario que algo salió mal
            }
        }

        public bool DeleteBalance(int id)
        {
            

           
            string query = "DELETE FROM [Balance general] WHERE [Id Balance] = @ID;";

            try
            {
                // 3. Usar 'using' para conexión y comando
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // 4. Asignar el parámetro ID
                        command.Parameters.AddWithValue("@ID", id);

                        // 5. Abrir conexión y ejecutar la consulta
                        connection.Open();
                        int filasAfectadas = command.ExecuteNonQuery();

                        // 6. Verificar si la eliminación funcionó
                        // Si filasAfectadas es 0, significa que no se encontró
                        // ningún registro con ese ID, pero no es un "error".
                        // Devolvemos 'true' si se afectó al menos 1 fila.
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // 7. Manejo de errores
                MessageBox.Show("Error al eliminar de la base de datos:\n" + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        public void CreateBalance(string periodo,decimal caja,decimal banco,decimal inventario,
        decimal mobiliario,decimal maquinariaEquipo,decimal proveedores,decimal impuestosPorPagar,decimal cuentasPorPagar,decimal utilidades,decimal capital)
        {
            // === 1. Calcular los totales internamente ===

            // Activos
            decimal subTotalActivoCorriente = caja + banco + inventario;
            decimal subTotalActivoNoCorriente = mobiliario + maquinariaEquipo; // Asumiendo que estos son los únicos
            decimal totalActivo = subTotalActivoCorriente + subTotalActivoNoCorriente;

            // Pasivos
            decimal totalPasivo = proveedores + impuestosPorPagar + cuentasPorPagar;

            // Capital
            decimal totalCapital = utilidades + capital;

            // Pasivo + Capital
            decimal totalPasivoYCapital = totalPasivo + totalCapital;

            // === 2. Definir la consulta SQL ===
            // AVISO: Asumí los nombres de las columnas y de la tabla.
            // ¡Asegúrate de que coincidan con tu base de datos!
            string query = @"
            INSERT INTO [Balance general] (
                Periodo,
                Caja,
                Banco,
                Inventario,
                [Sub-total Activos corrientes],
                Mobiliario,
                [Maquinas y equipo],
                [Sub-total Activos fijos],
                [Total Activo],
                Proveedores,
                [Impuestos por pagar],
                [Cuentas por pagar],
                [Total Pasivo],
                Utilidades,
                Capital,
                [Total Capital],
                [Total P y C]
            )
            VALUES (
                @Periodo,
                @Caja,
                @Banco,
                @Inventario,
                @SubTotalActivoCorriente,
                @Mobiliario,
                @MaquinariaEquipo,
                @SubTotalActivoNoCorriente,
                @TotalActivo,
                @Proveedores,
                @ImpuestosPorPagar,
                @CuentasPorPagar,
                @TotalPasivo,
                @Utilidades,
                @Capital,
                @TotalCapital,
                @TotalPasivoYCapital
            )";

            // === 3. Ejecutar el comando ===
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Añadir parámetros de entrada
                        command.Parameters.AddWithValue("@Periodo", periodo);
                        command.Parameters.AddWithValue("@Caja", caja);
                        command.Parameters.AddWithValue("@Banco", banco);
                        command.Parameters.AddWithValue("@Inventario", inventario);
                        command.Parameters.AddWithValue("@Mobiliario", mobiliario);
                        command.Parameters.AddWithValue("@MaquinariaEquipo", maquinariaEquipo);
                        command.Parameters.AddWithValue("@Proveedores", proveedores);
                        command.Parameters.AddWithValue("@ImpuestosPorPagar", impuestosPorPagar);
                        command.Parameters.AddWithValue("@CuentasPorPagar", cuentasPorPagar);
                        command.Parameters.AddWithValue("@Utilidades", utilidades);
                        command.Parameters.AddWithValue("@Capital", capital);

                        // Añadir parámetros calculados
                        command.Parameters.AddWithValue("@SubTotalActivoCorriente", subTotalActivoCorriente);
                        command.Parameters.AddWithValue("@SubTotalActivoNoCorriente", subTotalActivoNoCorriente);
                        command.Parameters.AddWithValue("@TotalActivo", totalActivo);
                        command.Parameters.AddWithValue("@TotalPasivo", totalPasivo);
                        command.Parameters.AddWithValue("@TotalCapital", totalCapital);
                        command.Parameters.AddWithValue("@TotalPasivoYCapital", totalPasivoYCapital);

                        // Abrir conexión y ejecutar
                        connection.Open();
                        int result = command.ExecuteNonQuery();

                        // Opcional: Verificar si la inserción fue exitosa
                        if (result < 1)
                        {
                            Console.WriteLine("Error: No se insertó ninguna fila.");
                            // Aquí podrías lanzar una excepción si lo prefieres
                            // throw new Exception("No se pudo insertar el registro de balance.");
                        }
                        else
                        {
                            Console.WriteLine("Balance guardado exitosamente.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Manejar errores de SQL (ej. conexión fallida, nombre de tabla incorrecto)
                Console.WriteLine($"Error de SQL: {ex.Message}");
                // Sería bueno registrar este error en un log
                throw; // Relanzar la excepción para que la capa superior la maneje
            }
            catch (Exception ex)
            {
                // Manejar otros errores
                Console.WriteLine($"Error general: {ex.Message}");
                throw;
            }
        }

        

        // Estado de resultados

        public DataTable GetAllEstado() {

            // 1. Preparamos el objeto DataTable que vamos a devolver
            DataTable dataTable = new DataTable();

            // 2. Cadena de Conexión (la misma de siempre)


            // 3. Consulta SQL - "SELECT *" trae todas las columnas
            // El ID es importante para que el usuario pueda ver qué registro eliminar/actualizar
            string query = "select * from [Estado de resultados];";

            try
            {
                // 4. Usar un SqlDataAdapter es la forma más fácil
                // de "vaciar" los resultados de una consulta en un DataTable.
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    // 5. El método .Fill() abre la conexión, ejecuta la
                    // consulta, llena el DataTable y cierra la conexión.
                    adapter.Fill(dataTable);
                }

                // 6. Devolvemos la tabla llena
                return dataTable;
            }
            catch (Exception ex)
            {
                // 7. Manejo de errores
                MessageBox.Show("Error al obtener los datos de la base de datos:\n" + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; // Devolvemos null para avisar al formulario que algo salió mal
            }
        }

        public bool DeleteEstado(int id) 
        {

            string query = "DELETE FROM[Estado de resultados] WHERE [Id Estado] = @ID;";

            try
            {
                // 3. Usar 'using' para conexión y comando
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // 4. Asignar el parámetro ID
                        command.Parameters.AddWithValue("@ID", id);

                        // 5. Abrir conexión y ejecutar la consulta
                        connection.Open();
                        int filasAfectadas = command.ExecuteNonQuery();

                        // 6. Verificar si la eliminación funcionó
                        // Si filasAfectadas es 0, significa que no se encontró
                        // ningún registro con ese ID, pero no es un "error".
                        // Devolvemos 'true' si se afectó al menos 1 fila.
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // 7. Manejo de errores
                MessageBox.Show("Error al eliminar de la base de datos:\n" + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void CreateEstadoResultados(string periodo,decimal serviciosPorVenta,decimal costoDeProductos,decimal honorariosDeBarberos,
            decimal alquiler,decimal luz,decimal agua,decimal internet,decimal impuestosDeAlcaldia,decimal impuestosDeDGI)
        {
            // === 1. Calcular los totales internamente ===

            // Total de Costos
            decimal totalCostos = costoDeProductos + honorariosDeBarberos;

            // Total de Gastos de Operación
            decimal totalGastosDeOperacion = alquiler + luz + agua + internet + impuestosDeAlcaldia + impuestosDeDGI;

            // Utilidad Neta (Ingresos - Costos - Gastos)
            decimal utilidadNeta = serviciosPorVenta - totalCostos - totalGastosDeOperacion;


            // === 2. Definir la consulta SQL ===
            // AVISO: Asumí los nombres de las columnas y de la tabla "EstadoResultados".
            // ¡Asegúrate de que coincidan con tu base de datos!
            string query = @"
            INSERT INTO [Estado de resultados] (
                Periodo,
                [Servicios por corte],
                [Costo de productos],
                [Honorarios de barberos],
                [Total costos],
                Alquiler,
                Luz,
                Agua,
                Internet,
                [Impuestos de alcaldia],
                [Impuestos de DGI],
                [Total gasos de Operacion],
                [Utilidad Neta]
            )
            VALUES (
                @Periodo,
                @ServiciosPorVenta,
                @CostoDeProductos,
                @HonorariosDeBarberos,
                @TotalCostos,
                @Alquiler,
                @Luz,
                @Agua,
                @Internet,
                @ImpuestosDeAlcaldia,
                @ImpuestosDeDGI,
                @TotalGastosDeOperacion,
                @UtilidadNeta
            )";

            // === 3. Ejecutar el comando ===
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Añadir parámetros de entrada
                        command.Parameters.AddWithValue("@Periodo", periodo);
                        command.Parameters.AddWithValue("@ServiciosPorVenta", serviciosPorVenta);
                        command.Parameters.AddWithValue("@CostoDeProductos", costoDeProductos);
                        command.Parameters.AddWithValue("@HonorariosDeBarberos", honorariosDeBarberos);
                        command.Parameters.AddWithValue("@Alquiler", alquiler);
                        command.Parameters.AddWithValue("@Luz", luz);
                        command.Parameters.AddWithValue("@Agua", agua);
                        command.Parameters.AddWithValue("@Internet", internet);
                        command.Parameters.AddWithValue("@ImpuestosDeAlcaldia", impuestosDeAlcaldia);
                        command.Parameters.AddWithValue("@ImpuestosDeDGI", impuestosDeDGI);

                        // Añadir parámetros calculados
                        command.Parameters.AddWithValue("@TotalCostos", totalCostos);
                        command.Parameters.AddWithValue("@TotalGastosDeOperacion", totalGastosDeOperacion);
                        command.Parameters.AddWithValue("@UtilidadNeta", utilidadNeta);

                        // Abrir conexión y ejecutar
                        connection.Open();
                        int result = command.ExecuteNonQuery();

                        if (result < 1)
                        {
                            Console.WriteLine("Error: No se insertó ninguna fila.");
                            // throw new Exception("No se pudo insertar el registro de estado de resultados.");
                        }
                        else
                        {
                            Console.WriteLine("Estado de resultados guardado exitosamente.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error de SQL: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general: {ex.Message}");
                throw;
            }
        }

        





    }
}
