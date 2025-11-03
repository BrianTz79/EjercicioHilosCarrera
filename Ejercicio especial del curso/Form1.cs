using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;

namespace Ejercicio_especial_del_curso
{
    //Tellez Escobar Brian Guadalupe
    //C21211400
    //02/11/2025

    //Problema 2
    //Carrera de personajes

    public partial class Form1 : Form
    {
        // Hilos para cada corredor
        private Thread Corredor1;
        private Thread Corredor2;
        private Thread Corredor3;

        // Instancias de corredores
        private Corredor corredor1;
        private Corredor corredor2;
        private Corredor corredor3;

        // Posiciones iniciales de los corredores
        private Point posicionInicialCorredor1;
        private Point posicionInicialCorredor2;
        private Point posicionInicialCorredor3;

        private Stopwatch cronometro = new Stopwatch(); // Cronómetro para medir el tiempo de la carrera
        private bool carreraFin = false; // Indica si la carrera ha terminado

        public Form1()
        {
            InitializeComponent();

            // Configuración de los PictureBox para que haya transparencia en los gifs usados de las corredoras
            pbCorredor1.Parent = pbFondo;
            pbCorredor2.Parent = pbFondo;
            pbCorredor3.Parent = pbFondo;
            pbMeta.Parent = pbFondo; // Este es el pb de la meta igualmente para que su fondo sea transparente

            // Establecer el fondo transparente
            pbCorredor1.BackColor = Color.Transparent;
            pbCorredor2.BackColor = Color.Transparent;
            pbCorredor3.BackColor = Color.Transparent;
            pbMeta.BackColor = Color.Transparent;

            // Personajes adicionales en el fondo (estan en las gradas) e igualmente se configura su transparencia para que se vean bien
            pbHacha.Parent = pbFondo;
            pbHacha.BackColor = Color.Transparent;
            pbKiara.Parent = pbFondo;
            pbKiara.BackColor = Color.Transparent;
            pbIna.Parent = pbFondo;
            pbIna.BackColor = Color.Transparent;
            pbPolka.Parent = pbFondo;
            pbPolka.BackColor = Color.Transparent;
            pbPalomitas.Parent = pbFondo;
            pbPalomitas.BackColor = Color.Transparent;
            pbDoritos.Parent = pbFondo;
            pbDoritos.BackColor = Color.Transparent;
            pbMuni.Parent = pbFondo;
            pbMuni.BackColor = Color.Transparent;

            // Guardar las posiciones iniciales de los corredores
            posicionInicialCorredor1 = pbCorredor1.Location;
            posicionInicialCorredor2 = pbCorredor2.Location;
            posicionInicialCorredor3 = pbCorredor3.Location;

            timer1.Interval = 100; // Actualiza cada 100 ms el timer
        }

        // Clase que representa a un corredor en la carrera
        public class Corredor
        {
            // Propiedades del corredor
            public string Nombre { get; set; } // Nombre del corredor
            private PictureBox miPictureBox; // PictureBox asociado al corredor
            private int posicionMeta; // Posición de la meta que debe alcanzar el corredor
            private Random rnd = new Random(); // Generador de números aleatorios para el avance

            // Variables estáticas para controlar el estado de la carrera
            private static bool carreraTerminada = false; // Indica si la carrera ha terminado
            private static object lockObject = new object(); // Objeto para sincronización de hilos para evitar condiciones de carrera y garantizar que solo un corredor pueda ser declarado ganador
            private static string nombreGanador = ""; // Nombre del corredor ganador

            public static void ReiniciarCarrera() // Método para reiniciar el estado de la carrera
            {
                carreraTerminada = false; // Reiniciar la bandera de carrera terminada
                nombreGanador = ""; // Reiniciar el nombre del ganador
            }

            public static bool Ganador() // Método para consultar si la carrera ha terminado
            {
                return carreraTerminada; // Devolver el estado de la carrera
            }
            
            public static string ObtenerNombreGanador() // Método para obtener el nombre del corredor ganador
            {
                return nombreGanador; // Devolver el nombre del ganador
            }

            // Constructor del corredor
            public Corredor(string nombre, PictureBox pictureBox, int posicionMeta) // Inicializa un nuevo corredor con su nombre, PictureBox y posición de la meta
            {
                this.Nombre = nombre; // Asignar el nombre del corredor
                this.miPictureBox = pictureBox; // Asignar el PictureBox del corredor
                this.posicionMeta = posicionMeta; // Asignar la posición de la meta
            }
            
