namespace ManejoBaseDeDatos_Bodegas.Vista.BodegasManejo
{
    partial class BodegasEditar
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
            btnVolver = new Button();
            groupBox1 = new GroupBox();
            lblMessage = new Label();
            btnGuardar = new Button();
            chkActivo = new CheckBox();
            txtTelefono = new TextBox();
            label4 = new Label();
            txtDireccion = new TextBox();
            label3 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            txtIdBodega = new TextBox();
            label1 = new Label();
            dgvBodegas = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBodegas).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(683, 407);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 23);
            btnVolver.TabIndex = 5;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(chkActivo);
            groupBox1.Controls.Add(txtTelefono);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtDireccion);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtIdBodega);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(22, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 395);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de la bodega";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(22, 418);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 12;
            lblMessage.Visible = false;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(8, 318);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(10, 268);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(60, 19);
            chkActivo.TabIndex = 8;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(6, 226);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(225, 23);
            txtTelefono.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 208);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 6;
            label4.Text = "Telefono:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(8, 165);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(225, 23);
            txtDireccion.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 147);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 4;
            label3.Text = "Direccion:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(8, 104);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(225, 23);
            txtNombre.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 86);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 2;
            label2.Text = "Nombre:";
            // 
            // txtIdBodega
            // 
            txtIdBodega.Location = new Point(8, 48);
            txtIdBodega.Name = "txtIdBodega";
            txtIdBodega.ReadOnly = true;
            txtIdBodega.Size = new Size(225, 23);
            txtIdBodega.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 28);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // dgvBodegas
            // 
            dgvBodegas.AllowUserToAddRows = false;
            dgvBodegas.AllowUserToDeleteRows = false;
            dgvBodegas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBodegas.Location = new Point(380, 20);
            dgvBodegas.Name = "dgvBodegas";
            dgvBodegas.ReadOnly = true;
            dgvBodegas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBodegas.Size = new Size(399, 373);
            dgvBodegas.TabIndex = 3;
            dgvBodegas.CellClick += dgvBodegas_CellClick;
            // 
            // BodegasEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMessage);
            Controls.Add(btnVolver);
            Controls.Add(groupBox1);
            Controls.Add(dgvBodegas);
            Name = "BodegasEditar";
            Text = "BodegasEditar";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBodegas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private GroupBox groupBox1;
        private Label lblMessage;
        private Button btnGuardar;
        private CheckBox chkActivo;
        private TextBox txtTelefono;
        private Label label4;
        private TextBox txtDireccion;
        private Label label3;
        private TextBox txtNombre;
        private Label label2;
        private TextBox txtIdBodega;
        private Label label1;
        private DataGridView dgvBodegas;
    }
}