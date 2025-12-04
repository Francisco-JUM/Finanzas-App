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

namespace Proyecto_finanzas.Pronostico
{
    public partial class FormPronostico : Form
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
        public FormPronostico()
        {
            InitializeComponent();
            balanceEstado = new BalanceEstado();

            //key para IA
            var GemKey = "AIzaSyDKn8aenUmgG0BBauHK-MEmFhfZuqL01XE";
            client = new Client(apiKey: GemKey);
        }
        private void FormPronostico_Load(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 2 && dataGridView2.SelectedRows.Count == 2)
            {
                Clear();
                // Variables 
                // Balance general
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


                // Estado de resultados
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


                // Estado Proforma
                //Pronostico de servicios por dia
                decimal p1 = Math.Round(((ingreso / 200) / 360), 0);
                decimal p2 = Math.Round(((ingresos / 200) / 360), 0);
                decimal crecimiento = ((p2 - p1) / p1) + 1;
                decimal p3 = Math.Round((p2 * crecimiento), 0);
                decimal CBV = Math.Round((Tcostoss / ingresos), 4);
                decimal CO = Math.Round((Tgastoss / ingresos), 4);
                // Calculo
                decimal IngresoP3 = Math.Round((p3 * 200 * 360), 2);
                e1.Text = $"C$ {IngresoP3}";
                decimal CostopsP3 = Math.Round((IngresoP3 * 0.034m), 2);
                e2.Text = $"C$ {CostopsP3}";
                decimal HonorariosP3 = Math.Round((IngresoP3 * 0.5m), 2);
                e3.Text = $"C$ {HonorariosP3}";
                decimal TCostosP3 = CostopsP3 + HonorariosP3;
                e4.Text = $"C$ {TCostosP3}";

                decimal AlquilerP3 = Math.Round((alquilers + (alquilers * CO)), 2);
                e5.Text = $"C$ {AlquilerP3}";
                decimal LuzP3 = Math.Round((luzs + (luzs * CO)), 2);
                e6.Text = $"C$ {LuzP3}";
                decimal AguaP3 = Math.Round((aguas + (aguas * CO)), 2);
                e7.Text = $"C$ {AguaP3}";
                decimal InternetP3 = Math.Round((internets + (internets * CO)), 2);
                e8.Text = $"C$ {InternetP3}";
                decimal AlcaldiaP3 = Math.Round((alcaldias + (alcaldias * CO)), 2);
                e9.Text = $"C$ {AlcaldiaP3}";
                decimal DGIP3 = Math.Round((dgis + (dgis * CO)), 2);
                e10.Text = $"C$ {DGIP3}";
                decimal TGastosP3 = (AlquilerP3 + LuzP3 + AguaP3 + InternetP3 + AlcaldiaP3 + DGIP3);
                e11.Text = $"C$ {TGastosP3}";

                decimal UNP3 = (IngresoP3 - TCostosP3 - TGastosP3);
                e12.Text = $"C$ {UNP3}";

                // Flujo de efectivo
                // Balance
                decimal Caja = caja - cajas;
                b1.Text = $"C$ {Math.Round(Caja, 2)}";

                decimal Banco = banco - bancos;
                b2.Text = $"C$ {Math.Round(Banco, 2)}";

                decimal Inventario = inventario - inventarios;
                b3.Text = $"C$ {Math.Round(Inventario, 2)}";

                decimal TAC = activoCorriente - activoCorrientes;
                b4.Text = $"C$ {TAC}";
                decimal Maquinaria = maquinaria - maquinarias;
                b5.Text = $"C$ {Math.Round(Maquinaria, 2)}";

                decimal Mobiliario = mobiliario - mobiliarios;
                b6.Text = $"C$ {Math.Round(Mobiliario, 2)}";

                decimal TAF = activoFijo - activoFijos;
                b7.Text = $"C$ {TAF}";

                decimal TA = TAC + TAF;
                b8.Text = $"C$ {TA}";

                decimal Proveedores = proveedore - proveedores;
                b9.Text = $"C$ {Math.Round(Proveedores, 2)}";

                decimal Impuestos = impxpagar - impxpagars;
                b10.Text = $"C$ {Math.Round(Impuestos, 2)}";

                decimal CxP = cxp - cxps;
                b11.Text = $"C$ {Math.Round(CxP, 2)}";

                decimal TP = Proveedores + Impuestos + CxP;
                b12.Text = $"C$ {Math.Round(TP, 2)}";

                decimal Utilidad = utilidades - utilidadess;
                b13.Text = $"C$ {Math.Round(Utilidad, 2)}";

                decimal CAP = capital - capitals;
                b14.Text = $"C$ {Math.Round(CAP, 2)}";

                decimal TC = CAP + Utilidad;
                b15.Text = $"C$ {Math.Round(TC, 2)}";

                decimal TCyP = Tcyp - Tcyps;
                b16.Text = $"C$ {Math.Round(TCyP, 2)}";

                // Estado

                decimal Ingresos = ingresos - ingreso;
                e13.Text = $"C$ {Math.Round(Ingresos, 2)}";

                decimal Costosp = costops - costop;
                e14.Text = $"C$ {Math.Round(Costosp, 2)}";

                decimal Honorario = honorarios - honorario;
                e15.Text = $"C$ {Math.Round(Honorario, 2)}"; 

                decimal CT = Costosp + Honorario;
                e16.Text = $"C$ {Math.Round(CT, 2)}";

                decimal Alquiler = alquilers - alquiler;
                e17.Text = $"C$ {Math.Round(Alquiler, 2)}";

                decimal Luz = luzs - luz;
                e18.Text = $"C$ {Math.Round(Luz, 2)}";

                decimal Agua = aguas - agua;
                e19.Text = $"C$ {Math.Round(Agua, 2)}";

                decimal Internet = internets - internet;
                e20.Text = $"C$ {Math.Round(Internet, 2)}";

                decimal IDA = alcaldias - alcaldia;
                e21.Text = $"C$ {Math.Round(IDA, 2)}";

                decimal DGI = dgis - dgi;
                e22.Text = $"C$ {Math.Round(DGI, 2)}";
                decimal TO = Alquiler + Luz + Agua + Internet + IDA + DGI;
                e23.Text = $"C$ {Math.Round(TO, 2)}";

                decimal UN = uns - un;
                e24.Text = $"C$ {Math.Round(UN, 2)}";


                // Calculo de Flujo

                decimal Utilidad1 = Utilidad;
                a1.Text = $"C$ {Utilidad1}";

                decimal GeneracionB = Utilidad1;
                a2.Text = $"C$ {GeneracionB}";

                decimal IncrementoI = Inventario;
                a3.Text = $"C$ {IncrementoI}";

                decimal DismProv = Proveedores * -1;
                a4.Text = $"C$ {DismProv}";

                decimal RecGen = GeneracionB - IncrementoI - DismProv;
                a5.Text = $"C$ {RecGen}";

                decimal AumentoPrest = CxP;
                a6.Text = $"C$ {AumentoPrest}";

                decimal RecUt = AumentoPrest;
                a7.Text = $"C$ {RecUt}";

                decimal AdquisicionesF = TAF;
                a8.Text = $"C$ {AdquisicionesF}";

                decimal RecUti = - AdquisicionesF;
                a9.Text = $"C$ {RecUti}";

                decimal ADEfec = RecGen + RecUt + RecUti;
                a10.Text = $"C$ {ADEfec}";

                decimal EfectivoInicio = cajas + bancos;
                a11.Text = $"C$ {EfectivoInicio}";

                decimal EfectivoFinal = ADEfec + EfectivoInicio;
                a12.Text = $"C$ {EfectivoFinal}";



            }
            else
            {
                MessageBox.Show("Porfavor seleccione 2 filas de la tabla balance y Esatdo");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 2 && dataGridView2.SelectedRows.Count == 2 && b1.Text != "C$ 0.00")
            {
                try
                {
                    DateTime periodo2 = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells[1].Value);

                    // 1. Obtén los datos de la fila como JSON limpio.
                    string datosJson = ObtenerJsonDeFilaSeleccionada(dataGridView1);
                    string datosJson2 = ObtenerJsonDeFilaSeleccionada(dataGridView2);


                    // 2. Define tu INSTRUCCIÓN (el prompt) por separado.
                    string inst1 = $@"Te pasare en formato json El balance y estado de la barberia 'The society barber shop' usalos unicamente como referencia.
                                            Lo que quiero que analizes seran el flujo de efectivo de mi empresa y un Estado de resultado proforma para el siguiente periodo.";

                    string FE = $@"Actividades del F.E. 1. Operacion: Utilidad(Perdida)Neta ={a1.Text}, Generacion bruta de recursos={a2.Text}, Incremento de inventario={a3.Text}, Incremento de proveedores={a4.Text}, Recursos generados por la operacion={a5.Text}. 
                                2. Financiamiento: Aumento de prestamo bancario={a6.Text}, Recursos usados en actividad de financiamiento={a7.Text}.
                                3. Inversion: Adquisicion de Act.Fijo= {a8.Text}, Rec. utilizados en Actividad de inversion:{a9.Text}.
                                Aumento(Disminucion) de efectivo del ejercicio={a10.Text}, Efectivo al inicio del ejercicio={a11.Text}, Ejercicio al final del ejercicio{a12.Text}
                                si te fijas el 'Ejercicio al final del ejercicio' debe ser igual a la suma de caja y banco en el periodo={periodo2.ToShortDateString()} ";

                    string PE = $@"Estado de resultado proforma, se estima que para el periodo 2025 se realizen 10 cortes al dia, con un precio de 200 cada uno durante 360 dias. 
                                        que el incremento de los gastos por servicio sera de 53.39% y costos de operacion de 21.86%. teniendo en cuenta estos datos tenemos que para el siguiente periodo el estado sera:
                                        ventas: Ingresos por corte={e1.Text}. 
                                        Costos: Costo de productos={e2.Text}, Honorarios de barbero={e3.Text}, Total costos={e4.Text}.
                                        Gastos: Alquiler={e5.Text}, Luz={e6.Text}, Agua={e7.Text}, Internet={e8.Text}, aimpuesto de alcaldia={e9.Text}, Impuesto DGI={e10.Text}, Total Gastos de operacion={e11.Text}.
                                        Utilidad Neta={e12.Text}";

                    string prompt = inst1 + FE + PE + datosJson + datosJson2;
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

            a1.Text = "C$ 0.00";
            a2.Text = "C$ 0.00";
            a3.Text = "C$ 0.00";
            a4.Text = "C$ 0.00";
            a5.Text = "C$ 0.00";
            a6.Text = "C$ 0.00";
            a7.Text = "C$ 0.00";
            a8.Text = "C$ 0.00";
            a9.Text = "C$ 0.00";
            a10.Text = "C$ 0.00";
            a11.Text = "C$ 0.00";
            a12.Text = "C$ 0.00";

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
            e16.Text = "C$ 0.00";
            e17.Text = "C$ 0.00";
            e18.Text = "C$ 0.00";
            e19.Text = "C$ 0.00";
            e20.Text = "C$ 0.00";
            e21.Text = "C$ 0.00";
            e22.Text = "C$ 0.00";
            e23.Text = "C$ 0.00";
            e24.Text = "C$ 0.00";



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
