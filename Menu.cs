using Proyecto_finanzas.Analisis;
using Proyecto_finanzas.Balance_y_estado;
using Proyecto_finanzas.Origen;
using Proyecto_finanzas.Pronostico;
using Proyecto_finanzas.Razones;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Proyecto_finanzas
{
    public partial class Menu : Form
    {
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
        // B5
        private Size originalSizeBoton5;
        private Point originalLocationBoton5;

        private int zoomAmount = 20;

        // form
        private System.Windows.Forms.Timer timerAnimacion;
        private Form formActivo; // Para saber cuál estamos moviendo
        private const int VELOCIDAD_ANIMACION = 200;
        public Menu()
        {
            InitializeComponent();

            timerAnimacion = new System.Windows.Forms.Timer();
            timerAnimacion.Interval = 1; // Se ejecuta cada 10ms
            timerAnimacion.Tick += TimerAnimacion_Tick;
        }

        private void Menu_Load(object sender, EventArgs e)
        {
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

            // Boton 5
            originalSizeBoton5 = button5.Size;
            originalLocationBoton5 = button5.Location;

            //AplicarRegionCircular(button4);

            button4.MouseEnter += new EventHandler(button4_MouseEnter);
            button4.MouseLeave += new EventHandler(button4_MouseLeave);

            AbrirFormEnPanelSinAnimar(new FormBalanceEstado());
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

        }

        private void button5_MouseLeave(object sender, EventArgs e)
        {
            button5.Size = originalSizeBoton5;

            button5.Location = originalLocationBoton5;
        }

        // Abrir Forms en paneles
        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormEnPanel(new FormBalanceEstado());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormEnPanel(new FormAnalisis());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirFormEnPanel(new FormOrigen());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AbrirFormEnPanel(new FormRazones());
        }
        private void button5_Click(object sender, EventArgs e)
        {
            AbrirFormEnPanel(new FormPronostico());
        }






        // Metodos internos
        private void AbrirFormEnPanel(Form formHijo)
        {
            // 1. Limpieza normal
            if (this.panelContenedor.Controls.Count > 0)
                this.panelContenedor.Controls[0].Dispose();
            this.panelContenedor.Controls.Clear();

            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;

            // --- CAMBIO CLAVE: CONFIGURACIÓN INICIAL ---
            // 1. Lo pegamos a la izquierda
            formHijo.Dock = DockStyle.Left;

            // 2. Le damos ancho 0 para que empiece "cerrado"
            formHijo.Width = 0;

            // 3. Aseguramos que se vea la altura completa
            formHijo.Height = this.panelContenedor.Height;

            this.panelContenedor.Controls.Add(formHijo);
            this.panelContenedor.Tag = formHijo;
            formHijo.Show();

            // Iniciamos animación
            formActivo = formHijo;
            timerAnimacion.Start();
        }

        private void TimerAnimacion_Tick(object sender, EventArgs e)
        {
            if (formActivo == null)
            {
                timerAnimacion.Stop();
                return;
            }

            // Aumentamos el ancho del formulario (Efecto persiana)
            // Puedes aumentar el 30 si quieres que vaya más rápido
            formActivo.Width += VELOCIDAD_ANIMACION;

            // Verificamos si ya llenó el panel
            if (formActivo.Width >= this.panelContenedor.Width)
            {
                timerAnimacion.Stop();

                // Aseguramos que llene todo perfectamente al final
                formActivo.Dock = DockStyle.Fill;
            }
        }

        private void AbrirFormEnPanelSinAnimar(Form formHijo)
        {
            // 1. Limpia el panel
            // Si ya hay un formulario abierto, lo cerramos y eliminamos
            if (this.panelContenedor.Controls.Count > 0)
            {
                this.panelContenedor.Controls[0].Dispose(); // Cierra el form anterior
            }
            this.panelContenedor.Controls.Clear(); // Limpia los controles


            // 2. Configura el formulario hijo

            // ESTA ES LA LÍNEA MÁGICA
            // Le dice al formulario que no es un formulario "de nivel superior"
            // (es decir, que puede ser contenido por otro control)
            formHijo.TopLevel = false;

            // Quita los bordes (aunque ya lo hicimos en el diseñador)
            formHijo.FormBorderStyle = FormBorderStyle.None;

            // Hace que el formulario hijo llene todo el panel contenedor
            formHijo.Dock = DockStyle.Fill;

            // 3. Agrega el formulario hijo al panel
            this.panelContenedor.Controls.Add(formHijo);
            this.panelContenedor.Tag = formHijo; // Opcional: guarda una referencia

            // 4. Muestra el formulario
            formHijo.Show();
        }

        
    }
}
