using Google.GenAI;
using Proyecto_finanzas.Balance_y_estado;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_finanzas.Origen
{
    public partial class FormOrigen : Form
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
        public FormOrigen()
        {
            InitializeComponent();
            balanceEstado = new BalanceEstado();

            //key para IA
            var GemKey = "AIzaSyDKn8aenUmgG0BBauHK-MEmFhfZuqL01XE";
            client = new Client(apiKey: GemKey);
        }

        private void FormOrigen_Load(object sender, EventArgs e)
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
        // Calcular
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 2 && dataGridView2.SelectedRows.Count == 2)
            {
                Clear();
                // variables balance
                //P1

                decimal caja = decimal.Parse(dataGridView1.SelectedRows[0].Cells[2].Value.ToString());
                decimal banco = decimal.Parse(dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
                decimal inventario = decimal.Parse(dataGridView1.SelectedRows[0].Cells[4].Value.ToString());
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

                decimal cajas = decimal.Parse(dataGridView1.SelectedRows[1].Cells[2].Value.ToString());
                decimal bancos = decimal.Parse(dataGridView1.SelectedRows[1].Cells[3].Value.ToString());
                decimal inventarios = decimal.Parse(dataGridView1.SelectedRows[1].Cells[4].Value.ToString());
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

                // Calculos
                decimal Caja = caja - cajas;
                if (Caja >= 0) { b1.Text = $"C$ {Math.Round(Caja, 2)}"; b33.Text = $"C$ {Math.Round(Caja, 2)}";}else { b17.Text = $"C$ {Math.Round(Caja * -1, 2)}"; b1.Text = $"C$ {Math.Round(Caja, 2)}"; }

                decimal Banco = banco - bancos;
                if (Banco >= 0) { b2.Text = $"C$ {Math.Round(Banco, 2)}"; b34.Text = $"C$ {Math.Round(Banco, 2)}"; } else { b18.Text = $"C$ {Math.Round(Banco * -1, 2)}"; b2.Text = $"C$ {Math.Round(Banco, 2)}"; }

                decimal Inventario = inventario - inventarios;
                if (Inventario >= 0) { b3.Text = $"C$ {Math.Round(Inventario, 2)}"; b35.Text = $"C$ {Math.Round(Inventario, 2)}"; } else { b19.Text = $"C$ {Math.Round(Inventario * -1, 2)}"; b3.Text = $"C$ {Math.Round(Inventario, 2)}"; }

                decimal TAC = activoCorriente- activoCorrientes;
                b4.Text = $"C$ {TAC}";
                decimal Maquinaria = maquinaria - maquinarias;
                if (Maquinaria >= 0) { b5.Text = $"C$ {Math.Round(Maquinaria, 2)}"; b37.Text = $"C$ {Math.Round(Maquinaria, 2)}"; } else { b21.Text = $"C$ {Math.Round(Maquinaria * -1, 2)}"; b5.Text = $"C$ {Math.Round(Maquinaria, 2)}"; }

                decimal Mobiliario = mobiliario - mobiliarios;
                if (Mobiliario >= 0) { b6.Text = $"C$ {Math.Round(Mobiliario, 2)}"; b38.Text = $"C$ {Math.Round(Mobiliario, 2)}"; } else { b22.Text = $"C$ {Math.Round(Mobiliario * -1, 2)}"; b6.Text = $"C$ {Math.Round(Mobiliario, 2)}"; }

                decimal TAF = activoFijo - activoFijos;
                b7.Text = $"C$ {TAF}";

                decimal TA = TAC + TAF;
                b8.Text = $"C$ {TA}";

                decimal Proveedores = proveedore - proveedores;
                if (Proveedores >= 0) { b9.Text = $"C$ {Math.Round(Proveedores, 2)}"; b25.Text = $"C$ {Math.Round(Proveedores, 2)}"; } else { b41.Text = $"C$ {Math.Round(Proveedores * -1, 2)}"; b9.Text = $"C$ {Math.Round(Proveedores, 2)}"; }

                decimal Impuestos = impxpagar - impxpagars;
                if (Impuestos >= 0) { b10.Text = $"C$ {Math.Round(Impuestos, 2)}"; b42.Text = $"C$ {Math.Round(Impuestos, 2)}"; } else { b26.Text = $"C$ {Math.Round(Impuestos * -1, 2)}"; b10.Text = $"C$ {Math.Round(Impuestos, 2)}"; }

                decimal CxP = cxp - cxps;
                if (CxP >= 0) { b11.Text = $"C$ {Math.Round(CxP, 2)}"; b27.Text = $"C$ {Math.Round(CxP, 2)}"; } else { b43.Text = $"C$ {Math.Round(CxP * -1, 2)}"; b11.Text = $"C$ {Math.Round(CxP, 2)}"; }

                decimal TP = Proveedores + Impuestos + CxP;
                b12.Text = $"C$ {Math.Round(TP, 2)}";

                decimal Utilidad = utilidades - utilidadess;
                if (Utilidad >= 0) { b13.Text = $"C$ {Math.Round(Utilidad, 2)}"; b29.Text = $"C$ {Math.Round(Utilidad, 2)}"; } else { b45.Text = $"C$ {Math.Round(Utilidad * -1, 2)}"; b13.Text = $"C$ {Math.Round(Utilidad, 2)}"; }

                decimal CAP = capital - capitals;
                if (CAP >= 0) { b14.Text = $"C$ {Math.Round(CAP, 2)}"; b30.Text = $"C$ {Math.Round(CAP, 2)}"; } else { b46.Text = $"C$ {Math.Round(CAP * -1, 2)}"; b14.Text = $"C$ {Math.Round(CAP, 2)}"; }

                decimal TC = CAP + Utilidad;
                b15.Text = $"C$ {Math.Round(TC, 2)}";

                decimal TCyP = TC + (TP * -1);
                b15.Text = $"C$ {Math.Round(TCyP, 2)}";



                decimal a1 = Convert.ToDecimal(b17.Text.Substring(2)) + Convert.ToDecimal(b18.Text.Substring(2));
                decimal a2 = Convert.ToDecimal(b19.Text.Substring(2)) + Convert.ToDecimal(b21.Text.Substring(2));
                decimal a3 = Convert.ToDecimal(b22.Text.Substring(2)) + Convert.ToDecimal(b25.Text.Substring(2));
                decimal a4 = Convert.ToDecimal(b26.Text.Substring(2)) + Convert.ToDecimal(b27.Text.Substring(2));
                decimal a5 = Convert.ToDecimal(b29.Text.Substring(2)) + Convert.ToDecimal(b30.Text.Substring(2));
                decimal R1 = (a1 + a2 + a3 + a4 + a5);

                r1.Text = $"C$ {Math.Round(R1, 2)}";

                decimal c1 = Convert.ToDecimal(b33.Text.Substring(2)) + Convert.ToDecimal(b34.Text.Substring(2));
                decimal c2 = Convert.ToDecimal(b35.Text.Substring(2)) + Convert.ToDecimal(b37.Text.Substring(2));
                decimal c3 = Convert.ToDecimal(b38.Text.Substring(2)) + Convert.ToDecimal(b41.Text.Substring(2));
                decimal c4 = Convert.ToDecimal(b42.Text.Substring(2)) + Convert.ToDecimal(b43.Text.Substring(2));
                decimal c5 = Convert.ToDecimal(b45.Text.Substring(2)) + Convert.ToDecimal(b46.Text.Substring(2));
                decimal R2 = (c1 + c2 + c3 + c4 + c5);

                r2.Text = $"C$ {Math.Round(R2, 2)}";


                // Estado

                //variables
                //P1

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

                decimal un = decimal.Parse(dataGridView2.SelectedRows[1].Cells[13].Value.ToString());

                // P2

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

                decimal uns = decimal.Parse(dataGridView2.SelectedRows[0].Cells[13].Value.ToString());

                // Calculos

                decimal Ingresos = ingresos - ingreso;
                if (Ingresos >= 0) { e1.Text = $"C$ {Math.Round(Ingresos, 2)}"; e13.Text = $"C$ {Math.Round(Ingresos, 2)}"; } else { e25.Text = $"C$ {Math.Round(Ingresos * -1, 2)}"; e1.Text = $"C$ {Math.Round(Ingresos, 2)}"; }

                decimal Costosp = costops - costop;
                if (Costosp >= 0) { e2.Text = $"C$ {Math.Round(Costosp, 2)}"; e14.Text = $"C$ {Math.Round(Costosp, 2)}"; } else { e26.Text = $"C$ {Math.Round(Costosp * -1, 2)}"; e2.Text = $"C$ {Math.Round(Costosp, 2)}"; }

                decimal Honorario = honorarios - honorario;
                if (Honorario >= 0) { e3.Text = $"C$ {Math.Round(Honorario, 2)}"; e27.Text = $"C$ {Math.Round(Honorario, 2)}"; } else { e15.Text = $"C$ {Math.Round(Honorario * -1, 2)}"; e3.Text = $"C$ {Math.Round(Honorario, 2)}"; }

                decimal CT = Costosp + Honorario;
                e4.Text = $"C$ {Math.Round(CT, 2)}";

                decimal Alquiler = alquilers - alquiler;
                if (Alquiler >= 0) { e5.Text = $"C$ {Math.Round(Alquiler, 2)}"; e17.Text = $"C$ {Math.Round(Alquiler, 2)}"; } else { e29.Text = $"C$ {Math.Round(Alquiler * -1, 2)}"; e5.Text = $"C$ {Math.Round(Alquiler, 2)}"; }

                decimal Luz = luzs - luz;
                if (Luz >= 0) { e6.Text = $"C$ {Math.Round(Luz, 2)}"; e30.Text = $"C$ {Math.Round(Luz, 2)}"; } else { e18.Text = $"C$ {Math.Round(Luz * -1, 2)}"; e6.Text = $"C$ {Math.Round(Luz, 2)}"; }

                decimal Agua = aguas - agua;
                if (Agua >= 0) { e7.Text = $"C$ {Math.Round(Agua, 2)}"; e31.Text = $"C$ {Math.Round(Agua, 2)}"; } else { e19.Text = $"C$ {Math.Round(Agua * -1, 2)}"; e7.Text = $"C$ {Math.Round(Agua, 2)}"; }

                decimal Internet = internets - internet;
                if (Internet >= 0) { e8.Text = $"C$ {Math.Round(Internet, 2)}"; e20.Text = $"C$ {Math.Round(Internet, 2)}"; } else { e32.Text = $"C$ {Math.Round(Internet * -1, 2)}"; e8.Text = $"C$ {Math.Round(Internet, 2)}"; }

                decimal IDA = alcaldias - alcaldia;
                if (Agua >= 0) { e9.Text = $"C$ {Math.Round(IDA, 2)}"; e33.Text = $"C$ {Math.Round(IDA, 2)}"; } else { e21.Text = $"C$ {Math.Round(IDA * -1, 2)}"; e9.Text = $"C$ {Math.Round(IDA, 2)}"; }

                decimal DGI = dgis - dgi;
                if (DGI >= 0) { e10.Text = $"C$ {Math.Round(DGI, 2)}"; e22.Text = $"C$ {Math.Round(DGI, 2)}"; } else { e34.Text = $"C$ {Math.Round(DGI * -1, 2)}"; e10.Text = $"C$ {Math.Round(DGI, 2)}"; }
                
                decimal TO = Alquiler + Luz + Agua + Internet + IDA + DGI;
                e11.Text = $"C$ {Math.Round(TO, 2)}";

                decimal UN = uns - un;
                if (UN >= 0) { e12.Text = $"C$ {Math.Round(UN, 2)}"; e24.Text = $"C$ {Math.Round(UN, 2)}"; } else { e36.Text = $"C$ {Math.Round(UN * -1, 2)}"; e12.Text = $"C$ {Math.Round(UN, 2)}"; }


                decimal d1 = Convert.ToDecimal(e13.Text.Substring(2)) + Convert.ToDecimal(e14.Text.Substring(2));
                decimal d2 = Convert.ToDecimal(e15.Text.Substring(2)) + Convert.ToDecimal(e17.Text.Substring(2));
                decimal d3 = Convert.ToDecimal(e18.Text.Substring(2)) + Convert.ToDecimal(e19.Text.Substring(2));
                decimal d4 = Convert.ToDecimal(e20.Text.Substring(2)) + Convert.ToDecimal(e21.Text.Substring(2));
                decimal d5 = Convert.ToDecimal(e22.Text.Substring(2)) + Convert.ToDecimal(e24.Text.Substring(2));

                r3.Text = $"C$ {d1 + d2 + d3 + d4 + d5}";

                decimal f1 = Convert.ToDecimal(e25.Text.Substring(2)) + Convert.ToDecimal(e26.Text.Substring(2));
                decimal f2 = Convert.ToDecimal(e27.Text.Substring(2)) + Convert.ToDecimal(e29.Text.Substring(2));
                decimal f3 = Convert.ToDecimal(e30.Text.Substring(2)) + Convert.ToDecimal(e31.Text.Substring(2));
                decimal f4 = Convert.ToDecimal(e32.Text.Substring(2)) + Convert.ToDecimal(e33.Text.Substring(2));
                decimal f5 = Convert.ToDecimal(e34.Text.Substring(2)) + Convert.ToDecimal(e36.Text.Substring(2));

                r4.Text = $"C$ {f1 + f2 + f3 + f4 + f5}";




            }
            else
            {
                MessageBox.Show("Porfavor seleccione 2 filas de la tabla balance y Esatdo");
            }
        }
        // Eliminar
        private void button3_Click(object sender, EventArgs e)
        {
            Clear();
        }
        // Analizar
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
                                            lo que analizaras seran los datos del analisis de origen y aplicacion que te proporcionare de 2 periodos diferentes, unicamente las cuentas importante. 
                                            pero si ves alguna que no mencione y deba ser analizada analizalo y Analizala. 
                                            ten en cuenta que hay datos faltantes y por eso hay inconsistencia en el estado. la barberia es una PYME.
                                            tambien ten en cuenta que hay cuentas que no se toman porque no cambian de un año a otro. 
                                            las utilidades se manejaron asi porque no sabemos como los duenos reinvierten el dinero o si se lo toman todo.";

                    string apliB = $@" Balance Aplicacion: Caja={b33.Text}, Banco={b34.Text}, Inventario={b35.Text}, Mobiliario={b38.Text}, Proveedores={b41.Text}, Total Aplicacion= {r2.Text} ";
                    string orgnB = $@" Balance G. Origen: Maquinas y equipo={b21.Text}, Cuentas por pagar={b27.Text}, Utilidad del ejercicio={b29.Text}, Total Origen={r1.Text} ";

                    string apliE = $@" Estado R. Aplicacion: Honorarios de barbero={e27.Text}, Luz={e30.Text}, Total Aplicacion={r4.Text}";
                    string orgnE = $@" Estado R. Origen: Servicios por corte={e13.Text}, Agua={e19.Text}, Utilidad neta={e24.Text}, Total Origen={r3.Text}";
                    
                    string prompt = inst1 + apliB + orgnB + apliE + orgnE + datosJson + datosJson2;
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
            //Balance
            b1.Text = "C$ 0.00";
            b2.Text = "C$ 0.00";
            b3.Text = "C$ 0.00";
            b4.Text = "C$ 0.00";
            b5.Text = "C$ 0.00";
            b6.Text = "C$ 0.00";
            b7.Text = "C$ 0.00";
            b8.Text = "C$ 0.00";
            b9.Text = "C$ 0.00";
            b10.Text = "C$ 0.00";
            b11.Text = "C$ 0.00";
            b12.Text = "C$ 0.00";
            b13.Text = "C$ 0.00";
            b14.Text = "C$ 0.00";
            b15.Text = "C$ 0.00";
            b15.Text = "C$ 0.00";
            b16.Text = "C$ 0.00";

            b17.Text = "C$ 0.00";
            b18.Text = "C$ 0.00";
            b19.Text = "C$ 0.00";
            b21.Text = "C$ 0.00";
            b22.Text = "C$ 0.00";
            b25.Text = "C$ 0.00";
            b26.Text = "C$ 0.00";
            b27.Text = "C$ 0.00";
            b29.Text = "C$ 0.00";
            b30.Text = "C$ 0.00";
            

            b33.Text = "C$ 0.00";
            b34.Text = "C$ 0.00";
            b35.Text = "C$ 0.00";
            b37.Text = "C$ 0.00";
            b38.Text = "C$ 0.00";
            b41.Text = "C$ 0.00";
            b42.Text = "C$ 0.00";
            b43.Text = "C$ 0.00";
            b45.Text = "C$ 0.00";
            b46.Text = "C$ 0.00";

            //Estado
            e1.Text = "C$ 0.00";
            e2.Text = "C$ 0.00";
            e3.Text = "C$ 0.00";
            e4.Text = "C$ 0.00";
            e5.Text = "C$ 0.00";
            e6.Text = "C$ 0.00";
            e7.Text = "C$ 0.00";
            e8.Text = "C$ 0.00";
            e9.Text = "C$ 0.00";
            e10.Text = "C$ 0.00";
            e11.Text = "C$ 0.00";
            e12.Text = "C$ 0.00";

            e13.Text = "C$ 0.00";
            e14.Text = "C$ 0.00";
            e15.Text = "C$ 0.00";
            e17.Text = "C$ 0.00";
            e18.Text = "C$ 0.00";
            e19.Text = "C$ 0.00";
            e20.Text = "C$ 0.00";
            e21.Text = "C$ 0.00";
            e22.Text = "C$ 0.00";
            e24.Text = "C$ 0.00";

            e25.Text = "C$ 0.00";
            e26.Text = "C$ 0.00";
            e27.Text = "C$ 0.00";
            e29.Text = "C$ 0.00";
            e30.Text = "C$ 0.00";
            e31.Text = "C$ 0.00";
            e32.Text = "C$ 0.00";
            e33.Text = "C$ 0.00";
            e34.Text = "C$ 0.00";
            e36.Text = "C$ 0.00";

            r1.Text = "C$ 0.00";
            r2.Text = "C$ 0.00";
            r3.Text = "C$ 0.00";
            r4.Text = "C$ 0.00";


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
