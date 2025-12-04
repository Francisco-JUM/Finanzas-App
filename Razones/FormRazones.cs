using Google.GenAI;
using Proyecto_finanzas.Balance_y_estado;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_finanzas.Razones
{
    public partial class FormRazones : Form
    {

        // B1
        private Size originalSizeBoton1;
        private Point originalLocationBoton1;
        // B3
        private Size originalSizeBoton3;
        private Point originalLocationBoton3;
        // B4
        private Size originalSizeBoton4;
        private Point originalLocationBoton4;
        //aumento
        private int zoomAmount = 20;

        private BalanceEstado balanceEstado;

        //IA
        private Client client;
        public FormRazones()
        {
            InitializeComponent();
            balanceEstado = new BalanceEstado();

            //key para IA
            var GemKey = "AIzaSyDKn8aenUmgG0BBauHK-MEmFhfZuqL01XE";
            client = new Client(apiKey: GemKey);
        }

        private void FormRazones_Load(object sender, EventArgs e)
        {
            // Boton 1

            originalSizeBoton1 = button1.Size;
            originalLocationBoton1 = button1.Location;

            //AplicarRegionCircular(button3);

            button1.MouseEnter += new EventHandler(button1_MouseEnter);
            button1.MouseLeave += new EventHandler(button1_MouseLeave);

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

            //Cargar ambos data
            dataGridView1.DataSource = balanceEstado.GetAllBalance();
            dataGridView2.DataSource = balanceEstado.GetAllEstado();

            // limpiar
            Clear();
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1 && dataGridView2.SelectedRows.Count == 1 && e1.Text != "0.00")
            {
                try
                {

                    string datosJson = ObtenerJsonDeFilaSeleccionada(dataGridView1);
                    string datosJson2 = ObtenerJsonDeFilaSeleccionada(dataGridView2);


                    string inst1 = $@"Necesito que analices los datos de las razones financieras y analisis dupont que calcule, comparalos con el mercado y dime que encuentras (Mi negocio es una barberia). 
                                      agregare los datos de un B.G y E.R para que te ayudes con mas informacion";
                    string razones = $@" R.Circulante={e1.Text}, R.Rapida={e2.Text}, Rot.Inventario={e3.Text}, Rot.Act. Fijo={e6.Text}, Rot.Act. totales ={e7.Text}, R. Endeudamiento={e8.Text}, R. P/C={e9.Text},
                                         M.U.B.={e11.Text}, M.U.O={e12.Text}, M.U.N={e13.Text}, R.S.A={e14.Text}";
                    string dupont = $@"Dupont: M.U={e15.Text}, ROA={e16.Text}, ROE={e17.Text}, Rotacion del activo={e18.Text} Multiplicador de apalancamiento={e19.Text}, Sistema dupont={e20.Text}";
                    string prompt = inst1 + razones + dupont + datosJson + datosJson2;
                    // 1er
                    var response1 = await client.Models.GenerateContentAsync(
                    model: "gemini-2.5-flash", contents: prompt);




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
                MessageBox.Show("Porfavor seleccione una fila de cada tabla y realize el calculo. ");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 1 && dataGridView2.SelectedRows.Count == 1)
            {

                Clear();
                // Balance

                decimal inventario = decimal.Parse(dataGridView1.SelectedRows[0].Cells[4].Value.ToString());
                decimal activoCorriente = decimal.Parse(dataGridView1.SelectedRows[0].Cells[5].Value.ToString());

                decimal activoFijo = decimal.Parse(dataGridView1.SelectedRows[0].Cells[8].Value.ToString());
                decimal ttActivo = decimal.Parse(dataGridView1.SelectedRows[0].Cells[9].Value.ToString());

                decimal Tpasivo = decimal.Parse(dataGridView1.SelectedRows[0].Cells[13].Value.ToString());

                decimal Tcapital = decimal.Parse(dataGridView1.SelectedRows[0].Cells[16].Value.ToString());

                // Estado
                decimal ingresos = decimal.Parse(dataGridView2.SelectedRows[0].Cells[2].Value.ToString());

                decimal Tcostoss = decimal.Parse(dataGridView2.SelectedRows[0].Cells[5].Value.ToString());

                decimal Tgastoss = decimal.Parse(dataGridView2.SelectedRows[0].Cells[12].Value.ToString());

                decimal uns = decimal.Parse(dataGridView2.SelectedRows[0].Cells[13].Value.ToString());

                // R1

                e1.Text = $"{Math.Round((activoCorriente / Tpasivo), 2)}";
                e2.Text = $"{Math.Round(((activoCorriente - inventario) / Tpasivo), 2)}";

                // R2

                e3.Text = $"{Math.Round((Tcostoss / inventario), 2)}";
                e4.Text = $"NA";
                e5.Text = $"NA";
                e6.Text = $"{Math.Round((ingresos / activoFijo), 2)}";
                e7.Text = $"{Math.Round((ingresos / ttActivo), 2)}";

                // R3

                e8.Text = $"{Math.Round((Tpasivo / ttActivo), 2)}";
                e9.Text = $"{Math.Round((Tpasivo / Tcapital), 2)}";
                e10.Text = $"NA";

                // R4
                decimal UB = ingresos - Tcostoss;

                e11.Text = $"{Math.Round((UB / ingresos), 2)}";
                e12.Text = $"{Math.Round((Tgastoss / ingresos), 2)}";
                e13.Text = $"{Math.Round((uns / ingresos), 2)}";
                e14.Text = $"{Math.Round((uns / ttActivo), 2)}";


                decimal q = Math.Round((uns / ingresos) * 100, 2);
                decimal w = Math.Round((uns / ttActivo) * 100, 2);
                decimal r = Math.Round((uns / Tcapital) * 100, 2);
                decimal t = Math.Round((ingresos / ttActivo) * 100, 2);
                decimal y = Math.Round((ttActivo / Tcapital) * 100, 2);
                decimal u = Math.Round(((q / 100) * (t / 100) * (y / 100)) * 100, 2);
                // Dupont
                e15.Text = $"{q} %";
                e16.Text = $"{w} %";
                e17.Text = $"{r} %";
                e18.Text = $"{t} %";
                e19.Text = $"{y} %";
                e20.Text = $"{u} %";


            }
            else
            {
                MessageBox.Show("Porfavor seleccione 1 fila de la tabla balance y Esatdo");
            }


        }

        // Animacion boton 1
        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.Size = new Size(originalSizeBoton1.Width + zoomAmount, originalSizeBoton1.Height + zoomAmount);

            button1.Location = new Point(originalLocationBoton1.X - (zoomAmount / 2), originalLocationBoton1.Y - (zoomAmount / 2));

            //AplicarRegionCircular(button4);
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.Size = originalSizeBoton1;

            button1.Location = originalLocationBoton1;

            // AplicarRegionCircular(button4);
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



        // Metodos internos
        private void Clear()
        {

            //Estado
            e1.Text = "0.00";
            e2.Text = "0.00";
            e3.Text = "0.00";
            e4.Text = "0.00";
            e5.Text = "0.00";
            e6.Text = "0.00";
            e7.Text = "0.00";
            e8.Text = "0.00";
            e9.Text = "0.00";
            e10.Text = "0.00";
            e11.Text = "0.00";
            e12.Text = "0.00";

            e13.Text = "0.00";
            e14.Text = "0.00";
            e15.Text = "0.00 %";
            e17.Text = "0.00 %";
            e18.Text = "0.00 %";
            e19.Text = "0.00 %";
            e20.Text = "0.00 %";



        }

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
    }
}
