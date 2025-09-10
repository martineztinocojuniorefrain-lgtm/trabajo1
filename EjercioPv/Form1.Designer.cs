namespace EjercioPv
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.BtCalcular = new System.Windows.Forms.Button();
            this.stAltura = new System.Windows.Forms.TextBox();
            this.StPeso = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lbContador = new System.Windows.Forms.Label();
            this.lb = new System.Windows.Forms.Label();
            this.btClick = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lbFaren = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btConver = new System.Windows.Forms.Button();
            this.lbCelsisus = new System.Windows.Forms.Label();
            this.StCelsius = new System.Windows.Forms.Label();
            this.stFahrenheit = new System.Windows.Forms.Label();
            this.tbCelsius = new System.Windows.Forms.TextBox();
            this.tbFaren = new System.Windows.Forms.TextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.stUsuario = new System.Windows.Forms.TextBox();
            this.stClave = new System.Windows.Forms.TextBox();
            this.btIniciar = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(927, 462);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.BtCalcular);
            this.tabPage1.Controls.Add(this.stAltura);
            this.tabPage1.Controls.Add(this.StPeso);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(919, 429);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "IMC";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // BtCalcular
            // 
            this.BtCalcular.Location = new System.Drawing.Point(246, 291);
            this.BtCalcular.Name = "BtCalcular";
            this.BtCalcular.Size = new System.Drawing.Size(91, 34);
            this.BtCalcular.TabIndex = 5;
            this.BtCalcular.Text = "calcular";
            this.BtCalcular.UseVisualStyleBackColor = true;
            this.BtCalcular.Click += new System.EventHandler(this.BtCalcular_Click);
            // 
            // stAltura
            // 
            this.stAltura.Location = new System.Drawing.Point(230, 226);
            this.stAltura.Name = "stAltura";
            this.stAltura.Size = new System.Drawing.Size(152, 26);
            this.stAltura.TabIndex = 4;
            // 
            // StPeso
            // 
            this.StPeso.Location = new System.Drawing.Point(230, 109);
            this.StPeso.Name = "StPeso";
            this.StPeso.Size = new System.Drawing.Size(152, 26);
            this.StPeso.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(143, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Altura en m^2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(143, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Peso en KG";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(423, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "IMC";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lbContador);
            this.tabPage2.Controls.Add(this.lb);
            this.tabPage2.Controls.Add(this.btClick);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(919, 429);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Clicks";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lbContador
            // 
            this.lbContador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbContador.Location = new System.Drawing.Point(327, 36);
            this.lbContador.Name = "lbContador";
            this.lbContador.Size = new System.Drawing.Size(120, 37);
            this.lbContador.TabIndex = 2;
            this.lbContador.Text = "Contador";
            // 
            // lb
            // 
            this.lb.AutoSize = true;
            this.lb.Location = new System.Drawing.Point(323, 36);
            this.lb.Name = "lb";
            this.lb.Size = new System.Drawing.Size(0, 20);
            this.lb.TabIndex = 1;
            // 
            // btClick
            // 
            this.btClick.Location = new System.Drawing.Point(332, 150);
            this.btClick.Name = "btClick";
            this.btClick.Size = new System.Drawing.Size(99, 46);
            this.btClick.TabIndex = 0;
            this.btClick.Text = "CLICK";
            this.btClick.UseVisualStyleBackColor = true;
            this.btClick.Click += new System.EventHandler(this.btClick_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lbFaren);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.btConver);
            this.tabPage3.Controls.Add(this.lbCelsisus);
            this.tabPage3.Controls.Add(this.StCelsius);
            this.tabPage3.Controls.Add(this.stFahrenheit);
            this.tabPage3.Controls.Add(this.tbCelsius);
            this.tabPage3.Controls.Add(this.tbFaren);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(919, 429);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Convertidor_temperatura";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lbFaren
            // 
            this.lbFaren.AutoSize = true;
            this.lbFaren.Location = new System.Drawing.Point(661, 259);
            this.lbFaren.Name = "lbFaren";
            this.lbFaren.Size = new System.Drawing.Size(31, 20);
            this.lbFaren.TabIndex = 8;
            this.lbFaren.Text = "0.0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(632, 191);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 20);
            this.label5.TabIndex = 7;
            this.label5.Text = "Fahrenheit";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(288, 191);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Celsius";
            // 
            // btConver
            // 
            this.btConver.Location = new System.Drawing.Point(447, 315);
            this.btConver.Name = "btConver";
            this.btConver.Size = new System.Drawing.Size(123, 38);
            this.btConver.TabIndex = 5;
            this.btConver.Text = "Convertir";
            this.btConver.UseVisualStyleBackColor = true;
            this.btConver.Click += new System.EventHandler(this.btConver_Click);
            // 
            // lbCelsisus
            // 
            this.lbCelsisus.AutoSize = true;
            this.lbCelsisus.Location = new System.Drawing.Point(661, 113);
            this.lbCelsisus.Name = "lbCelsisus";
            this.lbCelsisus.Size = new System.Drawing.Size(31, 20);
            this.lbCelsisus.TabIndex = 4;
            this.lbCelsisus.Text = "0.0";
            this.lbCelsisus.Click += new System.EventHandler(this.lbCelsisus_Click);
            // 
            // StCelsius
            // 
            this.StCelsius.AutoSize = true;
            this.StCelsius.Location = new System.Drawing.Point(632, 60);
            this.StCelsius.Name = "StCelsius";
            this.StCelsius.Size = new System.Drawing.Size(60, 20);
            this.StCelsius.TabIndex = 3;
            this.StCelsius.Text = "Celsius";
            // 
            // stFahrenheit
            // 
            this.stFahrenheit.AutoSize = true;
            this.stFahrenheit.Location = new System.Drawing.Point(288, 60);
            this.stFahrenheit.Name = "stFahrenheit";
            this.stFahrenheit.Size = new System.Drawing.Size(86, 20);
            this.stFahrenheit.TabIndex = 2;
            this.stFahrenheit.Text = "Fahrenheit";
            this.stFahrenheit.Click += new System.EventHandler(this.stFahrenheit_Click);
            // 
            // tbCelsius
            // 
            this.tbCelsius.Location = new System.Drawing.Point(292, 253);
            this.tbCelsius.Name = "tbCelsius";
            this.tbCelsius.Size = new System.Drawing.Size(100, 26);
            this.tbCelsius.TabIndex = 1;
            this.tbCelsius.TextChanged += new System.EventHandler(this.tbCelsius_TextChanged);
            // 
            // tbFaren
            // 
            this.tbFaren.Cursor = System.Windows.Forms.Cursors.PanSouth;
            this.tbFaren.Location = new System.Drawing.Point(292, 113);
            this.tbFaren.Name = "tbFaren";
            this.tbFaren.Size = new System.Drawing.Size(100, 26);
            this.tbFaren.TabIndex = 0;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.label7);
            this.tabPage4.Controls.Add(this.label6);
            this.tabPage4.Controls.Add(this.stUsuario);
            this.tabPage4.Controls.Add(this.stClave);
            this.tabPage4.Controls.Add(this.btIniciar);
            this.tabPage4.Location = new System.Drawing.Point(4, 29);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(919, 429);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Iniciar Seccion";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(245, 171);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(92, 20);
            this.label7.TabIndex = 4;
            this.label7.Text = "Contraseña";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(245, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 20);
            this.label6.TabIndex = 3;
            this.label6.Text = "Usuario";
            // 
            // stUsuario
            // 
            this.stUsuario.Location = new System.Drawing.Point(301, 100);
            this.stUsuario.Name = "stUsuario";
            this.stUsuario.Size = new System.Drawing.Size(222, 26);
            this.stUsuario.TabIndex = 2;
            // 
            // stClave
            // 
            this.stClave.Location = new System.Drawing.Point(301, 210);
            this.stClave.Name = "stClave";
            this.stClave.PasswordChar = '*';
            this.stClave.Size = new System.Drawing.Size(222, 26);
            this.stClave.TabIndex = 1;
            // 
            // btIniciar
            // 
            this.btIniciar.Location = new System.Drawing.Point(386, 283);
            this.btIniciar.Name = "btIniciar";
            this.btIniciar.Size = new System.Drawing.Size(116, 41);
            this.btIniciar.TabIndex = 0;
            this.btIniciar.Text = "Iniciar";
            this.btIniciar.UseVisualStyleBackColor = true;
            this.btIniciar.Click += new System.EventHandler(this.btIniciar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(927, 462);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button BtCalcular;
        private System.Windows.Forms.TextBox stAltura;
        private System.Windows.Forms.TextBox StPeso;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btClick;
        private System.Windows.Forms.Label lbContador;
        private System.Windows.Forms.Label lb;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btConver;
        private System.Windows.Forms.Label lbCelsisus;
        private System.Windows.Forms.Label StCelsius;
        private System.Windows.Forms.Label stFahrenheit;
        private System.Windows.Forms.TextBox tbCelsius;
        private System.Windows.Forms.TextBox tbFaren;
        private System.Windows.Forms.Label lbFaren;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox stUsuario;
        private System.Windows.Forms.TextBox stClave;
        private System.Windows.Forms.Button btIniciar;
    }
}

