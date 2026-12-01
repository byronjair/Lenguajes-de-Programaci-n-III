namespace Actividad_2
{
    partial class FrmInformacionPersonal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCiudad = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.picPersonal = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbEstadoCivil = new System.Windows.Forms.ComboBox();
            this.rdbHombre = new System.Windows.Forms.RadioButton();
            this.rdbMujer = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.rdbEnfermedadSi = new System.Windows.Forms.RadioButton();
            this.rdbEnfermedadNo = new System.Windows.Forms.RadioButton();
            this.cmbEnfermedad = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.rdbAlergiaSi = new System.Windows.Forms.RadioButton();
            this.rdbAlergiaNo = new System.Windows.Forms.RadioButton();
            this.cmbAlergias = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.rdbOperacionSi = new System.Windows.Forms.RadioButton();
            this.rdbOperacionNo = new System.Windows.Forms.RadioButton();
            this.cmbOperaciones = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.rdbEjercicioSi = new System.Windows.Forms.RadioButton();
            this.rdbEjercicioNo = new System.Windows.Forms.RadioButton();
            this.cmbEjercicio = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.rdbDepresionSi = new System.Windows.Forms.RadioButton();
            this.rdbDepresionNo = new System.Windows.Forms.RadioButton();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnGuardarClinicos = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPersonal)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(23, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(757, 498);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnGuardar);
            this.tabPage2.Controls.Add(this.rdbMujer);
            this.tabPage2.Controls.Add(this.rdbHombre);
            this.tabPage2.Controls.Add(this.cmbEstadoCivil);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.picPersonal);
            this.tabPage2.Controls.Add(this.dtpFechaNacimiento);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.txtCiudad);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.txtDireccion);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.txtApellido);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.txtNombre);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(749, 465);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Datos Personales";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnGuardarClinicos);
            this.tabPage3.Controls.Add(this.label7);
            this.tabPage3.Controls.Add(this.groupBox1);
            this.tabPage3.Controls.Add(this.groupBox2);
            this.tabPage3.Controls.Add(this.groupBox3);
            this.tabPage3.Controls.Add(this.groupBox4);
            this.tabPage3.Controls.Add(this.groupBox5);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(749, 465);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Datos clínicos";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(192, 16);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(250, 26);
            this.txtNombre.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Apellido";
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(193, 61);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(248, 26);
            this.txtApellido.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Dirrecion";
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(192, 108);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(248, 26);
            this.txtDireccion.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(26, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Ciudad";
            // 
            // txtCiudad
            // 
            this.txtCiudad.Location = new System.Drawing.Point(194, 150);
            this.txtCiudad.Name = "txtCiudad";
            this.txtCiudad.Size = new System.Drawing.Size(245, 26);
            this.txtCiudad.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 204);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(157, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Fecha de nacimiento";
            // 
            // dtpFechaNacimiento
            // 
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(192, 203);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(322, 26);
            this.dtpFechaNacimiento.TabIndex = 9;
            // 
            // picPersonal
            // 
            this.picPersonal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPersonal.Location = new System.Drawing.Point(542, 28);
            this.picPersonal.Name = "picPersonal";
            this.picPersonal.Size = new System.Drawing.Size(117, 81);
            this.picPersonal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPersonal.TabIndex = 14;
            this.picPersonal.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(30, 259);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 20);
            this.label6.TabIndex = 18;
            this.label6.Text = "Estado civil";
            // 
            // cmbEstadoCivil
            // 
            this.cmbEstadoCivil.FormattingEnabled = true;
            this.cmbEstadoCivil.Items.AddRange(new object[] {
            "Soltero",
            "",
            "Casado",
            "",
            "Divorciado",
            "",
            "Viudo"});
            this.cmbEstadoCivil.Location = new System.Drawing.Point(192, 250);
            this.cmbEstadoCivil.Name = "cmbEstadoCivil";
            this.cmbEstadoCivil.Size = new System.Drawing.Size(261, 28);
            this.cmbEstadoCivil.TabIndex = 19;
            // 
            // rdbHombre
            // 
            this.rdbHombre.AutoSize = true;
            this.rdbHombre.Location = new System.Drawing.Point(30, 326);
            this.rdbHombre.Name = "rdbHombre";
            this.rdbHombre.Size = new System.Drawing.Size(91, 24);
            this.rdbHombre.TabIndex = 20;
            this.rdbHombre.TabStop = true;
            this.rdbHombre.Text = "Hombre";
            this.rdbHombre.UseVisualStyleBackColor = true;
            // 
            // rdbMujer
            // 
            this.rdbMujer.AutoSize = true;
            this.rdbMujer.Location = new System.Drawing.Point(25, 376);
            this.rdbMujer.Name = "rdbMujer";
            this.rdbMujer.Size = new System.Drawing.Size(73, 24);
            this.rdbMujer.TabIndex = 21;
            this.rdbMujer.TabStop = true;
            this.rdbMujer.Text = "Mujer";
            this.rdbMujer.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(253, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "¿Padeces de alguna enfermedad?";
            // 
            // rdbEnfermedadSi
            // 
            this.rdbEnfermedadSi.AutoSize = true;
            this.rdbEnfermedadSi.Checked = true;
            this.rdbEnfermedadSi.Location = new System.Drawing.Point(275, 18);
            this.rdbEnfermedadSi.Name = "rdbEnfermedadSi";
            this.rdbEnfermedadSi.Size = new System.Drawing.Size(45, 24);
            this.rdbEnfermedadSi.TabIndex = 1;
            this.rdbEnfermedadSi.TabStop = true;
            this.rdbEnfermedadSi.Text = "si";
            this.rdbEnfermedadSi.UseVisualStyleBackColor = true;
            // 
            // rdbEnfermedadNo
            // 
            this.rdbEnfermedadNo.AutoSize = true;
            this.rdbEnfermedadNo.Location = new System.Drawing.Point(475, 17);
            this.rdbEnfermedadNo.Name = "rdbEnfermedadNo";
            this.rdbEnfermedadNo.Size = new System.Drawing.Size(52, 24);
            this.rdbEnfermedadNo.TabIndex = 2;
            this.rdbEnfermedadNo.Text = "no";
            this.rdbEnfermedadNo.UseVisualStyleBackColor = true;
            // 
            // cmbEnfermedad
            // 
            this.cmbEnfermedad.FormattingEnabled = true;
            this.cmbEnfermedad.Items.AddRange(new object[] {
            "Diabetes",
            "",
            "Hipertensión",
            "",
            "Asma",
            "",
            "Problemas cardíacos",
            "",
            "Otra",
            "",
            "Ninguna"});
            this.cmbEnfermedad.Location = new System.Drawing.Point(574, 13);
            this.cmbEnfermedad.Name = "cmbEnfermedad";
            this.cmbEnfermedad.Size = new System.Drawing.Size(140, 28);
            this.cmbEnfermedad.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(133, 20);
            this.label8.TabIndex = 4;
            this.label8.Text = "¿Tienes alergias?";
            // 
            // rdbAlergiaSi
            // 
            this.rdbAlergiaSi.AutoSize = true;
            this.rdbAlergiaSi.Location = new System.Drawing.Point(283, 9);
            this.rdbAlergiaSi.Name = "rdbAlergiaSi";
            this.rdbAlergiaSi.Size = new System.Drawing.Size(45, 24);
            this.rdbAlergiaSi.TabIndex = 5;
            this.rdbAlergiaSi.TabStop = true;
            this.rdbAlergiaSi.Text = "si";
            this.rdbAlergiaSi.UseVisualStyleBackColor = true;
            // 
            // rdbAlergiaNo
            // 
            this.rdbAlergiaNo.AutoSize = true;
            this.rdbAlergiaNo.Location = new System.Drawing.Point(483, 5);
            this.rdbAlergiaNo.Name = "rdbAlergiaNo";
            this.rdbAlergiaNo.Size = new System.Drawing.Size(52, 24);
            this.rdbAlergiaNo.TabIndex = 6;
            this.rdbAlergiaNo.TabStop = true;
            this.rdbAlergiaNo.Text = "no";
            this.rdbAlergiaNo.UseVisualStyleBackColor = true;
            // 
            // cmbAlergias
            // 
            this.cmbAlergias.FormattingEnabled = true;
            this.cmbAlergias.Items.AddRange(new object[] {
            "Polvo",
            "",
            "Polen",
            "",
            "Medicamentos",
            "",
            "Alimentos",
            "",
            "Animales",
            "",
            "Otra",
            "",
            "Ninguna"});
            this.cmbAlergias.Location = new System.Drawing.Point(589, 4);
            this.cmbAlergias.Name = "cmbAlergias";
            this.cmbAlergias.Size = new System.Drawing.Size(140, 28);
            this.cmbAlergias.TabIndex = 7;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(-2, 19);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(217, 20);
            this.label9.TabIndex = 8;
            this.label9.Text = "¿Alguna vez te han operado?";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // rdbOperacionSi
            // 
            this.rdbOperacionSi.AutoSize = true;
            this.rdbOperacionSi.Location = new System.Drawing.Point(285, 15);
            this.rdbOperacionSi.Name = "rdbOperacionSi";
            this.rdbOperacionSi.Size = new System.Drawing.Size(45, 24);
            this.rdbOperacionSi.TabIndex = 9;
            this.rdbOperacionSi.TabStop = true;
            this.rdbOperacionSi.Text = "si";
            this.rdbOperacionSi.UseVisualStyleBackColor = true;
            // 
            // rdbOperacionNo
            // 
            this.rdbOperacionNo.AutoSize = true;
            this.rdbOperacionNo.Location = new System.Drawing.Point(485, 11);
            this.rdbOperacionNo.Name = "rdbOperacionNo";
            this.rdbOperacionNo.Size = new System.Drawing.Size(52, 24);
            this.rdbOperacionNo.TabIndex = 10;
            this.rdbOperacionNo.TabStop = true;
            this.rdbOperacionNo.Text = "no";
            this.rdbOperacionNo.UseVisualStyleBackColor = true;
            // 
            // cmbOperaciones
            // 
            this.cmbOperaciones.FormattingEnabled = true;
            this.cmbOperaciones.Items.AddRange(new object[] {
            "Apendicitisp",
            "",
            "Cirugía dental",
            "",
            "Cirugía de rodilla",
            "",
            "Cirugía abdominal",
            "",
            "Otra",
            "Ninguna"});
            this.cmbOperaciones.Location = new System.Drawing.Point(589, 11);
            this.cmbOperaciones.Name = "cmbOperaciones";
            this.cmbOperaciones.Size = new System.Drawing.Size(140, 28);
            this.cmbOperaciones.TabIndex = 11;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 19);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(134, 20);
            this.label10.TabIndex = 12;
            this.label10.Text = "¿Haces ejercicio?";
            // 
            // rdbEjercicioSi
            // 
            this.rdbEjercicioSi.AutoSize = true;
            this.rdbEjercicioSi.Location = new System.Drawing.Point(281, 19);
            this.rdbEjercicioSi.Name = "rdbEjercicioSi";
            this.rdbEjercicioSi.Size = new System.Drawing.Size(45, 24);
            this.rdbEjercicioSi.TabIndex = 13;
            this.rdbEjercicioSi.TabStop = true;
            this.rdbEjercicioSi.Text = "si";
            this.rdbEjercicioSi.UseVisualStyleBackColor = true;
            // 
            // rdbEjercicioNo
            // 
            this.rdbEjercicioNo.AutoSize = true;
            this.rdbEjercicioNo.Location = new System.Drawing.Point(481, 12);
            this.rdbEjercicioNo.Name = "rdbEjercicioNo";
            this.rdbEjercicioNo.Size = new System.Drawing.Size(52, 24);
            this.rdbEjercicioNo.TabIndex = 14;
            this.rdbEjercicioNo.TabStop = true;
            this.rdbEjercicioNo.Text = "no";
            this.rdbEjercicioNo.UseVisualStyleBackColor = true;
            // 
            // cmbEjercicio
            // 
            this.cmbEjercicio.FormattingEnabled = true;
            this.cmbEjercicio.Items.AddRange(new object[] {
            "Caminar",
            " ",
            "Correr",
            "",
            "Natación",
            "",
            "Gimnasio",
            "",
            "Deportes",
            "",
            "Otro"});
            this.cmbEjercicio.Location = new System.Drawing.Point(589, 8);
            this.cmbEjercicio.Name = "cmbEjercicio";
            this.cmbEjercicio.Size = new System.Drawing.Size(139, 28);
            this.cmbEjercicio.TabIndex = 15;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(20, 13);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(185, 20);
            this.label11.TabIndex = 16;
            this.label11.Text = "¿Padeces de depresión?";
            // 
            // rdbDepresionSi
            // 
            this.rdbDepresionSi.AutoSize = true;
            this.rdbDepresionSi.Location = new System.Drawing.Point(291, 24);
            this.rdbDepresionSi.Name = "rdbDepresionSi";
            this.rdbDepresionSi.Size = new System.Drawing.Size(45, 24);
            this.rdbDepresionSi.TabIndex = 17;
            this.rdbDepresionSi.TabStop = true;
            this.rdbDepresionSi.Text = "si";
            this.rdbDepresionSi.UseVisualStyleBackColor = true;
            // 
            // rdbDepresionNo
            // 
            this.rdbDepresionNo.AutoSize = true;
            this.rdbDepresionNo.Location = new System.Drawing.Point(491, 24);
            this.rdbDepresionNo.Name = "rdbDepresionNo";
            this.rdbDepresionNo.Size = new System.Drawing.Size(52, 24);
            this.rdbDepresionNo.TabIndex = 18;
            this.rdbDepresionNo.TabStop = true;
            this.rdbDepresionNo.Text = "no";
            this.rdbDepresionNo.UseVisualStyleBackColor = true;
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(585, 512);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(191, 40);
            this.btnRegresar.TabIndex = 18;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbEnfermedadSi);
            this.groupBox1.Controls.Add(this.rdbEnfermedadNo);
            this.groupBox1.Controls.Add(this.cmbEnfermedad);
            this.groupBox1.Location = new System.Drawing.Point(27, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(720, 42);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbAlergias);
            this.groupBox2.Controls.Add(this.rdbAlergiaNo);
            this.groupBox2.Controls.Add(this.rdbAlergiaSi);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Location = new System.Drawing.Point(19, 54);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(733, 48);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cmbOperaciones);
            this.groupBox3.Controls.Add(this.rdbOperacionSi);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.rdbOperacionNo);
            this.groupBox3.Location = new System.Drawing.Point(17, 108);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(735, 43);
            this.groupBox3.TabIndex = 21;
            this.groupBox3.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.rdbEjercicioSi);
            this.groupBox4.Controls.Add(this.rdbEjercicioNo);
            this.groupBox4.Controls.Add(this.cmbEjercicio);
            this.groupBox4.Location = new System.Drawing.Point(11, 170);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(737, 42);
            this.groupBox4.TabIndex = 22;
            this.groupBox4.TabStop = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.rdbDepresionNo);
            this.groupBox5.Controls.Add(this.rdbDepresionSi);
            this.groupBox5.Controls.Add(this.label11);
            this.groupBox5.Location = new System.Drawing.Point(11, 213);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(740, 54);
            this.groupBox5.TabIndex = 23;
            this.groupBox5.TabStop = false;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(470, 324);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(122, 33);
            this.btnGuardar.TabIndex = 25;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click_1);
            // 
            // btnGuardarClinicos
            // 
            this.btnGuardarClinicos.Location = new System.Drawing.Point(476, 361);
            this.btnGuardarClinicos.Name = "btnGuardarClinicos";
            this.btnGuardarClinicos.Size = new System.Drawing.Size(146, 38);
            this.btnGuardarClinicos.TabIndex = 24;
            this.btnGuardarClinicos.Text = "Guardar respuestas";
            this.btnGuardarClinicos.UseVisualStyleBackColor = true;
            this.btnGuardarClinicos.Click += new System.EventHandler(this.btnGuardarClinicos_Click);
            // 
            // FrmInformacionPersonal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(835, 562);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmInformacionPersonal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Informacion Personal";
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPersonal)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCiudad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.PictureBox picPersonal;
        private System.Windows.Forms.ComboBox cmbEstadoCivil;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rdbMujer;
        private System.Windows.Forms.RadioButton rdbHombre;
        private System.Windows.Forms.ComboBox cmbEnfermedad;
        private System.Windows.Forms.RadioButton rdbEnfermedadNo;
        private System.Windows.Forms.RadioButton rdbEnfermedadSi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton rdbOperacionSi;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbAlergias;
        private System.Windows.Forms.RadioButton rdbAlergiaNo;
        private System.Windows.Forms.RadioButton rdbAlergiaSi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RadioButton rdbDepresionSi;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbEjercicio;
        private System.Windows.Forms.RadioButton rdbEjercicioNo;
        private System.Windows.Forms.RadioButton rdbEjercicioSi;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbOperaciones;
        private System.Windows.Forms.RadioButton rdbOperacionNo;
        private System.Windows.Forms.RadioButton rdbDepresionNo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnGuardarClinicos;
    }
}