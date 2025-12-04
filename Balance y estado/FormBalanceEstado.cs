using ClosedXML.Excel;
using Google.GenAI;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using LicenseContext = OfficeOpenXml.LicenseContext;
using TableStyles = OfficeOpenXml.Table.TableStyles;

namespace Proyecto_finanzas.Balance_y_estado
{
    public partial class FormBalanceEstado : Form
    {
        private Client client;

        private BalanceEstado balanceEstado;

        // B1
        private Size originalSizeBoton1;
        private Point originalLocationBoton1;
        // B2
        private Size originalSizeBoton2;
        private Point originalLocationBoton2;
        // B3
        private Size originalSizeBoton3;
        private Point originalLocationBoton3;
        // B4
        private Size originalSizeBoton4;
        private Point originalLocationBoton4;
        //B5
        private Size originalSizeBoton5;
        private Point originalLocationBoton5;
        //B6
        private Size originalSizeBoton6;
        private Point originalLocationBoton6;
        //B6
        private Size originalSizeBoton7;
        private Point originalLocationBoton7;
        //aumento
        private int zoomAmount = 20;


        public FormBalanceEstado()
        {
            var GemKey = "AIzaSyDKn8aenUmgG0BBauHK-MEmFhfZuqL01XE";
            client = new Client(apiKey: GemKey);
            InitializeComponent();
            balanceEstado = new BalanceEstado();
        }



        private void FormBalanceEstado_Load(object sender, EventArgs e)
        { // cargar ambos data con sus tablas
            dataGridView1.DataSource = balanceEstado.GetAllBalance();
            dataGridView2.DataSource = balanceEstado.GetAllEstado();

            // Animar botones
            // Boton 1
            originalSizeBoton1 = button1.Size;
            originalLocationBoton1 = button1.Location;

            //AplicarRegionCircular(button1);

            button1.MouseEnter += new EventHandler(button1_MouseEnter);
            button1.MouseLeave += new EventHandler(button1_MouseLeave);

            // Boton 2
            originalSizeBoton2 = button2.Size;
            originalLocationBoton2 = button2.Location;

            //AplicarRegionCircular(button2);

            button2.MouseEnter += new EventHandler(button2_MouseEnter);
            button2.MouseLeave += new EventHandler(button2_MouseLeave);

            // Boton 3
            originalSizeBoton3 = button3.Size;
            originalLocationBoton3 = button3.Location;

            //AplicarRegionCircular(button3);

            button3.MouseEnter += new EventHandler(button3_MouseEnter);
            button3.MouseLeave += new EventHandler(button3_MouseLeave);


            // Boton 4
            originalSizeBoton4 = button4.Size;
            originalLocationBoton4 = button4.Location;

            //AplicarRegionCircular(button4);

            button4.MouseEnter += new EventHandler(button4_MouseEnter);
            button4.MouseLeave += new EventHandler(button4_MouseLeave);

            // Boton 5
            originalSizeBoton5 = button5.Size;
            originalLocationBoton5 = button5.Location;

            //AplicarRegionCircular(button4);

            button5.MouseEnter += new EventHandler(button5_MouseEnter);
            button5.MouseLeave += new EventHandler(button5_MouseLeave);

            // Boton 6
            originalSizeBoton6 = button6.Size;
            originalLocationBoton6 = button6.Location;

            //AplicarRegionCircular(button4);

            button6.MouseEnter += new EventHandler(button6_MouseEnter);
            button6.MouseLeave += new EventHandler(button6_MouseLeave);


            // Boton 7
            originalSizeBoton7 = button7.Size;
            originalLocationBoton7 = button7.Location;

            //AplicarRegionCircular(button4);

            button7.MouseEnter += new EventHandler(button7_MouseEnter);
            button7.MouseLeave += new EventHandler(button7_MouseLeave);
        }


