namespace ManejoBaseDeDatos_Bodegas.Vista
{
    partial class TraspasosForm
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
            dgvTraspasos = new DataGridView();
            groupBox1 = new GroupBox();
            nupCantidad = new NumericUpDown();
            btnSolicitarTraspaso = new Button();
            txtDescripcion = new TextBox();
            label5 = new Label();
            label2 = new Label();
            cmbBodegaDestino = new ComboBox();
            label4 = new Label();
            cmbProducto = new ComboBox();
            label3 = new Label();
            lblStockOrigen = new Label();
            cmbBodegaOrigen = new ComboBox();
            label1 = new Label();
            lblMessage = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTraspasos).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).BeginInit();
            SuspendLayout();
            // 
            // dgvTraspasos
            // 
            dgvTraspasos.AllowUserToAddRows = false;
            dgvTraspasos.AllowUserToDeleteRows = false;
            dgvTraspasos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTraspasos.Location = new Point(286, 12);
            dgvTraspasos.Name = "dgvTraspasos";
            dgvTraspasos.ReadOnly = true;
            dgvTraspasos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTraspasos.Size = new Size(502, 379);
            dgvTraspasos.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nupCantidad);
            groupBox1.Controls.Add(btnSolicitarTraspaso);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cmbBodegaDestino);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cmbProducto);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lblStockOrigen);
            groupBox1.Controls.Add(cmbBodegaOrigen);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(252, 379);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Solicitar Traspasos:";
            // 
            // nupCantidad
            // 
            nupCantidad.Location = new Point(6, 169);
            nupCantidad.Name = "nupCantidad";
            nupCantidad.Size = new Size(224, 23);
            nupCantidad.TabIndex = 4;
            // 
            // btnSolicitarTraspaso
            // 
            btnSolicitarTraspaso.Location = new Point(43, 350);
            btnSolicitarTraspaso.Name = "btnSolicitarTraspaso";
            btnSolicitarTraspaso.Size = new Size(119, 23);
            btnSolicitarTraspaso.TabIndex = 11;
            btnSolicitarTraspaso.Text = "Solicitar Traspaso";
            btnSolicitarTraspaso.UseVisualStyleBackColor = true;
            btnSolicitarTraspaso.Click += btnSolicitarTraspaso_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(6, 225);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(224, 49);
            txtDescripcion.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 207);
            label5.Name = "label5";
            label5.Size = new Size(72, 15);
            label5.TabIndex = 9;
            label5.Text = "Descripcion:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 286);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 3;
            label2.Text = "Bodega Destino:";
            // 
            // cmbBodegaDestino
            // 
            cmbBodegaDestino.DisplayMember = "Nombre";
            cmbBodegaDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBodegaDestino.FormattingEnabled = true;
            cmbBodegaDestino.Location = new Point(6, 304);
            cmbBodegaDestino.Name = "cmbBodegaDestino";
            cmbBodegaDestino.Size = new Size(224, 23);
            cmbBodegaDestino.TabIndex = 4;
            cmbBodegaDestino.ValueMember = "IdBodega";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 151);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 7;
            label4.Text = "Cantidad:";
            // 
            // cmbProducto
            // 
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(6, 116);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(224, 23);
            cmbProducto.TabIndex = 6;
            cmbProducto.ValueMember = "IdProducto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 98);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 5;
            label3.Text = "Producto:";
            // 
            // lblStockOrigen
            // 
            lblStockOrigen.AutoSize = true;
            lblStockOrigen.Location = new Point(6, 72);
            lblStockOrigen.Name = "lblStockOrigen";
            lblStockOrigen.Size = new Size(47, 15);
            lblStockOrigen.TabIndex = 2;
            lblStockOrigen.Text = "Stock: -";
            // 
            // cmbBodegaOrigen
            // 
            cmbBodegaOrigen.DisplayMember = "Nombre";
            cmbBodegaOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBodegaOrigen.FormattingEnabled = true;
            cmbBodegaOrigen.Location = new Point(6, 37);
            cmbBodegaOrigen.Name = "cmbBodegaOrigen";
            cmbBodegaOrigen.Size = new Size(224, 23);
            cmbBodegaOrigen.TabIndex = 1;
            cmbBodegaOrigen.ValueMember = "IdBodega";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Bodega Origen:";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(18, 424);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 3;
            lblMessage.Visible = false;
            // 
            // button1
            // 
            button1.Location = new Point(713, 424);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Inicio";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // TraspasosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 468);
            Controls.Add(button1);
            Controls.Add(lblMessage);
            Controls.Add(groupBox1);
            Controls.Add(dgvTraspasos);
            Name = "TraspasosForm";
            Text = "TraspasosForm";
            ((System.ComponentModel.ISupportInitialize)dgvTraspasos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTraspasos;
        private GroupBox groupBox1;
        private ComboBox cmbBodegaOrigen;
        private Label label1;
        private ComboBox cmbProducto;
        private Label label3;
        private ComboBox cmbBodegaDestino;
        private Label label2;
        private Label lblStockOrigen;
        private TextBox txtDescripcion;
        private Label label5;
        private Label label4;
        private Button btnSolicitarTraspaso;
        private Label lblMessage;
        private NumericUpDown nupCantidad;
        private Button button1;
    }
}