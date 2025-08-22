namespace ManejoBaseDeDatos_Bodegas.Vista
{
    partial class Bodegas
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
            dgvBodegas = new DataGridView();
            button1 = new Button();
            btnPagCrear = new Button();
            btnPagEditar = new Button();
            label1 = new Label();
            lblMessage = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBodegas).BeginInit();
            SuspendLayout();
            // 
            // dgvBodegas
            // 
            dgvBodegas.AllowUserToAddRows = false;
            dgvBodegas.AllowUserToDeleteRows = false;
            dgvBodegas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBodegas.Location = new Point(216, 27);
            dgvBodegas.Name = "dgvBodegas";
            dgvBodegas.ReadOnly = true;
            dgvBodegas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBodegas.Size = new Size(542, 373);
            dgvBodegas.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(630, 415);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Inicio";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnPagCrear
            // 
            btnPagCrear.Location = new Point(17, 55);
            btnPagCrear.Name = "btnPagCrear";
            btnPagCrear.Size = new Size(75, 23);
            btnPagCrear.TabIndex = 14;
            btnPagCrear.Text = "Crear";
            btnPagCrear.UseVisualStyleBackColor = true;
            btnPagCrear.Click += btnPagCrear_Click;
            // 
            // btnPagEditar
            // 
            btnPagEditar.Location = new Point(17, 108);
            btnPagEditar.Name = "btnPagEditar";
            btnPagEditar.Size = new Size(75, 23);
            btnPagEditar.TabIndex = 15;
            btnPagEditar.Text = "Editar";
            btnPagEditar.UseVisualStyleBackColor = true;
            btnPagEditar.Click += btnPagEditar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 27);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 17;
            label1.Text = "Funciones";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(17, 385);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 19;
            lblMessage.Visible = false;
            // 
            // Bodegas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMessage);
            Controls.Add(label1);
            Controls.Add(btnPagEditar);
            Controls.Add(btnPagCrear);
            Controls.Add(button1);
            Controls.Add(dgvBodegas);
            Name = "Bodegas";
            Text = "Bodegas";
            ((System.ComponentModel.ISupportInitialize)dgvBodegas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvBodegas;
        private Button button1;
        private Button btnPagCrear;
        private Button btnPagEditar;
        private Label label1;
        private Label lblMessage;
    }
}