        //Boton Agregar Balance y estado
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //Balance
                string periodo = dateTimePicker1.Text.ToString();
                decimal caja = decimal.Parse(textBox1.Text);
                decimal banco = decimal.Parse(textBox2.Text);
                decimal inventario = decimal.Parse(textBox3.Text);
                decimal mobiliario = decimal.Parse(textBox4.Text);
                decimal maquinaria = decimal.Parse(textBox5.Text);
                decimal proveedores = decimal.Parse(textBox6.Text);
                decimal impuestos = decimal.Parse(textBox7.Text);
                decimal cuentas = decimal.Parse(textBox8.Text);
                decimal utilidades = decimal.Parse(textBox9.Text);
                decimal capital = decimal.Parse(textBox10.Text);

                balanceEstado.CreateBalance(periodo, caja, banco, inventario, mobiliario, maquinaria, proveedores, impuestos, cuentas, utilidades, capital);
                dataGridView1.DataSource = balanceEstado.GetAllBalance();

                // Estado
                decimal a = decimal.Parse(textBox11.Text);
                decimal b = decimal.Parse(textBox12.Text);
                decimal c = decimal.Parse(textBox13.Text);
                decimal d = decimal.Parse(textBox14.Text);
                decimal f = decimal.Parse(textBox15.Text);
                decimal g = decimal.Parse(textBox16.Text);
                decimal h = decimal.Parse(textBox17.Text);
                decimal i = decimal.Parse(textBox18.Text);
                decimal j = decimal.Parse(textBox19.Text);


