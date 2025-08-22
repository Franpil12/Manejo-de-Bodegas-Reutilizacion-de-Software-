namespace ManejoBaseDeDatos_Bodegas.Vista.ProductoManejo
{
    partial class EditarProducto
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
            dgvProductos = new DataGridView();
            gbUno = new GroupBox();
            nupStockMinimo = new NumericUpDown();
            nupCantidad = new NumericUpDown();
            txtId = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label1 = new Label();
            btnEditar = new Button();
            cmbEstado = new ComboBox();
            label6 = new Label();
            txtUnidadMedida = new TextBox();
            label5 = new Label();
            txtDescripcion = new TextBox();
            label4 = new Label();
            txtNombre = new TextBox();
            label3 = new Label();
            txtSku = new TextBox();
            label2 = new Label();
            cmbBodegas = new ComboBox();
            label7 = new Label();
            lblMessage = new Label();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            gbUno.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nupStockMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).BeginInit();
            SuspendLayout();
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(371, 69);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(625, 419);
            dgvProductos.TabIndex = 16;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // gbUno
            // 
            gbUno.Controls.Add(nupStockMinimo);
            gbUno.Controls.Add(nupCantidad);
            gbUno.Controls.Add(txtId);
            gbUno.Controls.Add(label9);
            gbUno.Controls.Add(label8);
            gbUno.Controls.Add(label1);
            gbUno.Controls.Add(btnEditar);
            gbUno.Controls.Add(cmbEstado);
            gbUno.Controls.Add(label6);
            gbUno.Controls.Add(txtUnidadMedida);
            gbUno.Controls.Add(label5);
            gbUno.Controls.Add(txtDescripcion);
            gbUno.Controls.Add(label4);
            gbUno.Controls.Add(txtNombre);
            gbUno.Controls.Add(label3);
            gbUno.Controls.Add(txtSku);
            gbUno.Controls.Add(label2);
            gbUno.Enabled = false;
            gbUno.Location = new Point(5, 3);
            gbUno.Name = "gbUno";
            gbUno.Size = new Size(328, 526);
            gbUno.TabIndex = 15;
            gbUno.TabStop = false;
            gbUno.Text = "Datos del Productos";
            // 
            // nupStockMinimo
            // 
            nupStockMinimo.Location = new Point(6, 453);
            nupStockMinimo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nupStockMinimo.Name = "nupStockMinimo";
            nupStockMinimo.Size = new Size(207, 23);
            nupStockMinimo.TabIndex = 24;
            // 
            // nupCantidad
            // 
            nupCantidad.Location = new Point(9, 398);
            nupCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nupCantidad.Name = "nupCantidad";
            nupCantidad.Size = new Size(207, 23);
            nupCantidad.TabIndex = 23;
            // 
            // txtId
            // 
            txtId.Location = new Point(8, 43);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(208, 23);
            txtId.TabIndex = 22;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 25);
            label9.Name = "label9";
            label9.Size = new Size(20, 15);
            label9.TabIndex = 21;
            label9.Text = "Id:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 435);
            label8.Name = "label8";
            label8.Size = new Size(84, 15);
            label8.TabIndex = 19;
            label8.Text = "Stock Minimo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 371);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 17;
            label1.Text = "Cantidad:";
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(9, 486);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 13;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.DisplayMember = "NombreEstado";
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(7, 333);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(207, 23);
            cmbEstado.TabIndex = 11;
            cmbEstado.ValueMember = "IdEstado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 315);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 10;
            label6.Text = "Estado:";
            // 
            // txtUnidadMedida
            // 
            txtUnidadMedida.Location = new Point(7, 279);
            txtUnidadMedida.Name = "txtUnidadMedida";
            txtUnidadMedida.Size = new Size(208, 23);
            txtUnidadMedida.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 261);
            label5.Name = "label5";
            label5.Size = new Size(107, 15);
            label5.TabIndex = 8;
            label5.Text = "Unidad de Medida:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(6, 201);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(208, 47);
            txtDescripcion.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 183);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 6;
            label4.Text = "Descripcion:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(6, 147);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(208, 23);
            txtNombre.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 129);
            label3.Name = "label3";
            label3.Size = new Size(54, 15);
            label3.TabIndex = 4;
            label3.Text = "Nombre:";
            // 
            // txtSku
            // 
            txtSku.Location = new Point(7, 94);
            txtSku.Name = "txtSku";
            txtSku.ReadOnly = true;
            txtSku.Size = new Size(208, 23);
            txtSku.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 76);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 2;
            label2.Text = "SKU:";
            // 
            // cmbBodegas
            // 
            cmbBodegas.DisplayMember = "Nombre";
            cmbBodegas.FormattingEnabled = true;
            cmbBodegas.Location = new Point(438, 20);
            cmbBodegas.Name = "cmbBodegas";
            cmbBodegas.Size = new Size(207, 23);
            cmbBodegas.TabIndex = 16;
            cmbBodegas.ValueMember = "IdBodega";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(371, 23);
            label7.Name = "label7";
            label7.Size = new Size(50, 15);
            label7.TabIndex = 15;
            label7.Text = "Bodega:";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(371, 491);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 17;
            lblMessage.Visible = false;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(909, 503);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 23);
            btnVolver.TabIndex = 18;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // EditarProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1010, 538);
            Controls.Add(btnVolver);
            Controls.Add(dgvProductos);
            Controls.Add(gbUno);
            Controls.Add(lblMessage);
            Controls.Add(label7);
            Controls.Add(cmbBodegas);
            Name = "EditarProducto";
            Text = "EditarProducto";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            gbUno.ResumeLayout(false);
            gbUno.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nupStockMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProductos;
        private GroupBox gbUno;
        private Label label8;
        private Label label1;
        private Button btnEditar;
        private ComboBox cmbEstado;
        private Label label6;
        private TextBox txtUnidadMedida;
        private Label label5;
        private TextBox txtDescripcion;
        private Label label4;
        private TextBox txtNombre;
        private Label label3;
        private TextBox txtSku;
        private Label label2;
        private ComboBox cmbBodegas;
        private Label label7;
        private Label lblMessage;
        private Button btnVolver;
        private TextBox txtId;
        private Label label9;
        private NumericUpDown nupCantidad;
        private NumericUpDown nupStockMinimo;
    }
}