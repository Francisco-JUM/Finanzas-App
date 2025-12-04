using Google.GenAI;
using Proyecto_finanzas.Balance_y_estado;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_finanzas.Analisis
{
    public partial class FormAnalisis : Form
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
        // Balance class
        private BalanceEstado balanceEstado;

        //IA
        private Client client;


        public FormAnalisis()
        {
            InitializeComponent();
            balanceEstado = new BalanceEstado();

            //key para IA
            var GemKey = "AIzaSyDKn8aenUmgG0BBauHK-MEmFhfZuqL01XE";
            client = new Client(apiKey: GemKey);

        }
        private void FormAnalisis_Load(object sender, EventArgs e)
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
        //Calcular
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 2 && dataGridView2.SelectedRows.Count == 2)
            {
                // variables balance
                //P1
                DateTime periodo1 = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells[1].Value);

                decimal caja = decimal.Parse(dataGridView1.SelectedRows[0].Cells[2].Value.ToString());
                decimal banco = decimal.Parse(dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
                decimal Inventario = decimal.Parse(dataGridView1.SelectedRows[0].Cells[4].Value.ToString());
                decimal activoCorriente = decimal.Parse(dataGridView1.SelectedRows[0].Cells[5].Value.ToString());

                decimal maquinaria = decimal.Parse(dataGridView1.SelectedRows[0].Cells[6].Value.ToString());
                decimal mobiliario = decimal.Parse(dataGridView1.SelectedRows[0].Cells[7].Value.ToString());
                decimal activoFijo = decimal.Parse(dataGridView1.SelectedRows[0].Cells[8].Value.ToString());
                decimal ttActivo = decimal.Parse(dataGridView1.SelectedRows[0].Cells[9].Value.ToString());

                decimal proveedore = decimal.Parse(dataGridView1.SelectedRows[0].Cells[10].Value.ToString());
                decimal impxpagar = decimal.Parse(dataGridView1.SelectedRows[0].Cells[11].Value.ToString());
                decimal cxp = decimal.Parse(dataGridView1.SelectedRows[0].Cells[12].Value.ToString());
                decimal Tpasivo = decimal.Parse(dataGridView1.SelectedRows[0].Cells[13].Value.ToString());

                decimal utilidades = decimal.Parse(dataGridView1.SelectedRows[0].Cells[14].Value.ToString());
                decimal capital = decimal.Parse(dataGridView1.SelectedRows[0].Cells[15].Value.ToString());
                decimal Tcapital = decimal.Parse(dataGridView1.SelectedRows[0].Cells[16].Value.ToString());
                decimal Tcyp = decimal.Parse(dataGridView1.SelectedRows[0].Cells[17].Value.ToString());
                // P2
                DateTime periodo2 = Convert.ToDateTime(dataGridView1.SelectedRows[1].Cells[1].Value);

                decimal cajas = decimal.Parse(dataGridView1.SelectedRows[1].Cells[2].Value.ToString());
                decimal bancos = decimal.Parse(dataGridView1.SelectedRows[1].Cells[3].Value.ToString());
                decimal Inventarios = decimal.Parse(dataGridView1.SelectedRows[1].Cells[4].Value.ToString());
                decimal activoCorrientes = decimal.Parse(dataGridView1.SelectedRows[1].Cells[5].Value.ToString());

                decimal maquinarias = decimal.Parse(dataGridView1.SelectedRows[1].Cells[6].Value.ToString());
                decimal mobiliarios = decimal.Parse(dataGridView1.SelectedRows[1].Cells[7].Value.ToString());
                decimal activoFijos = decimal.Parse(dataGridView1.SelectedRows[1].Cells[8].Value.ToString());
                decimal ttActivos = decimal.Parse(dataGridView1.SelectedRows[1].Cells[9].Value.ToString());

                decimal proveedores = decimal.Parse(dataGridView1.SelectedRows[1].Cells[10].Value.ToString());
                decimal impxpagars = decimal.Parse(dataGridView1.SelectedRows[1].Cells[11].Value.ToString());
                decimal cxps = decimal.Parse(dataGridView1.SelectedRows[1].Cells[12].Value.ToString());
                decimal Tpasivos = decimal.Parse(dataGridView1.SelectedRows[1].Cells[13].Value.ToString());

                decimal utilidadess = decimal.Parse(dataGridView1.SelectedRows[1].Cells[14].Value.ToString());
                decimal capitals = decimal.Parse(dataGridView1.SelectedRows[1].Cells[15].Value.ToString());
                decimal Tcapitals = decimal.Parse(dataGridView1.SelectedRows[1].Cells[16].Value.ToString());
                decimal Tcyps = decimal.Parse(dataGridView1.SelectedRows[1].Cells[17].Value.ToString());

                // An. Vertical balance periodo 1
                label93.Text = $"{periodo1.ToShortDateString()}";

                b17.Text = $"{Math.Round(((caja / ttActivo) * 100), 2)} %";
                b18.Text = $"{Math.Round(((banco / ttActivo) * 100), 2)} %";
                b19.Text = $"{Math.Round(((Inventario / ttActivo) * 100), 2)} %";
                b20.Text = $"{Math.Round(((activoCorriente / ttActivo) * 100), 2)} %";

                b21.Text = $"{Math.Round(((maquinaria / ttActivo) * 100), 2)} %";
                b22.Text = $"{Math.Round(((mobiliario / ttActivo) * 100), 2)} %";
                b23.Text = $"{Math.Round(((activoFijo / ttActivo) * 100), 2)} %";
                b24.Text = $"{Math.Round(((ttActivo / ttActivo) * 100), 2)} %";

                b25.Text = $"{Math.Round(((proveedore / ttActivo) * 100), 2)} %";
                b26.Text = $"{Math.Round(((impxpagar / ttActivo) * 100), 2)} %";
                b27.Text = $"{Math.Round(((cxp / ttActivo) * 100), 2)} %";
                b28.Text = $"{Math.Round(((Tpasivo / ttActivo) * 100), 2)} %";

                b29.Text = $"{Math.Round(((utilidades / ttActivo) * 100), 2)} %";
                b30.Text = $"{Math.Round(((capital / ttActivo) * 100), 2)} %";
                b31.Text = $"{Math.Round(((Tcapital / ttActivo) * 100), 2)} %";
                b32.Text = $"{Math.Round(((Tcyp / ttActivo) * 100), 2)} %";

                // An. Vertical balance periodo 2
                label94.Text = $"{periodo2.ToShortDateString()}";

                b1.Text = $"{Math.Round(((cajas / ttActivos) * 100), 2)} %";
                b2.Text = $"{Math.Round(((bancos / ttActivos) * 100), 2)} %";
                b3.Text = $"{Math.Round(((Inventarios / ttActivos) * 100), 2)} %";
                b4.Text = $"{Math.Round(((activoCorrientes / ttActivos) * 100), 2)} %";

                b5.Text = $"{Math.Round(((maquinarias / ttActivos) * 100), 2)} %";
                b6.Text = $"{Math.Round(((mobiliarios / ttActivos) * 100), 2)} %";
                b7.Text = $"{Math.Round(((activoFijos / ttActivos) * 100), 2)} %";
                b8.Text = $"{Math.Round(((ttActivos / ttActivos) * 100), 2)} %";

                b9.Text = $"{Math.Round(((proveedores / ttActivos) * 100), 2)} %";
                b10.Text = $"{Math.Round(((impxpagars / ttActivos) * 100), 2)} %";
                b11.Text = $"{Math.Round(((cxps / ttActivos) * 100), 2)} %";
                b12.Text = $"{Math.Round(((Tpasivos / ttActivos) * 100), 2)} %";

                b13.Text = $"{Math.Round(((utilidadess / ttActivos) * 100), 2)} %";
                b14.Text = $"{Math.Round(((capitals / ttActivos) * 100), 2)} %";
                b15.Text = $"{Math.Round(((Tcapitals / ttActivos) * 100), 2)} %";
                b16.Text = $"{Math.Round(((Tcyps / ttActivos) * 100), 2)} %";

                // An. Horizontal

                label95.Text = $"{periodo1.ToShortDateString()}";

                b33.Text = $"{Math.Round((((caja / cajas) - 1) * 100), 2)} %";
                b34.Text = $"{Math.Round((((banco / bancos) - 1) * 100), 2)} %";
                b35.Text = $"{Math.Round((((Inventario / Inventarios) - 1) * 100), 2)} %";
                b36.Text = $"{Math.Round((((activoCorriente / activoCorrientes) - 1) * 100), 2)} %";

                b37.Text = $"{Math.Round((((maquinaria / maquinarias) - 1) * 100), 2)} %";
                b38.Text = $"{Math.Round((((mobiliario / mobiliarios) - 1) * 100), 2)} %";
                b39.Text = $"{Math.Round((((activoFijo / activoFijos) - 1) * 100), 2)} %";
                b40.Text = $"{Math.Round((((ttActivo / ttActivos) - 1) * 100), 2)} %";

                b41.Text = $"{Math.Round((((proveedore / proveedores) - 1) * 100), 2)} %";
                b42.Text = $"{Math.Round((((impxpagar / impxpagars) - 1) * 100), 2)} %";
                b43.Text = $"{Math.Round((((cxp / cxps) - 1) * 100), 2)} %";
                b44.Text = $"{Math.Round((((Tpasivo / Tpasivos) - 1) * 100), 2)} %";

                b45.Text = $"{Math.Round((((utilidades / utilidadess) - 1) * 100), 2)} %";
                b46.Text = $"{Math.Round((((capital / capitals) - 1) * 100), 2)} %";
                b47.Text = $"{Math.Round((((Tcapital / Tcapitals) - 1) * 100), 2)} %";
                b48.Text = $"{Math.Round((((Tcyp / Tcyps) - 1) * 100), 2)} %";

                // Estado

                //variables
                //P1
                DateTime periodo1s = Convert.ToDateTime(dataGridView2.SelectedRows[1].Cells[1].Value);

                decimal ingreso = decimal.Parse(dataGridView2.SelectedRows[1].Cells[2].Value.ToString());

                decimal costop = decimal.Parse(dataGridView2.SelectedRows[1].Cells[3].Value.ToString());
                decimal honorario = decimal.Parse(dataGridView2.SelectedRows[1].Cells[4].Value.ToString());
                decimal Tcostos = decimal.Parse(dataGridView2.SelectedRows[1].Cells[5].Value.ToString());

                decimal alquiler = decimal.Parse(dataGridView2.SelectedRows[1].Cells[6].Value.ToString());
                decimal luz = decimal.Parse(dataGridView2.SelectedRows[1].Cells[7].Value.ToString());
                decimal agua = decimal.Parse(dataGridView2.SelectedRows[1].Cells[8].Value.ToString());
                decimal internet = decimal.Parse(dataGridView2.SelectedRows[1].Cells[9].Value.ToString());
                decimal alcaldia = decimal.Parse(dataGridView2.SelectedRows[1].Cells[10].Value.ToString());
                decimal dgi = decimal.Parse(dataGridView2.SelectedRows[1].Cells[11].Value.ToString());
                decimal Tgastos = decimal.Parse(dataGridView2.SelectedRows[1].Cells[12].Value.ToString());

                decimal utilidad = decimal.Parse(dataGridView2.SelectedRows[1].Cells[13].Value.ToString());

                // P2
                DateTime periodo2s = Convert.ToDateTime(dataGridView2.SelectedRows[0].Cells[1].Value);

                decimal ingresos = decimal.Parse(dataGridView2.SelectedRows[0].Cells[2].Value.ToString());

                decimal costops = decimal.Parse(dataGridView2.SelectedRows[0].Cells[3].Value.ToString());
                decimal honorarios = decimal.Parse(dataGridView2.SelectedRows[0].Cells[4].Value.ToString());
                decimal Tcostoss = decimal.Parse(dataGridView2.SelectedRows[0].Cells[5].Value.ToString());

                decimal alquilers = decimal.Parse(dataGridView2.SelectedRows[0].Cells[6].Value.ToString());
                decimal luzs = decimal.Parse(dataGridView2.SelectedRows[0].Cells[7].Value.ToString());
                decimal aguas = decimal.Parse(dataGridView2.SelectedRows[0].Cells[8].Value.ToString());
                decimal internets = decimal.Parse(dataGridView2.SelectedRows[0].Cells[9].Value.ToString());
                decimal alcaldias = decimal.Parse(dataGridView2.SelectedRows[0].Cells[10].Value.ToString());
                decimal dgis = decimal.Parse(dataGridView2.SelectedRows[0].Cells[11].Value.ToString());
                decimal Tgastoss = decimal.Parse(dataGridView2.SelectedRows[0].Cells[12].Value.ToString());

                decimal utilidads = decimal.Parse(dataGridView2.SelectedRows[0].Cells[13].Value.ToString());

                // An. vertical periodo 1
                label156.Text = periodo1s.ToShortDateString();

                e1.Text = $"{Math.Round(((ingreso / ingreso) * 100), 2)} %";

                e2.Text = $"{Math.Round(((costop / ingreso) * 100), 2)} %";
                e3.Text = $"{Math.Round(((honorario / ingreso) * 100), 2)} %";
                e4.Text = $"{Math.Round(((Tcostos / ingreso) * 100), 2)} %";

                e5.Text = $"{Math.Round(((alquiler / ingreso) * 100), 2)} %";
                e6.Text = $"{Math.Round(((luz / ingreso) * 100), 2)} %";
                e7.Text = $"{Math.Round(((agua / ingreso) * 100), 2)} %";
                e8.Text = $"{Math.Round(((internet / ingreso) * 100), 2)} %";
                e9.Text = $"{Math.Round(((alcaldia / ingreso) * 100), 2)} %";
                e10.Text = $"{Math.Round(((dgi / ingreso) * 100), 2)} %";
                e11.Text = $"{Math.Round(((Tgastos / ingreso) * 100), 2)} %";

                e12.Text = $"{Math.Round(((utilidad / ingreso) * 100), 2)} %";

                // An. Vertical periodo 2

                label157.Text = periodo2s.ToShortDateString();

                e13.Text = $"{Math.Round(((ingresos / ingresos) * 100), 2)} %";

                e14.Text = $"{Math.Round(((costops / ingresos) * 100), 2)} %";
                e15.Text = $"{Math.Round(((honorarios / ingresos) * 100), 2)} %";
                e16.Text = $"{Math.Round(((Tcostoss / ingresos) * 100), 2)} %";

                e17.Text = $"{Math.Round(((alquilers / ingresos) * 100), 2)} %";
                e18.Text = $"{Math.Round(((luzs / ingresos) * 100), 2)} %";
                e19.Text = $"{Math.Round(((aguas / ingresos) * 100), 2)} %";
                e20.Text = $"{Math.Round(((internets / ingresos) * 100), 2)} %";
                e21.Text = $"{Math.Round(((alcaldias / ingresos) * 100), 2)} %";
                e22.Text = $"{Math.Round(((dgis / ingresos) * 100), 2)} %";
                e23.Text = $"{Math.Round(((Tgastoss / ingresos) * 100), 2)} %";

                e24.Text = $"{Math.Round(((utilidads / ingresos) * 100), 2)} %";

                // An. Horizontal 

                label158.Text = periodo2s.ToShortDateString();

                e25.Text = $"{Math.Round((((ingresos / ingreso) - 1) * 100), 2)} %";

                e26.Text = $"{Math.Round((((costops / costop) - 1) * 100), 2)} %";
                e27.Text = $"{Math.Round((((honorarios / honorario) - 1) * 100), 2)} %";
                e28.Text = $"{Math.Round((((Tcostoss / Tcostos) - 1) * 100), 2)} %";

                e29.Text = $"{Math.Round((((alquilers / alquiler) - 1) * 100), 2)} %";
                e30.Text = $"{Math.Round((((luzs / luz) - 1) * 100), 2)} %";
                e31.Text = $"{Math.Round((((aguas / agua) - 1) * 100), 2)} %";
                e32.Text = $"{Math.Round((((internets / internet) - 1) * 100), 2)} %";
                e33.Text = $"{Math.Round((((alcaldias / alcaldia) - 1) * 100), 2)} %";
                e34.Text = $"{Math.Round((((dgis / dgi) - 1) * 100), 2)} %";
                e35.Text = $"{Math.Round((((Tgastoss / Tgastos) - 1) * 100), 2)} %";

                e36.Text = $"{Math.Round((((utilidads / utilidad) - 1) * 100), 2)} %";


            }
            else
            {
                MessageBox.Show("Porfavor seleccione 2 filas de la tabla balance y Esatdo");
            }
            

        }
        //Analizar
        private async void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 2 && dataGridView2.SelectedRows.Count == 2 && b1.Text != "0.00 %")
            {
                try
                {

                    // 1. Obtén los datos de la fila como JSON limpio.
                    string datosJson = ObtenerJsonDeFilaSeleccionada(dataGridView1);
                    string datosJson2 = ObtenerJsonDeFilaSeleccionada(dataGridView2);


                    // 2. Define tu INSTRUCCIÓN (el prompt) por separado.
                    string inst1 = $@"Te pasare en formato json El balance y estado de la barberia 'The society barber shop' usalos unicamente como referencia.
                                            lo que analizaras seran los datos de analisis vertical y horizontal que te proporcionare de 2 periodos diferentes, unicamente las cuentas importante. 
                                            pero si ves alguna que no mencione y deba ser analizada analizalo y dimelo.";
                    string inst2 = $@" A.H Balance G. periodo{label94.Text}, Activos corrientes={b4.Text}, Activos Fijos={b7.Text}, Total Activo={b8.Text}, Total pasivos={b12.Text}, Total Capital={b15.Text}";
                    string inst3 = $@" A.H Balance G. periodo{label93.Text}, Activos corrientes={b20.Text}, Activos Fijos={b23.Text}, Total Activo={b24.Text}, Total pasivos={b28.Text}, Total Capital={b31.Text}";
                    string inst4 = $@" A.V Balance G. periodo{label95.Text}, Activos corrientes={b36.Text}, Activos Fijos={b39.Text}, Total Activo={b40.Text}, Total pasivos={b44.Text}, Total Capital={b47.Text}";

                    string est1  = $@" A.H Estado R. periodo:{label156.Text}, Ingresos por servicio={e1.Text}, Total Costos de servicio={e4.Text}, Gastos Operativos={e11.Text}, Utilidad={e12.Text} ";
                    string est2  = $@" A.H Estado R. periodo:{label157.Text}, Ingresos por servicio={e13.Text}, Total Costos de servicio={e16.Text}, Gastos Operativos={e23.Text}, Utilidad={e24.Text} ";
                    string est3  = $@" A.V Estado R. periodo:{label158.Text}, Ingresos por servicio={e25.Text}, Total Costos de servicio={e28.Text}, Gastos Operativos={e35.Text}, Utilidad={e36.Text} ";

                    string prompt = inst1 + inst2 + inst3 + inst4 + est1 + est2 + est3 + datosJson + datosJson2;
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
                MessageBox.Show("Porfavor seleccione 2 filas de la tabla balance y estado, calcule el analisis");
            }
        }

        //Eliminar
        private void button3_Click(object sender, EventArgs e)
        {
            Clear();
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

        // metodos internos
        private void Clear()
        {
            //Balance
            b1.Text = "0.00 %";
            b2.Text = "0.00 %";
            b3.Text = "0.00 %";
            b4.Text = "0.00 %";
            b5.Text = "0.00 %";
            b6.Text = "0.00 %";
            b7.Text = "0.00 %";
            b8.Text = "0.00 %";
            b9.Text = "0.00 %";
            b10.Text = "0.00 %";
            b11.Text = "0.00 %";
            b12.Text = "0.00 %";
            b13.Text = "0.00 %";
            b14.Text = "0.00 %";
            b15.Text = "0.00 %";
            b16.Text = "0.00 %";

            b17.Text = "0.00 %";
            b18.Text = "0.00 %";
            b19.Text = "0.00 %";
            b20.Text = "0.00 %";
            b21.Text = "0.00 %";
            b22.Text = "0.00 %";
            b23.Text = "0.00 %";
            b24.Text = "0.00 %";
            b25.Text = "0.00 %";
            b26.Text = "0.00 %";
            b27.Text = "0.00 %";
            b28.Text = "0.00 %";
            b29.Text = "0.00 %";
            b30.Text = "0.00 %";
            b31.Text = "0.00 %";
            b32.Text = "0.00 %";

            b33.Text = "0.00 %";
            b34.Text = "0.00 %";
            b35.Text = "0.00 %";
            b36.Text = "0.00 %";
            b37.Text = "0.00 %";
            b38.Text = "0.00 %";
            b39.Text = "0.00 %";
            b40.Text = "0.00 %";
            b41.Text = "0.00 %";
            b42.Text = "0.00 %";
            b43.Text = "0.00 %";
            b44.Text = "0.00 %";
            b45.Text = "0.00 %";
            b46.Text = "0.00 %";
            b47.Text = "0.00 %";
            b48.Text = "0.00 %";

            //Estado
            e1.Text = "0.00 %";
            e2.Text = "0.00 %";
            e3.Text = "0.00 %";
            e4.Text = "0.00 %";
            e5.Text = "0.00 %";
            e6.Text = "0.00 %";
            e7.Text = "0.00 %";
            e8.Text = "0.00 %";
            e9.Text = "0.00 %";
            e10.Text = "0.00 %";
            e11.Text = "0.00 %";
            e12.Text = "0.00 %";

            e13.Text = "0.00 %";
            e14.Text = "0.00 %";
            e15.Text = "0.00 %";
            e16.Text = "0.00 %";
            e17.Text = "0.00 %";
            e18.Text = "0.00 %";
            e19.Text = "0.00 %";
            e20.Text = "0.00 %";
            e21.Text = "0.00 %";
            e22.Text = "0.00 %";
            e23.Text = "0.00 %";
            e24.Text = "0.00 %";

            e25.Text = "0.00 %";
            e26.Text = "0.00 %";
            e27.Text = "0.00 %";
            e28.Text = "0.00 %";
            e29.Text = "0.00 %";
            e30.Text = "0.00 %";
            e31.Text = "0.00 %";
            e32.Text = "0.00 %";
            e33.Text = "0.00 %";
            e34.Text = "0.00 %";
            e35.Text = "0.00 %";
            e36.Text = "0.00 %";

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
