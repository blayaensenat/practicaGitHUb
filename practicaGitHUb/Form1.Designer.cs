namespace practicaGitHUb
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTexto = new Label();
            txtTelegrama = new TextBox();
            btnCalcular = new Button();
            txtPrecio = new TextBox();
            lblPrecio = new Label();
            chkUrgente = new CheckBox();
            SuspendLayout();
            // 
            // lblTexto
            // 
            lblTexto.AutoSize = true;
            lblTexto.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTexto.Location = new Point(51, 56);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(76, 32);
            lblTexto.TabIndex = 6;
            lblTexto.Text = "Texto";
            // 
            // txtTelegrama
            // 
            txtTelegrama.Location = new Point(45, 91);
            txtTelegrama.Multiline = true;
            txtTelegrama.Name = "txtTelegrama";
            txtTelegrama.Size = new Size(616, 118);
            txtTelegrama.TabIndex = 5;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(472, 380);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(213, 80);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(137, 413);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.ReadOnly = true;
            txtPrecio.Size = new Size(142, 23);
            txtPrecio.TabIndex = 9;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(56, 409);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(71, 25);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Coste: ";
            // 
            // chkUrgente
            // 
            chkUrgente.AutoSize = true;
            chkUrgente.Location = new Point(56, 330);
            chkUrgente.Name = "chkUrgente";
            chkUrgente.Size = new Size(76, 19);
            chkUrgente.TabIndex = 7;
            chkUrgente.Text = "Urgente ?";
            chkUrgente.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 588);
            Controls.Add(btnCalcular);
            Controls.Add(txtPrecio);
            Controls.Add(lblPrecio);
            Controls.Add(chkUrgente);
            Controls.Add(lblTexto);
            Controls.Add(txtTelegrama);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTexto;
        private TextBox txtTelegrama;
        private Button btnCalcular;
        private TextBox txtPrecio;
        private Label lblPrecio;
        private CheckBox chkUrgente;
    }
}
