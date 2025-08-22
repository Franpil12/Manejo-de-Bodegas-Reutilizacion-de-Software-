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
            label1 = new Label();
            cmbBodegaOrigen = new ComboBox();
            lblStockOrigen = new Label();
            label2 = new Label();
            cmbBodegaDestino = new ComboBox();
            label3 = new Label();
            cmbProducto = new ComboBox();
            label4 = new Label();
            txtCantidad = new TextBox();
            label5 = new Label();
            txtDescripcion = new TextBox();
            btnSolicitarTraspaso = new Button();
            groupBox2 = new GroupBox();
            btnAprobarTraspaso = new Button();
            btnRechazarTraspaso = new Button();
            lblMessage = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTraspasos).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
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
            groupBox1.Controls.Add(btnSolicitarTraspaso);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtCantidad);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cmbProducto);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cmbBodegaDestino);
            groupBox1.Controls.Add(label2);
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Bodega Origen:";
            // 
            // cmbBodegaOrigen
            // 
            cmbBodegaOrigen.DisplayMember = "Nombre";
            cmbBodegaOrigen.FormattingEnabled = true;
            cmbBodegaOrigen.Location = new Point(6, 37);
            cmbBodegaOrigen.Name = "cmbBodegaOrigen";
            cmbBodegaOrigen.Size = new Size(224, 23);
            cmbBodegaOrigen.TabIndex = 1;
            cmbBodegaOrigen.ValueMember = "IdBodega";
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 100);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 3;
            label2.Text = "Bodega Destino:";
            // 
            // cmbBodegaDestino
            // 
            cmbBodegaDestino.DisplayMember = "Nombre";
            cmbBodegaDestino.FormattingEnabled = true;
            cmbBodegaDestino.Location = new Point(6, 118);
            cmbBodegaDestino.Name = "cmbBodegaDestino";
            cmbBodegaDestino.Size = new Size(224, 23);
            cmbBodegaDestino.TabIndex = 4;
            cmbBodegaDestino.ValueMember = "IdBodega";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 158);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 5;
            label3.Text = "Producto:";
            // 
            // cmbProducto
            // 
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(6, 176);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(224, 23);
            cmbProducto.TabIndex = 6;
            cmbProducto.ValueMember = "IdProducto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 211);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 7;
            label4.Text = "Cantidad:";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(6, 229);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(224, 23);
            txtCantidad.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 267);
            label5.Name = "label5";
            label5.Size = new Size(72, 15);
            label5.TabIndex = 9;
            label5.Text = "Descripcion:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(6, 285);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(224, 49);
            txtDescripcion.TabIndex = 10;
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
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRechazarTraspaso);
            groupBox2.Controls.Add(btnAprobarTraspaso);
            groupBox2.Location = new Point(12, 403);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(252, 53);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Gestion de Traspasos Pendientes:";
            // 
            // btnAprobarTraspaso
            // 
            btnAprobarTraspaso.Location = new Point(24, 24);
            btnAprobarTraspaso.Name = "btnAprobarTraspaso";
            btnAprobarTraspaso.Size = new Size(75, 23);
            btnAprobarTraspaso.TabIndex = 0;
            btnAprobarTraspaso.Text = "Aprobar";
            btnAprobarTraspaso.UseVisualStyleBackColor = true;
            btnAprobarTraspaso.Click += btnAprobarTraspaso_Click;
            // 
            // btnRechazarTraspaso
            // 
            btnRechazarTraspaso.Location = new Point(127, 24);
            btnRechazarTraspaso.Name = "btnRechazarTraspaso";
            btnRechazarTraspaso.Size = new Size(75, 23);
            btnRechazarTraspaso.TabIndex = 1;
            btnRechazarTraspaso.Text = "Rechazar";
            btnRechazarTraspaso.UseVisualStyleBackColor = true;
            btnRechazarTraspaso.Click += btnRechazarTraspaso_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(293, 423);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 3;
            lblMessage.Visible = false;
            // 
            // TraspasosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 468);
            Controls.Add(lblMessage);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvTraspasos);
            Name = "TraspasosForm";
            Text = "TraspasosForm";
            ((System.ComponentModel.ISupportInitialize)dgvTraspasos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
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
        private TextBox txtCantidad;
        private Label label4;
        private Button btnSolicitarTraspaso;
        private GroupBox groupBox2;
        private Button btnAprobarTraspaso;
        private Button btnRechazarTraspaso;
        private Label lblMessage;
    }
}