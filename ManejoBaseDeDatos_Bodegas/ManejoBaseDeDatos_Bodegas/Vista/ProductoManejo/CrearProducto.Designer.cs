namespace ManejoBaseDeDatos_Bodegas.Vista.ProductoManejo
{
    partial class CrearProducto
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
            groupBox1 = new GroupBox();
            nupStockMinimo = new NumericUpDown();
            label8 = new Label();
            label1 = new Label();
            nupCantidad = new NumericUpDown();
            cmbBodegas = new ComboBox();
            label7 = new Label();
            btnCrear = new Button();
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
            lblMessage = new Label();
            dgvProductos = new DataGridView();
            btnInicio = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nupStockMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nupStockMinimo);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(nupCantidad);
            groupBox1.Controls.Add(cmbBodegas);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(btnCrear);
            groupBox1.Controls.Add(cmbEstado);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtUnidadMedida);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtSku);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(328, 526);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Productos";
            // 
            // nupStockMinimo
            // 
            nupStockMinimo.Location = new Point(7, 441);
            nupStockMinimo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nupStockMinimo.Name = "nupStockMinimo";
            nupStockMinimo.Size = new Size(207, 23);
            nupStockMinimo.TabIndex = 26;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(7, 423);
            label8.Name = "label8";
            label8.Size = new Size(84, 15);
            label8.TabIndex = 19;
            label8.Text = "Stock Minimo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 368);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 17;
            label1.Text = "Cantidad:";
            // 
            // nupCantidad
            // 
            nupCantidad.Location = new Point(7, 386);
            nupCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nupCantidad.Name = "nupCantidad";
            nupCantidad.Size = new Size(207, 23);
            nupCantidad.TabIndex = 25;
            // 
            // cmbBodegas
            // 
            cmbBodegas.DisplayMember = "Nombre";
            cmbBodegas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBodegas.FormattingEnabled = true;
            cmbBodegas.Location = new Point(6, 333);
            cmbBodegas.Name = "cmbBodegas";
            cmbBodegas.Size = new Size(207, 23);
            cmbBodegas.TabIndex = 16;
            cmbBodegas.ValueMember = "IdBodega";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 315);
            label7.Name = "label7";
            label7.Size = new Size(50, 15);
            label7.TabIndex = 15;
            label7.Text = "Bodega:";
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(0, 488);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(75, 23);
            btnCrear.TabIndex = 13;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.DisplayMember = "NombreEstado";
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(6, 277);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(207, 23);
            cmbEstado.TabIndex = 11;
            cmbEstado.ValueMember = "IdEstado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 259);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 10;
            label6.Text = "Estado:";
            // 
            // txtUnidadMedida
            // 
            txtUnidadMedida.Location = new Point(6, 223);
            txtUnidadMedida.Name = "txtUnidadMedida";
            txtUnidadMedida.Size = new Size(208, 23);
            txtUnidadMedida.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 205);
            label5.Name = "label5";
            label5.Size = new Size(107, 15);
            label5.TabIndex = 8;
            label5.Text = "Unidad de Medida:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(5, 145);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(208, 47);
            txtDescripcion.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 127);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 6;
            label4.Text = "Descripcion:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(5, 91);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(208, 23);
            txtNombre.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 73);
            label3.Name = "label3";
            label3.Size = new Size(54, 15);
            label3.TabIndex = 4;
            label3.Text = "Nombre:";
            // 
            // txtSku
            // 
            txtSku.Location = new Point(6, 38);
            txtSku.Name = "txtSku";
            txtSku.Size = new Size(208, 23);
            txtSku.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 20);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 2;
            label2.Text = "SKU:";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(378, 500);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 14;
            lblMessage.Visible = false;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(378, 12);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(625, 485);
            dgvProductos.TabIndex = 3;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(928, 515);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(75, 23);
            btnInicio.TabIndex = 15;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // CrearProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1015, 550);
            Controls.Add(btnInicio);
            Controls.Add(dgvProductos);
            Controls.Add(groupBox1);
            Controls.Add(lblMessage);
            Name = "CrearProducto";
            Text = "CrearProducto";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nupStockMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnCrear;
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
        private Label lblMessage;
        private DataGridView dgvProductos;
        private Label label7;
        private ComboBox cmbBodegas;
        private Label label1;
        private Label label8;
        private Button btnInicio;
        private NumericUpDown nupStockMinimo;
        private NumericUpDown nupCantidad;
    }
}