namespace ManejoBaseDeDatos_Bodegas.Vista.MovimientoEntreBodegasInsertar
{
    partial class AceptarRechazar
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
            button1 = new Button();
            lblMessage = new Label();
            gpBox = new GroupBox();
            btnRechazar = new Button();
            btnAceptar = new Button();
            nupCantidad = new NumericUpDown();
            btnSolicitarTraspaso = new Button();
            label2 = new Label();
            cmbBodegaDestino = new ComboBox();
            label4 = new Label();
            cmbProducto = new ComboBox();
            label3 = new Label();
            cmbBodegaOrigen = new ComboBox();
            label1 = new Label();
            dgvTraspasos = new DataGridView();
            cmbTipos = new ComboBox();
            label5 = new Label();
            gpBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTraspasos).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(713, 420);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "Inicio";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(18, 416);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 7;
            lblMessage.Visible = false;
            // 
            // gpBox
            // 
            gpBox.Controls.Add(btnRechazar);
            gpBox.Controls.Add(btnAceptar);
            gpBox.Controls.Add(nupCantidad);
            gpBox.Controls.Add(btnSolicitarTraspaso);
            gpBox.Controls.Add(label2);
            gpBox.Controls.Add(cmbBodegaDestino);
            gpBox.Controls.Add(label4);
            gpBox.Controls.Add(cmbProducto);
            gpBox.Controls.Add(label3);
            gpBox.Controls.Add(cmbBodegaOrigen);
            gpBox.Controls.Add(label1);
            gpBox.Location = new Point(12, 66);
            gpBox.Name = "gpBox";
            gpBox.Size = new Size(252, 327);
            gpBox.TabIndex = 6;
            gpBox.TabStop = false;
            gpBox.Text = "Solicitar Traspasos:";
            // 
            // btnRechazar
            // 
            btnRechazar.Location = new Point(155, 265);
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Size = new Size(75, 23);
            btnRechazar.TabIndex = 13;
            btnRechazar.Text = "Rechazar";
            btnRechazar.UseVisualStyleBackColor = true;
            btnRechazar.Click += btnRechazar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(6, 265);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 12;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // nupCantidad
            // 
            nupCantidad.Location = new Point(6, 140);
            nupCantidad.Name = "nupCantidad";
            nupCantidad.ReadOnly = true;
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
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 174);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 3;
            label2.Text = "Bodega Destino:";
            // 
            // cmbBodegaDestino
            // 
            cmbBodegaDestino.DisplayMember = "Nombre";
            cmbBodegaDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBodegaDestino.Enabled = false;
            cmbBodegaDestino.FormattingEnabled = true;
            cmbBodegaDestino.Location = new Point(6, 192);
            cmbBodegaDestino.Name = "cmbBodegaDestino";
            cmbBodegaDestino.Size = new Size(224, 23);
            cmbBodegaDestino.TabIndex = 4;
            cmbBodegaDestino.ValueMember = "IdBodega";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 122);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 7;
            label4.Text = "Cantidad:";
            // 
            // cmbProducto
            // 
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.Enabled = false;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(6, 87);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(224, 23);
            cmbProducto.TabIndex = 6;
            cmbProducto.ValueMember = "IdProducto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 69);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 5;
            label3.Text = "Producto:";
            // 
            // cmbBodegaOrigen
            // 
            cmbBodegaOrigen.DisplayMember = "Nombre";
            cmbBodegaOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBodegaOrigen.Enabled = false;
            cmbBodegaOrigen.FormattingEnabled = true;
            cmbBodegaOrigen.Location = new Point(6, 40);
            cmbBodegaOrigen.Name = "cmbBodegaOrigen";
            cmbBodegaOrigen.Size = new Size(224, 23);
            cmbBodegaOrigen.TabIndex = 1;
            cmbBodegaOrigen.ValueMember = "IdBodega";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 22);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Bodega Origen:";
            // 
            // dgvTraspasos
            // 
            dgvTraspasos.AllowUserToAddRows = false;
            dgvTraspasos.AllowUserToDeleteRows = false;
            dgvTraspasos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTraspasos.Location = new Point(286, 19);
            dgvTraspasos.Name = "dgvTraspasos";
            dgvTraspasos.ReadOnly = true;
            dgvTraspasos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTraspasos.Size = new Size(502, 374);
            dgvTraspasos.TabIndex = 5;
            dgvTraspasos.CellClick += dgvTraspasos_CellClick;
            // 
            // cmbTipos
            // 
            cmbTipos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipos.FormattingEnabled = true;
            cmbTipos.Location = new Point(18, 37);
            cmbTipos.Name = "cmbTipos";
            cmbTipos.Size = new Size(144, 23);
            cmbTipos.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 19);
            label5.Name = "label5";
            label5.Size = new Size(34, 15);
            label5.TabIndex = 10;
            label5.Text = "Tipo:";
            // 
            // AceptarRechazar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(cmbTipos);
            Controls.Add(button1);
            Controls.Add(lblMessage);
            Controls.Add(gpBox);
            Controls.Add(dgvTraspasos);
            Name = "AceptarRechazar";
            Text = "AceptarRechazar";
            gpBox.ResumeLayout(false);
            gpBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nupCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTraspasos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label lblMessage;
        private GroupBox gpBox;
        private NumericUpDown nupCantidad;
        private Button btnSolicitarTraspaso;
        private Label label2;
        private ComboBox cmbBodegaDestino;
        private Label label4;
        private ComboBox cmbProducto;
        private Label label3;
        private ComboBox cmbBodegaOrigen;
        private Label label1;
        private DataGridView dgvTraspasos;
        private ComboBox cmbTipos;
        private Label label5;
        private Button btnAceptar;
        private Button btnRechazar;
    }
}