                balanceEstado.CreateEstadoResultados(periodo, a, b, c, d, f, g, h, i, j);
                dataGridView2.DataSource = balanceEstado.GetAllEstado();


                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[Error]: {ex.Message}\n");
            }

        }

        // Boton eliminar Balance o estado
        private void button3_Click(object sender, EventArgs e)
        {
            int idParaBorrar;


            if (dataGridView1.SelectedRows.Count > 0 || dataGridView2.SelectedRows.Count > 0)
            {



                if (dataGridView1.SelectedRows.Count > 0)
                {
                    object cellValues = dataGridView1.SelectedRows[0].Cells[0].Value;

                    if (int.TryParse(cellValues?.ToString(), out idParaBorrar))
                    {

                        if (balanceEstado.DeleteBalance(idParaBorrar) && balanceEstado.DeleteEstado(idParaBorrar))
                        {
                            dataGridView1.DataSource = balanceEstado.GetAllBalance();
                            dataGridView2.DataSource = balanceEstado.GetAllEstado();

                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar el registro.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("El ID seleccionado no es un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }

                if (dataGridView2.SelectedRows.Count > 0)
                {
                    object cellValues = dataGridView2.SelectedRows[0].Cells[0].Value;

                    if (int.TryParse(cellValues?.ToString(), out idParaBorrar))
                    {

                        if (balanceEstado.DeleteBalance(idParaBorrar) && balanceEstado.DeleteEstado(idParaBorrar))
                        {
                            dataGridView1.DataSource = balanceEstado.GetAllBalance();
                            dataGridView2.DataSource = balanceEstado.GetAllEstado();

                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar el registro.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("El ID seleccionado no es un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }


            }
            else
            {

                MessageBox.Show("Por favor, selecciona una fila completa para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Graficar
        private void button2_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0 && dataGridView2.SelectedRows.Count > 0)
            {

                MessageBox.Show("Solo puede seleccionar una fila a la vez de una tabla a la vez");
                Clear();
                return;
            }

            if (dataGridView1.SelectedRows.Count > 0)
            {
                var etiquetasX = new List<string>();
                var valoresActivos = new List<double>();
                var valoresPasivos = new List<double>();
                var valoresCapital = new List<double>();
                var valorescyp = new List<double>();

                try
                {


                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {



                        bool idValido = row.Cells["Id Balance"].Value != null;
                        bool totalActValido = double.TryParse(row.Cells["Total Activo"].Value?.ToString(), out double totalAct);
                        bool totalPasValido = double.TryParse(row.Cells["Total Pasivo"].Value?.ToString(), out double totalPas);
                        bool capitalValido = double.TryParse(row.Cells["Total Capital"].Value?.ToString(), out double cap);
                        bool Totalcyp = double.TryParse(row.Cells["Total P y C"].Value?.ToString(), out double totalcyp);


                        if (idValido && totalActValido && totalPasValido && capitalValido)
                        {
                            etiquetasX.Add("Cuentas");
                            valoresActivos.Add(totalAct);
                            valoresPasivos.Add(totalPas);
                            valorescyp.Add(totalcyp);
                            valoresCapital.Add(cap);


                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al leer los datos del grid: {ex.Message}");
                    return;
                }

                if (etiquetasX.Count > 1)
                {
                    MessageBox.Show("Por favor, seleccione una fila para graficar.", "No hay datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear();
                    return;
                }


                cartesianChart1.Series = new ISeries[]
                {
        new ColumnSeries<double>
        {
            Name = "Total Activo",
            Values = valoresActivos,
            Fill = new SolidColorPaint(SKColors.Blue.WithAlpha(150))
        },
        new ColumnSeries<double>
        {
            Name = "Total Pasivo",
            Values = valoresPasivos,
            Fill = new SolidColorPaint(SKColors.Red.WithAlpha(150))
        },
        new ColumnSeries<double>
        {
            Name = "Total Capital",
            Values = valoresCapital,
            Fill = new SolidColorPaint(SKColors.Green.WithAlpha(150))
        },
        new ColumnSeries<double>
        {
            Name = "Total P y C",
            Values = valorescyp,
            Fill = new SolidColorPaint(SKColors.Green.WithAlpha(150))
        }
                };


                cartesianChart1.XAxes = new[]
                {
        new Axis
        {
            Name = "Balance General",
            Labels = etiquetasX,
            LabelsRotation = 0
        }
    };


                cartesianChart1.YAxes = new[]
                {
        new Axis
        {
            Name = "Monto",
            MinLimit = 0
        }
    };

                Clear();
                return;
            }

            if (dataGridView2.SelectedRows.Count > 0)
            {

                var etiquetasX = new List<string>();
                var valoresActivos = new List<double>();
                var valoresPasivos = new List<double>();
                var valoresCapital = new List<double>();
                var valorescyp = new List<double>();

                try
                {

                    foreach (DataGridViewRow row in dataGridView2.SelectedRows)
                    {

                        bool idValido = row.Cells["Id Estado"].Value != null;
                        bool totalActValido = double.TryParse(row.Cells["Servicios por corte"].Value?.ToString(), out double totalAct);
                        bool totalPasValido = double.TryParse(row.Cells["Total Costos"].Value?.ToString(), out double totalPas);
                        bool capitalValido = double.TryParse(row.Cells["Total gasos de Operacion"].Value?.ToString(), out double cap);
                        bool Totalcyp = double.TryParse(row.Cells["Utilidad Neta"].Value?.ToString(), out double totalcyp);

                        if (idValido && totalActValido && totalPasValido && capitalValido)
                        {
                            etiquetasX.Add("Cuentas");
                            valoresActivos.Add(totalAct);
                            valoresPasivos.Add(totalPas);
                            valoresCapital.Add(cap);
                            valorescyp.Add(totalcyp);

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al leer los datos del grid: {ex.Message}");
                    return;
                }

                if (etiquetasX.Count > 2)
                {
                    MessageBox.Show("Por favor, seleccione una fila para graficar.", "No hay datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear();
                    return;
                }

                cartesianChart1.Series = new ISeries[]
                {
        new ColumnSeries<double>
        {
            Name = "Servicios por corte",
            Values = valoresActivos,
            Fill = new SolidColorPaint(SKColors.Blue.WithAlpha(150))
        },
        new ColumnSeries<double>
        {
            Name = "Total costos",
            Values = valoresPasivos,
            Fill = new SolidColorPaint(SKColors.Red.WithAlpha(150))
        },
        new ColumnSeries<double>
        {
            Name = "Total gastos operativos",
            Values = valoresCapital,
            Fill = new SolidColorPaint(SKColors.Green.WithAlpha(150))
        },
        new ColumnSeries<double>
        {
            Name = "Utilidad neta",
            Values = valorescyp,
            Fill = new SolidColorPaint(SKColors.Green.WithAlpha(150))
        }
                };

                cartesianChart1.XAxes = new[]
                {
        new Axis
        {
            Name = $"Estado de resultado",
            Labels = etiquetasX,
            LabelsRotation = 0
        }
    };

                cartesianChart1.YAxes = new[]
                {
        new Axis
        {
            Name = "Monto",
            MinLimit = 0
        }
    };



            }

            Clear();
            return;
        }

        // Analizar con IA
        private async void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

            if (dataGridView1.SelectedRows.Count > 0 && dataGridView2.SelectedRows.Count > 0)
            {
                try
                {

                    // 1. Obtén los datos de la fila como JSON limpio.
                    string datosJson = ObtenerJsonDeFilaSeleccionada(dataGridView1);

                    string datosJson2 = ObtenerJsonDeFilaSeleccionada(dataGridView2);


                    // 2. Define tu INSTRUCCIÓN (el prompt) por separado.
                    string instruccion = @"Te pasare en formato json El balance y estado de la barberia 'The society barber shop', Unicamente haz un analisis financiero integral de los datos";
                    string prompt = instruccion + datosJson + datosJson2;
                    // 1er
                    var response1 = await client.Models.GenerateContentAsync(
                    model: "gemini-2.5-pro", contents: prompt);




                    string Markdowntext = response1.Candidates[0].Content.Parts[0].Text;

                    string rtf = MarkdownToRtf.MarkdownToRtfConverter.Convert(Markdowntext);

                    richTextBox1.Rtf = rtf;



                }
                catch (Exception ex)
                {
                    richTextBox1.AppendText($"[Error]: {ex.Message}\n");
                }

            }
            else
            {
                MessageBox.Show("Porfavor seleccione una fila de Balance general y una fila de Estado de resultados");
            }
        }

        //Exportar a excel 
        private void button5_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Workbook|*.xlsx";
            saveFileDialog.Title = "Guardar Reporte Financiero";
            saveFileDialog.FileName = "Reporte_Financiero_" + DateTime.Now.ToString("yyyyMMdd");

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        // Enviamos los DataGridViews
                        AgregarHojaConTabla(workbook, dataGridView1, "Balances generales");
                        AgregarHojaConTabla(workbook, dataGridView2, "Estados de resultados");

                        workbook.SaveAs(saveFileDialog.FileName);
                    }


                }
                catch (IOException)
                {
                    MessageBox.Show("El archivo está abierto en Excel. Por favor ciérrelo e intente de nuevo.",
                                    "Archivo en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        //Mandar por correo
        private void button6_Click(object sender, EventArgs e)
        {
            // 1. Obtener el correo del TextBox
            string destinatario = textBox20.Text;

            // 2. Validar el formato del correo usando tu método
            if (!EmailEsValido(destinatario))
            {
                MessageBox.Show("Por favor, introduce una dirección de correo válida. Nombre@Dominio.com",
                                "Correo Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detenemos la ejecución si el correo está mal
            }

            try
            {
                // 3. Crear el libro de Excel en memoria
                using (var workbook = new XLWorkbook())
                {
                    // AQUÍ IMPORTANTE: Reemplaza 'dataGridView1' con el nombre real de tu tabla
                    // Puedes llamar a esta línea varias veces si tienes varias tablas
                    AgregarHojaConTabla(workbook, dataGridView1, "Balance General");
                    AgregarHojaConTabla(workbook, dataGridView2, "Estados de resultados");


                    // 4. Convertir el libro a MemoryStream para enviarlo
                    using (MemoryStream stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);

                        // Es crucial reiniciar la posición del stream al principio antes de enviarlo
                        stream.Position = 0;

                        // 5. Enviar el correo usando tu método
                        // El método EnviarCorreo ya tiene un MessageBox de éxito dentro
                        EnviarCorreo(destinatario, stream);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al procesar o enviar el archivo: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de Excel|*.xlsx;*.xls";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string ruta = openFileDialog.FileName;
                    ProcesarExcel(ruta);
                    MessageBox.Show("¡Datos importados y guardados correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = balanceEstado.GetAllBalance();
                    dataGridView2.DataSource = balanceEstado.GetAllEstado();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al importar: " + ex.Message);
                }
               }
            }

        //Animacion boton 1
        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.Size = new Size(originalSizeBoton1.Width + zoomAmount, originalSizeBoton1.Height + zoomAmount);

            button1.Location = new Point(originalLocationBoton1.X - (zoomAmount / 2), originalLocationBoton1.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button1);
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.Size = originalSizeBoton1;

            button1.Location = originalLocationBoton1;

            //AplicarRegionCircular(button1);
        }

        // Animacion Boton 2
        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.Size = new Size(originalSizeBoton2.Width + zoomAmount, originalSizeBoton2.Height + zoomAmount);

            button2.Location = new Point(originalLocationBoton2.X - (zoomAmount / 2), originalLocationBoton2.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button2);
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.Size = originalSizeBoton2;

            button2.Location = originalLocationBoton2;

            //AplicarRegionCircular(button2);
        }

        // Animacion boton 3
        private void button3_MouseEnter(object sender, EventArgs e)
        {
            button3.Size = new Size(originalSizeBoton3.Width + zoomAmount, originalSizeBoton3.Height + zoomAmount);

            button3.Location = new Point(originalLocationBoton3.X - (zoomAmount / 2), originalLocationBoton3.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button3);
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.Size = originalSizeBoton3;

            button3.Location = originalLocationBoton3;

            //AplicarRegionCircular(button3);
        }

        //Animacion Boton 4
        private void button4_MouseEnter(object sender, EventArgs e)
        {
            button4.Size = new Size(originalSizeBoton4.Width + zoomAmount, originalSizeBoton4.Height + zoomAmount);

            button4.Location = new Point(originalLocationBoton4.X - (zoomAmount / 2), originalLocationBoton4.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button4);
        }

        private void button4_MouseLeave(object sender, EventArgs e)
        {
            button4.Size = originalSizeBoton4;

            button4.Location = originalLocationBoton4;

            // AplicarRegionCircular(button4);
        }

        //Animacion Boton 5
        private void button5_MouseEnter(object sender, EventArgs e)
        {
            button5.Size = new Size(originalSizeBoton5.Width + zoomAmount, originalSizeBoton5.Height + zoomAmount);

            button5.Location = new Point(originalLocationBoton5.X - (zoomAmount / 2), originalLocationBoton5.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button4);
        }

        private void button5_MouseLeave(object sender, EventArgs e)
        {
            button5.Size = originalSizeBoton5;

            button5.Location = originalLocationBoton5;

            // AplicarRegionCircular(button4);
        }

        //Animacion Boton 6
        private void button6_MouseEnter(object sender, EventArgs e)
        {
            button6.Size = new Size(originalSizeBoton6.Width + zoomAmount, originalSizeBoton6.Height + zoomAmount);

            button6.Location = new Point(originalLocationBoton6.X - (zoomAmount / 2), originalLocationBoton6.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button4);
        }

        private void button6_MouseLeave(object sender, EventArgs e)
        {
            button6.Size = originalSizeBoton6;

            button6.Location = originalLocationBoton6;

            // AplicarRegionCircular(button4);
        }


        //Animacion Boton 7
        private void button7_MouseEnter(object sender, EventArgs e)
        {
            button7.Size = new Size(originalSizeBoton7.Width + zoomAmount, originalSizeBoton7.Height + zoomAmount);

            button7.Location = new Point(originalLocationBoton7.X - (zoomAmount / 2), originalLocationBoton7.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button4);
        }

        private void button7_MouseLeave(object sender, EventArgs e)
        {
            button7.Size = originalSizeBoton7;

            button7.Location = originalLocationBoton7;

            // AplicarRegionCircular(button4);
        }


        // Metodos internos
        public string ObtenerJsonDeFilaSeleccionada(DataGridView dgv)
        {
            // 1. Verificar si hay una fila seleccionada
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecciona una fila completa primero.");
                return null;
            }

            // 2. Obtener la primera fila seleccionada
            // (DataGridView.SelectedRows puede contener múltiples filas si MultiSelect = true)
            DataGridViewRow filaSeleccionada = dgv.SelectedRows[0];

            // 3. Crear un diccionario para almacenar los datos (Clave: NombreColumna, Valor: ValorCelda)
            var datosDeFila = new Dictionary<string, object>();

            // 4. Iterar por cada celda de la fila seleccionada
            foreach (DataGridViewCell celda in filaSeleccionada.Cells)
            {
                // Obtenemos el nombre de la columna que corresponde a esta celda
                string nombreColumna = dgv.Columns[celda.ColumnIndex].Name;

                // Obtenemos el valor de la celda
                object valorCelda = celda.Value;

                // Añadimos al diccionario
                datosDeFila[nombreColumna] = valorCelda ?? DBNull.Value; // Usamos DBNull.Value si el valor es nulo
            }

            // 5. Serializar el diccionario a un string JSON
            // Opciones para formatear el JSON (indented para que sea legible)
            var opcionesJson = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string jsonString = JsonSerializer.Serialize(datosDeFila, opcionesJson);

            return jsonString;
        }

        private void Clear()
        {

            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox7.Text = string.Empty;
            textBox8.Text = string.Empty;
            textBox9.Text = string.Empty;
            textBox10.Text = string.Empty;
            textBox11.Text = string.Empty;
            textBox12.Text = string.Empty;
            textBox13.Text = string.Empty;
            textBox14.Text = string.Empty;
            textBox15.Text = string.Empty;
            textBox16.Text = string.Empty;
            textBox17.Text = string.Empty;
            textBox18.Text = string.Empty;
            textBox19.Text = string.Empty;
            dateTimePicker1.Value = DateTime.Now;

            dataGridView1.ClearSelection();

            dataGridView1.CurrentCell = null;
            // dta 2
            dataGridView2.ClearSelection();

            dataGridView2.CurrentCell = null;

        }

        private void AgregarHojaConTabla(XLWorkbook workbook, DataGridView dgv, string nombreHoja)
        {
            if (string.IsNullOrEmpty(nombreHoja)) nombreHoja = "Datos";
            var worksheet = workbook.Worksheets.Add(nombreHoja);

            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                worksheet.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
            }

            // 3. Pasamos los datos
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    var valor = dgv.Rows[i].Cells[j].Value;
                    worksheet.Cell(i + 2, j + 1).Value = valor != null ? valor.ToString() : "";
                }
            }


            var rangoDatos = worksheet.Range(1, 1, dgv.Rows.Count + 1, dgv.Columns.Count);


            var tablaExcel = rangoDatos.CreateTable();


            tablaExcel.Name = "T_" + nombreHoja.Replace(" ", "_");


            tablaExcel.Theme = XLTableTheme.TableStyleMedium9;


            tablaExcel.ShowAutoFilter = true;


            worksheet.Columns().AdjustToContents();
        }

        private bool EmailEsValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Normalizamos el dominio
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));

                // Función interna para manejar dominios unicode (opcional pero recomendada)
                string DomainMapper(Match match)
                {
                    var idn = new System.Globalization.IdnMapping();
                    string domainName = idn.GetAscii(match.Groups[2].Value);
                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }

            try
            {
                // ESTA ES LA FÓRMULA MÁGICA (REGEX)
                // Verifica formato: algo@algo.algo
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }


        private void EnviarCorreo(string destinatario, MemoryStream archivoExcel)
        {
            string remitente = "franciscojavierurbm123@gmail.com";
            string password = "stec ycgr gide sddq";
            string smtpHost = "smtp.gmail.com";
            int smtpPort = 587;

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(remitente);
                mail.To.Add(destinatario);
                mail.Subject = "Documento de excel";
                mail.Body = "Adjunto el archivo con los estados financieros de mi empresa 'The society barber shop'";

                mail.Attachments.Add(new Attachment(archivoExcel, "MisEstadosFinancieros.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));

                using (SmtpClient smtp = new SmtpClient(smtpHost, smtpPort))
                {
                    smtp.Credentials = new NetworkCredential(remitente, password);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                    MessageBox.Show("Correo enviado.");
                }
            }
        }


        private void ProcesarExcel(string rutaArchivo)
        {
            // Cadena de conexión para leer Excel
            string connString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={rutaArchivo};Extended Properties='Excel 12.0 Xml;HDR=YES;'";

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();

                // ---------------------------------------------------------
                // 1. PROCESAR HOJA "Balances generales"
                // ---------------------------------------------------------
                try
                {
                    DataTable dtBalance = new DataTable();
                    // CORRECCIÓN: Nombre exacto de la hoja según tu archivo
                    OleDbDataAdapter daBalance = new OleDbDataAdapter("SELECT * FROM [Balances generales$]", conn);
                    daBalance.Fill(dtBalance);

                    foreach (DataRow row in dtBalance.Rows)
                    {
                        // Validar que la fila no esté vacía
                        if (row["Periodo"] == DBNull.Value || string.IsNullOrWhiteSpace(row["Periodo"].ToString()))
                            continue;

                        // CORRECCIÓN: Nombres exactos de columnas según tu archivo CSV
                        string periodo = row["Periodo"].ToString();
                        decimal caja = ParseDecimal(row["Caja"]);
                        decimal banco = ParseDecimal(row["Banco"]);
                        decimal inventario = ParseDecimal(row["Inventario"]);
                        decimal mobiliario = ParseDecimal(row["Mobiliario"]);

                        // Nombres con espacios tal cual vienen en tu Excel
                        decimal maqEquipo = ParseDecimal(row["Maquinas y equipo"]);
                        decimal proveedores = ParseDecimal(row["Proveedores"]);
                        decimal impPagar = ParseDecimal(row["Impuestos por pagar"]);
                        decimal ctasPagar = ParseDecimal(row["Cuentas por pagar"]);

                        decimal utilidades = ParseDecimal(row["Utilidades"]);
                        decimal capital = ParseDecimal(row["Capital"]);

                        // LLAMAR A TU MÉTODO EXISTENTE
                        balanceEstado.CreateBalance(periodo, caja, banco, inventario, mobiliario, maqEquipo, proveedores, impPagar, ctasPagar, utilidades, capital);
                    }
                }
                catch (Exception ex)
                {
                    // Mostrar error visual si falla esta hoja específica
                    MessageBox.Show("Error leyendo Hoja 'Balances generales': " + ex.Message, "Error de Lectura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // ---------------------------------------------------------
                // 2. PROCESAR HOJA "Estados de resultados"
                // ---------------------------------------------------------
                try
                {
                    DataTable dtEstado = new DataTable();
                    // CORRECCIÓN: Nombre exacto de la hoja según tu archivo
                    OleDbDataAdapter daEstado = new OleDbDataAdapter("SELECT * FROM [Estados de resultados$]", conn);
                    daEstado.Fill(dtEstado);

                    foreach (DataRow row in dtEstado.Rows)
                    {
                        // Validar fila vacía
                        if (row["Periodo"] == DBNull.Value || string.IsNullOrWhiteSpace(row["Periodo"].ToString()))
                            continue;

                        string periodo = row["Periodo"].ToString();

                        // CORRECCIÓN: Nombres exactos de columnas según tu archivo CSV
                        decimal servicios = ParseDecimal(row["Servicios por corte"]);
                        decimal costoProd = ParseDecimal(row["Costo de productos"]);
                        decimal honorarios = ParseDecimal(row["Honorarios de barberos"]);
                        decimal alquiler = ParseDecimal(row["Alquiler"]);
                        decimal luz = ParseDecimal(row["Luz"]);
                        decimal agua = ParseDecimal(row["Agua"]);
                        decimal internet = ParseDecimal(row["Internet"]);
                        decimal impAlcaldia = ParseDecimal(row["Impuestos de alcaldia"]);
                        decimal impDGI = ParseDecimal(row["Impuestos de DGI"]);

                        // LLAMAR A TU MÉTODO EXISTENTE
                        balanceEstado.CreateEstadoResultados(
                            periodo,
                            servicios,
                            costoProd,
                            honorarios,
                            alquiler,
                            luz,
                            agua,
                            internet,
                            impAlcaldia,
                            impDGI
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error leyendo Hoja 'Estados de resultados': " + ex.Message, "Error de Lectura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private decimal ParseDecimal(object celda)
        {
            if (celda == null || celda == DBNull.Value) return 0;

            decimal resultado;
            if (decimal.TryParse(celda.ToString(), out resultado))
            {
                return resultado;
            }
            return 0; // Si no es número, devuelve 0
        }

        
        


    }
}
