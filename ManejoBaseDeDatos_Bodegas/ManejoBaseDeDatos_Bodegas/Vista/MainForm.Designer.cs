namespace ManejoBaseDeDatos_Bodegas.Vista
{
    partial class MainForm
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
            lblWelcomeMessage = new Label();
            lblUserRole = new Label();
            btnLogout = new Button();
            pnlNavigation = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblWelcomeMessage
            // 
            lblWelcomeMessage.AutoSize = true;
            lblWelcomeMessage.Location = new Point(34, 24);
            lblWelcomeMessage.Name = "lblWelcomeMessage";
            lblWelcomeMessage.Size = new Size(72, 15);
            lblWelcomeMessage.TabIndex = 0;
            lblWelcomeMessage.Text = "!Bienvenido!";
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.Location = new Point(36, 51);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(27, 15);
            lblUserRole.TabIndex = 1;
            lblUserRole.Text = "Rol:";
            lblUserRole.Visible = false;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(37, 385);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Cerrar Sesion";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlNavigation
            // 
            pnlNavigation.AutoScroll = true;
            pnlNavigation.Location = new Point(148, 51);
            pnlNavigation.Name = "pnlNavigation";
            pnlNavigation.RightToLeft = RightToLeft.No;
            pnlNavigation.Size = new Size(522, 357);
            pnlNavigation.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlNavigation);
            Controls.Add(btnLogout);
            Controls.Add(lblUserRole);
            Controls.Add(lblWelcomeMessage);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcomeMessage;
        private Label lblUserRole;
        private Button btnLogout;
        private FlowLayoutPanel pnlNavigation;
    }
}