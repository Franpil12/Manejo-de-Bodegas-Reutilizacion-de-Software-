namespace ManejoBaseDeDatos_Bodegas.Vista.KardexManejo
{
    partial class EditarKardex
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
            lblMessage = new Label();
            groupBox1 = new GroupBox();
            btnRegistrarMovimiento = new Button();
            txtDescripcion = new TextBox();
            label5 = new Label();
            cmbTipoMovimiento = new ComboBox();
            label3 = new Label();
            dgvKardex = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKardex).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(715, 416);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 23);
            btnVolver.TabIndex = 7;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(11, 416);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 6;
            lblMessage.Visible = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRegistrarMovimiento);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cmbTipoMovimiento);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(11, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(386, 394);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registrar Movimiento";
            // 
            // btnRegistrarMovimiento
            // 
            btnRegistrarMovimiento.Location = new Point(7, 168);
            btnRegistrarMovimiento.Name = "btnRegistrarMovimiento";
            btnRegistrarMovimiento.Size = new Size(147, 23);
            btnRegistrarMovimiento.TabIndex = 10;
            btnRegistrarMovimiento.Text = "Editar Registro";
            btnRegistrarMovimiento.UseVisualStyleBackColor = true;
            btnRegistrarMovimiento.Click += btnRegistrarMovimiento_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(6, 95);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(215, 50);
            txtDescripcion.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 77);
            label5.Name = "label5";
            label5.Size = new Size(72, 15);
            label5.TabIndex = 8;
            label5.Text = "Descripcion:";
            // 
            // cmbTipoMovimiento
            // 
            cmbTipoMovimiento.DisplayMember = "NombreTipo";
            cmbTipoMovimiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoMovimiento.FormattingEnabled = true;
            cmbTipoMovimiento.Location = new Point(7, 37);
            cmbTipoMovimiento.Name = "cmbTipoMovimiento";
            cmbTipoMovimiento.Size = new Size(215, 23);
            cmbTipoMovimiento.TabIndex = 5;
            cmbTipoMovimiento.ValueMember = "IdTipoMovimiento";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 19);
            label3.Name = "label3";
            label3.Size = new Size(118, 15);
            label3.TabIndex = 4;
            label3.Text = "Tipo de Movimiento:";
            // 
            // dgvKardex
            // 
            dgvKardex.AllowUserToAddRows = false;
            dgvKardex.AllowUserToDeleteRows = false;
            dgvKardex.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKardex.Location = new Point(423, 25);
            dgvKardex.Name = "dgvKardex";
            dgvKardex.ReadOnly = true;
            dgvKardex.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKardex.Size = new Size(367, 381);
            dgvKardex.TabIndex = 4;
            dgvKardex.CellClick += dgvKardex_CellClick;
            // 
            // EditarKardex
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVolver);
            Controls.Add(lblMessage);
            Controls.Add(groupBox1);
            Controls.Add(dgvKardex);
            Name = "EditarKardex";
            Text = "EditarKardex";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKardex).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private Label lblMessage;
        private GroupBox groupBox1;
        private Button btnRegistrarMovimiento;
        private TextBox txtDescripcion;
        private Label label5;
        private ComboBox cmbTipoMovimiento;
        private Label label3;
        private DataGridView dgvKardex;
    }
}