            // Método que simula la carrera del corredor, aqui es donde se ejecuta el hilo del corredor
            public void Correr()
            {
                // Bucle que simula el avance del corredor hasta que alcance la meta
                while (true)
                {
                    int avance = rnd.Next(1, 40); // Generar un avance aleatorio entre 1 y 40
                    miPictureBox.Invoke((MethodInvoker)(() => // Actualizar la posición del PictureBox en el hilo de la interfaz de usuario mediante Invoke
                    {
                        miPictureBox.Left += avance; // Mueve el PictureBox hacia la derecha según el avance generado
                    }));

                    if (miPictureBox.Left >= posicionMeta) // Verificar si el corredor ha alcanzado o superado la meta
                    {
                        lock (lockObject) // Se usa lock para asegurar que solo un corredor pueda ser declarado ganador
                        {
                            if (!carreraTerminada) // Se comprueba si la carrera no ha terminado
                            {
                                carreraTerminada = true; // Marcar la carrera como terminada
                                nombreGanador = this.Nombre; // Asignar el nombre del corredor como ganador
                            }
                        }
                        break;
                    }
                    Thread.Sleep(rnd.Next(50, 100)); // Pausa el hilo por un tiempo aleatorio entre 50 y 100 ms para simular el tiempo entre avances, originalmente los numeros eran mas bajos pero para poder mantener un rendimiento optimo del programa y no saturar la hilo principal con muchos Invoke por segundo se aumento este tiempo

                }
            }
        }

        // Evento que se ejecuta al hacer clic en el botón "Iniciar"
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            // Reiniciar posiciones y estado de la carrera
            pbCorredor1.Location = posicionInicialCorredor1; 
            pbCorredor2.Location = posicionInicialCorredor2;
            pbCorredor3.Location = posicionInicialCorredor3;
            lbGanador.Text = "Carrera en progreso";

            Corredor.ReiniciarCarrera(); // Reiniciar el estado de la carrera
            carreraFin = false; // Reiniciar la bandera de carrera terminada
            lbTimer.Text = "0.00 s"; // Reiniciar el temporizador en la interfaz
            cronometro.Reset(); // Reiniciar el cronómetro
            cronometro.Start(); // Iniciar el cronómetro
            timer1.Start(); // Iniciar el timer para actualizar la interfaz

            int meta = 1120; // Posición de la meta en píxeles esta posicion es aproximada a la ubicacion de pbMeta 

            // Crear instancias de corredores
            corredor1 = new Corredor("Amelia", pbCorredor1, meta); // Crear corredor Amelia
            corredor2 = new Corredor("Gura", pbCorredor2, meta); // Crear corredor Gura
            corredor3 = new Corredor("Pomu", pbCorredor3, meta); // Crear corredor Pomu

            // Crear hilos para cada corredor
            Corredor1 = new Thread(corredor1.Correr); // Crear hilo para Amelia
            Corredor2 = new Thread(corredor2.Correr); // Crear hilo para Gura
            Corredor3 = new Thread(corredor3.Correr); // Crear hilo para Pomu

            // Iniciar los hilos de los corredores
            Corredor1.Start();
            Corredor2.Start();
            Corredor3.Start();

            // Se cambian las imágenes de los corredores de modo "reposo" a modo "corriendo"
            pbCorredor1.Image = Properties.Resources.AmeRun;
            pbCorredor2.Image = Properties.Resources.GuraSpin;
            pbCorredor3.Image = Properties.Resources.PomuSkate;

            btnIniciar.Enabled = false; // Se desactiva el botón de iniciar mientras la carrera está en progreso para evitar la ejecucion de multiples hilos
        }

        // Evento que se ejecuta en cada tick del timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (cronometro.IsRunning) // Actualizar el temporizador en la interfaz si el cronómetro está en marcha
            {
                TimeSpan ts = cronometro.Elapsed; // Obtener el tiempo transcurrido
                lbTimer.Text = $"{ts.TotalSeconds:F2} s"; // En el label se muestra el tiempo transcurrido en segundos con dos decimales
            }

            if (Corredor.Ganador() && !carreraFin) // Verificar si hay un ganador y la carrera no ha terminado
            {
                carreraFin = true; // Marcar la carrera como terminada
                cronometro.Stop(); // Detener el cronómetro
                timer1.Stop(); // Detener el timer
                lbGanador.Text = "¡Carrera terminada!";

                string ganador = Corredor.ObtenerNombreGanador(); // Obtener el nombre del corredor ganador

                // Actualizar las imágenes de los corredores según si ganaron o perdieron
                if (ganador == "Amelia")
                {
                    pbCorredor1.Image = Properties.Resources.AmeFeliz;
                }
                else
                {
                    pbCorredor1.Image = Properties.Resources.AmeTriste;
                }

                if (ganador == "Gura")
                {
                    pbCorredor2.Image = Properties.Resources.GuraFeliz;
                }
                else
                {
                    pbCorredor2.Image = Properties.Resources.GuraTriste;
                }

                if (ganador == "Pomu")
                {
                    pbCorredor3.Image = Properties.Resources.PomuFeliz;
                }
                else
                {
                    pbCorredor3.Image = Properties.Resources.PomuTriste;
                }

                btnIniciar.Enabled = true; // Reactivar el botón de iniciar para permitir una nueva carrera
                MessageBox.Show($"¡La ganadora es {ganador}!", "Resultado de la Carrera"); // Mostrar un mensaje con el nombre del corredor ganador

            }
        }
    }
}
