namespace ManejoBaseDeDatos_Bodegas.Vista.UsuariosManejo
{
    partial class CrearUsuario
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
            lblMessage = new Label();
            btnInicio = new Button();
            groupBox1 = new GroupBox();
            chkActivo = new CheckBox();
            btnCrear = new Button();
            label5 = new Label();
            cmbRol = new ComboBox();
            txtEmail = new TextBox();
            label4 = new Label();
            txtNombreCompleto = new TextBox();
            asd = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            txtNombreUsuario = new TextBox();
            label2 = new Label();
            dgvUsuarios = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(345, 407);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 24;
            lblMessage.Visible = false;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(713, 407);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(75, 23);
            btnInicio.TabIndex = 21;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkActivo);
            groupBox1.Controls.Add(btnCrear);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cmbRol);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtNombreCompleto);
            groupBox1.Controls.Add(asd);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtNombreUsuario);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 23);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(327, 365);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Usuario";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(6, 294);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(60, 19);
            chkActivo.TabIndex = 12;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(13, 319);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(75, 23);
            btnCrear.TabIndex = 14;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 237);
            label5.Name = "label5";
            label5.Size = new Size(27, 15);
            label5.TabIndex = 11;
            label5.Text = "Rol:";
            // 
            // cmbRol
            // 
            cmbRol.DisplayMember = "NombreRol";
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(6, 255);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(110, 23);
            cmbRol.TabIndex = 10;
            cmbRol.ValueMember = "IdRol";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(6, 201);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(196, 23);
            txtEmail.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 183);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 8;
            label4.Text = "Email:";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(6, 146);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(196, 23);
            txtNombreCompleto.TabIndex = 7;
            // 
            // asd
            // 
            asd.AutoSize = true;
            asd.Location = new Point(6, 128);
            asd.Name = "asd";
            asd.Size = new Size(110, 15);
            asd.TabIndex = 6;
            asd.Text = "Nombre Completo:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(6, 93);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(196, 23);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 75);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 4;
            label3.Text = "Contraseña:";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(6, 39);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(196, 23);
            txtNombreUsuario.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 21);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 2;
            label2.Text = "Usuario:";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(345, 23);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(443, 365);
            dgvUsuarios.TabIndex = 19;
            // 
            // CrearUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMessage);
            Controls.Add(btnInicio);
            Controls.Add(groupBox1);
            Controls.Add(dgvUsuarios);
            Name = "CrearUsuario";
            Text = "CrearUsuario";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMessage;
        private Button btnInicio;
        private GroupBox groupBox1;
        private CheckBox chkActivo;
        private Button btnCrear;
        private Label label5;
        private ComboBox cmbRol;
        private TextBox txtEmail;
        private Label label4;
        private TextBox txtNombreCompleto;
        private Label asd;
        private TextBox txtPassword;
        private Label label3;
        private TextBox txtNombreUsuario;
        private Label label2;
        private DataGridView dgvUsuarios;
    }
}