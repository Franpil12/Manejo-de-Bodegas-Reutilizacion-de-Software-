namespace ManejoBaseDeDatos_Bodegas.Vista.UsuariosManejo
{
    partial class EditarUsuario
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
            btnGuardar = new Button();
            groupBox1 = new GroupBox();
            chkActivo = new CheckBox();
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
            txtIdUsuario = new TextBox();
            label1 = new Label();
            dgvUsuarios = new DataGridView();
            btnInicio = new Button();
            btnPassword = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(491, 396);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 24;
            lblMessage.Visible = false;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(18, 396);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 21;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkActivo);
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
            groupBox1.Controls.Add(txtIdUsuario);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(327, 365);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Usuario";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(6, 346);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(60, 19);
            chkActivo.TabIndex = 12;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 289);
            label5.Name = "label5";
            label5.Size = new Size(27, 15);
            label5.TabIndex = 11;
            label5.Text = "Rol:";
            // 
            // cmbRol
            // 
            cmbRol.DisplayMember = "NombreRol";
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(6, 307);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(110, 23);
            cmbRol.TabIndex = 10;
            cmbRol.ValueMember = "IdRol";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(6, 253);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(196, 23);
            txtEmail.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 235);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 8;
            label4.Text = "Email:";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(6, 198);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(196, 23);
            txtNombreCompleto.TabIndex = 7;
            // 
            // asd
            // 
            asd.AutoSize = true;
            asd.Location = new Point(6, 180);
            asd.Name = "asd";
            asd.Size = new Size(110, 15);
            asd.TabIndex = 6;
            asd.Text = "Nombre Completo:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(6, 145);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(196, 23);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 127);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 4;
            label3.Text = "Contraseña:";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(6, 91);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(196, 23);
            txtNombreUsuario.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 73);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 2;
            label2.Text = "Usuario:";
            // 
            // txtIdUsuario
            // 
            txtIdUsuario.Location = new Point(6, 37);
            txtIdUsuario.Name = "txtIdUsuario";
            txtIdUsuario.ReadOnly = true;
            txtIdUsuario.Size = new Size(196, 23);
            txtIdUsuario.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(345, 12);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(443, 365);
            dgvUsuarios.TabIndex = 19;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(713, 396);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(75, 23);
            btnInicio.TabIndex = 25;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnPassword
            // 
            btnPassword.Location = new Point(156, 396);
            btnPassword.Name = "btnPassword";
            btnPassword.Size = new Size(137, 23);
            btnPassword.TabIndex = 26;
            btnPassword.Text = "Cambiar Contraseña";
            btnPassword.UseVisualStyleBackColor = true;
            btnPassword.Click += btnPassword_Click;
            // 
            // EditarUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPassword);
            Controls.Add(btnInicio);
            Controls.Add(lblMessage);
            Controls.Add(btnGuardar);
            Controls.Add(groupBox1);
            Controls.Add(dgvUsuarios);
            Name = "EditarUsuario";
            Text = "EditarUsuario";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMessage;
        private Button btnGuardar;
        private GroupBox groupBox1;
        private CheckBox chkActivo;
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
        private TextBox txtIdUsuario;
        private Label label1;
        private DataGridView dgvUsuarios;
        private Button btnInicio;
        private Button btnPassword;
    }
}