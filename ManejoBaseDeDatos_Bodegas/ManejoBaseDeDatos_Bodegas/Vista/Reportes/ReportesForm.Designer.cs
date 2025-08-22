namespace ManejoBaseDeDatos_Bodegas.Vista.Reportes
{
    partial class ReportesForm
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
            dtpUno = new DateTimePicker();
            btnInicio = new Button();
            label1 = new Label();
            dgvReportes = new DataGridView();
            dtpDos = new DateTimePicker();
            btnActualizar = new Button();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            SuspendLayout();
            // 
            // dtpUno
            // 
            dtpUno.Location = new Point(520, 108);
            dtpUno.Name = "dtpUno";
            dtpUno.Size = new Size(246, 23);
            dtpUno.TabIndex = 0;
            dtpUno.ValueChanged += dtpUno_ValueChanged;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(713, 415);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(75, 23);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(337, 19);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 2;
            label1.Text = "Reportes";
            // 
            // dgvReportes
            // 
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Location = new Point(32, 74);
            dgvReportes.Name = "dgvReportes";
            dgvReportes.Size = new Size(467, 312);
            dgvReportes.TabIndex = 3;
            // 
            // dtpDos
            // 
            dtpDos.Location = new Point(520, 194);
            dtpDos.Name = "dtpDos";
            dtpDos.Size = new Size(246, 23);
            dtpDos.TabIndex = 4;
            dtpDos.ValueChanged += dtpDos_ValueChanged;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(227, 415);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 5;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(520, 74);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 6;
            label2.Text = "Desde:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(520, 167);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 7;
            label3.Text = "Hasta:";
            // 
            // ReportesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnActualizar);
            Controls.Add(dtpDos);
            Controls.Add(dgvReportes);
            Controls.Add(label1);
            Controls.Add(btnInicio);
            Controls.Add(dtpUno);
            Name = "ReportesForm";
            Text = "Reportes";
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpUno;
        private Button btnInicio;
        private Label label1;
        private DataGridView dgvReportes;
        private DateTimePicker dtpDos;
        private Button btnActualizar;
        private Label label2;
        private Label label3;
    }
}