namespace Ejercicio_especial_del_curso
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnIniciar = new System.Windows.Forms.Button();
            this.lbTimer = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lbGanador = new System.Windows.Forms.Label();
            this.pbDoritos = new System.Windows.Forms.PictureBox();
            this.pbPalomitas = new System.Windows.Forms.PictureBox();
            this.pbMuni = new System.Windows.Forms.PictureBox();
            this.pbIna = new System.Windows.Forms.PictureBox();
            this.pbKiara = new System.Windows.Forms.PictureBox();
            this.pbPolka = new System.Windows.Forms.PictureBox();
            this.pbHacha = new System.Windows.Forms.PictureBox();
            this.pbCorredor3 = new System.Windows.Forms.PictureBox();
            this.pbCorredor2 = new System.Windows.Forms.PictureBox();
            this.pbCorredor1 = new System.Windows.Forms.PictureBox();
            this.pbMeta = new System.Windows.Forms.PictureBox();
            this.pbFondo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbDoritos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPalomitas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMuni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIna)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbKiara)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPolka)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHacha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCorredor3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCorredor2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCorredor1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMeta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFondo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnIniciar
            // 
            this.btnIniciar.Font = new System.Drawing.Font("Cascadia Mono", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.Location = new System.Drawing.Point(13, 13);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(140, 69);
            this.btnIniciar.TabIndex = 5;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // lbTimer
            // 
            this.lbTimer.Font = new System.Drawing.Font("Cascadia Mono", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTimer.Location = new System.Drawing.Point(1092, 13);
            this.lbTimer.Name = "lbTimer";
            this.lbTimer.Size = new System.Drawing.Size(180, 69);
            this.lbTimer.TabIndex = 6;
            this.lbTimer.Text = "00:00";
            this.lbTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lbGanador
            // 
            this.lbGanador.Font = new System.Drawing.Font("Cascadia Mono", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGanador.Location = new System.Drawing.Point(387, 9);
            this.lbGanador.Name = "lbGanador";
            this.lbGanador.Size = new System.Drawing.Size(547, 69);
            this.lbGanador.TabIndex = 7;
            this.lbGanador.Text = "¡La carrera del año!";
            this.lbGanador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbDoritos
            // 
            this.pbDoritos.BackColor = System.Drawing.Color.Transparent;
            this.pbDoritos.Image = global::Ejercicio_especial_del_curso.Properties.Resources.doritos;
            this.pbDoritos.Location = new System.Drawing.Point(407, 81);
            this.pbDoritos.Name = "pbDoritos";
            this.pbDoritos.Size = new System.Drawing.Size(90, 90);
            this.pbDoritos.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbDoritos.TabIndex = 14;
            this.pbDoritos.TabStop = false;
            // 
            // pbPalomitas
            // 
            this.pbPalomitas.BackColor = System.Drawing.Color.Transparent;
            this.pbPalomitas.Image = global::Ejercicio_especial_del_curso.Properties.Resources.palomitas;
            this.pbPalomitas.Location = new System.Drawing.Point(80, 119);
            this.pbPalomitas.Name = "pbPalomitas";
            this.pbPalomitas.Size = new System.Drawing.Size(90, 90);
            this.pbPalomitas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPalomitas.TabIndex = 13;
            this.pbPalomitas.TabStop = false;
            // 
            // pbMuni
            // 
            this.pbMuni.BackColor = System.Drawing.Color.Transparent;
            this.pbMuni.Image = global::Ejercicio_especial_del_curso.Properties.Resources.munibug;
            this.pbMuni.Location = new System.Drawing.Point(1165, 119);
            this.pbMuni.Name = "pbMuni";
            this.pbMuni.Size = new System.Drawing.Size(90, 90);
            this.pbMuni.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbMuni.TabIndex = 12;
            this.pbMuni.TabStop = false;
            // 
            // pbIna
            // 
            this.pbIna.BackColor = System.Drawing.Color.Transparent;
            this.pbIna.Image = global::Ejercicio_especial_del_curso.Properties.Resources.Ina;
            this.pbIna.Location = new System.Drawing.Point(289, 228);
            this.pbIna.Name = "pbIna";
            this.pbIna.Size = new System.Drawing.Size(90, 90);
            this.pbIna.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbIna.TabIndex = 11;
            this.pbIna.TabStop = false;
            // 
            // pbKiara
            // 
            this.pbKiara.BackColor = System.Drawing.Color.Transparent;
            this.pbKiara.Image = global::Ejercicio_especial_del_curso.Properties.Resources.Kiara;
            this.pbKiara.Location = new System.Drawing.Point(532, 228);
            this.pbKiara.Name = "pbKiara";
            this.pbKiara.Size = new System.Drawing.Size(90, 90);
            this.pbKiara.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbKiara.TabIndex = 10;
            this.pbKiara.TabStop = false;
            // 
            // pbPolka
            // 
            this.pbPolka.BackColor = System.Drawing.Color.Transparent;
            this.pbPolka.Image = global::Ejercicio_especial_del_curso.Properties.Resources.polka;
            this.pbPolka.Location = new System.Drawing.Point(776, 182);
            this.pbPolka.Name = "pbPolka";
            this.pbPolka.Size = new System.Drawing.Size(90, 90);
            this.pbPolka.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPolka.TabIndex = 9;
            this.pbPolka.TabStop = false;
            // 
            // pbHacha
            // 
            this.pbHacha.BackColor = System.Drawing.Color.Transparent;
            this.pbHacha.Image = global::Ejercicio_especial_del_curso.Properties.Resources.hacha;
            this.pbHacha.Location = new System.Drawing.Point(1023, 158);
            this.pbHacha.Name = "pbHacha";
            this.pbHacha.Size = new System.Drawing.Size(90, 90);
            this.pbHacha.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbHacha.TabIndex = 8;
            this.pbHacha.TabStop = false;
            // 
            // pbCorredor3
            // 
            this.pbCorredor3.BackColor = System.Drawing.Color.Transparent;
            this.pbCorredor3.Image = global::Ejercicio_especial_del_curso.Properties.Resources.PomuIdle;
            this.pbCorredor3.Location = new System.Drawing.Point(12, 346);
            this.pbCorredor3.Name = "pbCorredor3";
            this.pbCorredor3.Size = new System.Drawing.Size(90, 90);
            this.pbCorredor3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCorredor3.TabIndex = 3;
            this.pbCorredor3.TabStop = false;
            // 
            // pbCorredor2
            // 
            this.pbCorredor2.BackColor = System.Drawing.Color.Transparent;
            this.pbCorredor2.Image = global::Ejercicio_especial_del_curso.Properties.Resources.GuraIdle;
            this.pbCorredor2.Location = new System.Drawing.Point(13, 442);
            this.pbCorredor2.Name = "pbCorredor2";
            this.pbCorredor2.Size = new System.Drawing.Size(90, 90);
            this.pbCorredor2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCorredor2.TabIndex = 2;
            this.pbCorredor2.TabStop = false;
            // 
            // pbCorredor1
            // 
            this.pbCorredor1.BackColor = System.Drawing.Color.Transparent;
            this.pbCorredor1.Image = global::Ejercicio_especial_del_curso.Properties.Resources.AmeSaludo;
            this.pbCorredor1.Location = new System.Drawing.Point(12, 538);
            this.pbCorredor1.Name = "pbCorredor1";
            this.pbCorredor1.Size = new System.Drawing.Size(90, 90);
            this.pbCorredor1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCorredor1.TabIndex = 1;
            this.pbCorredor1.TabStop = false;
            // 
            // pbMeta
            // 
            this.pbMeta.BackColor = System.Drawing.Color.Transparent;
            this.pbMeta.Image = global::Ejercicio_especial_del_curso.Properties.Resources.meta;
            this.pbMeta.Location = new System.Drawing.Point(1126, 332);
            this.pbMeta.Name = "pbMeta";
            this.pbMeta.Size = new System.Drawing.Size(90, 90);
            this.pbMeta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbMeta.TabIndex = 4;
            this.pbMeta.TabStop = false;
            // 
            // pbFondo
            // 
            this.pbFondo.Image = global::Ejercicio_especial_del_curso.Properties.Resources.FondoCarrera;
            this.pbFondo.Location = new System.Drawing.Point(12, 88);
            this.pbFondo.Name = "pbFondo";
            this.pbFondo.Size = new System.Drawing.Size(1260, 661);
            this.pbFondo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFondo.TabIndex = 0;
            this.pbFondo.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Controls.Add(this.pbDoritos);
            this.Controls.Add(this.pbPalomitas);
            this.Controls.Add(this.pbMuni);
            this.Controls.Add(this.pbIna);
            this.Controls.Add(this.pbKiara);
            this.Controls.Add(this.pbPolka);
            this.Controls.Add(this.pbHacha);
            this.Controls.Add(this.lbGanador);
            this.Controls.Add(this.lbTimer);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.pbCorredor3);
            this.Controls.Add(this.pbCorredor2);
            this.Controls.Add(this.pbCorredor1);
            this.Controls.Add(this.pbMeta);
            this.Controls.Add(this.pbFondo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1300, 800);
            this.MinimumSize = new System.Drawing.Size(1300, 800);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Carrera";
            ((System.ComponentModel.ISupportInitialize)(this.pbDoritos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPalomitas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMuni)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIna)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbKiara)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPolka)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHacha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCorredor3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCorredor2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCorredor1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMeta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFondo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbFondo;
        private System.Windows.Forms.PictureBox pbCorredor1;
        private System.Windows.Forms.PictureBox pbCorredor2;
        private System.Windows.Forms.PictureBox pbCorredor3;
        private System.Windows.Forms.PictureBox pbMeta;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Label lbTimer;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lbGanador;
        private System.Windows.Forms.PictureBox pbHacha;
        private System.Windows.Forms.PictureBox pbPolka;
        private System.Windows.Forms.PictureBox pbKiara;
        private System.Windows.Forms.PictureBox pbIna;
        private System.Windows.Forms.PictureBox pbMuni;
        private System.Windows.Forms.PictureBox pbPalomitas;
        private System.Windows.Forms.PictureBox pbDoritos;
    }
}

