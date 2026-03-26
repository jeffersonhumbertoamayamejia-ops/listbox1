namespace listbox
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
            cmbcontinente = new ComboBox();
            btnagg = new Button();
            btncargar = new Button();
            btnborrar = new Button();
            lstpais = new ListBox();
            lstlista = new ListBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // cmbcontinente
            // 
            cmbcontinente.FormattingEnabled = true;
            cmbcontinente.Location = new Point(253, 90);
            cmbcontinente.Name = "cmbcontinente";
            cmbcontinente.Size = new Size(182, 33);
            cmbcontinente.TabIndex = 0;
            // 
            // btnagg
            // 
            btnagg.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnagg.Location = new Point(510, 89);
            btnagg.Name = "btnagg";
            btnagg.Size = new Size(112, 34);
            btnagg.TabIndex = 1;
            btnagg.Text = "Agregar";
            btnagg.UseVisualStyleBackColor = true;
            btnagg.Click += btnagg_Click;
            // 
            // btncargar
            // 
            btncargar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btncargar.Location = new Point(292, 188);
            btncargar.Name = "btncargar";
            btncargar.Size = new Size(112, 34);
            btncargar.TabIndex = 2;
            btncargar.Text = "Cargar";
            btncargar.UseVisualStyleBackColor = true;
            btncargar.Click += btncargar_Click;
            // 
            // btnborrar
            // 
            btnborrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnborrar.Location = new Point(292, 268);
            btnborrar.Name = "btnborrar";
            btnborrar.Size = new Size(112, 34);
            btnborrar.TabIndex = 3;
            btnborrar.Text = "Borrar";
            btnborrar.UseVisualStyleBackColor = true;
            btnborrar.Click += btnborrar_Click;
            // 
            // lstpais
            // 
            lstpais.FormattingEnabled = true;
            lstpais.Location = new Point(60, 188);
            lstpais.Name = "lstpais";
            lstpais.Size = new Size(180, 129);
            lstpais.TabIndex = 4;
            // 
            // lstlista
            // 
            lstlista.FormattingEnabled = true;
            lstlista.Location = new Point(469, 188);
            lstlista.Name = "lstlista";
            lstlista.Size = new Size(180, 129);
            lstlista.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(60, 98);
            label1.Name = "label1";
            label1.Size = new Size(114, 25);
            label1.TabIndex = 6;
            label1.Text = "Continentes";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(lstlista);
            Controls.Add(lstpais);
            Controls.Add(btnborrar);
            Controls.Add(btncargar);
            Controls.Add(btnagg);
            Controls.Add(cmbcontinente);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Uso de listbox";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbcontinente;
        private Button btnagg;
        private Button btncargar;
        private Button btnborrar;
        private ListBox lstpais;
        private ListBox lstlista;
        private Label label1;
    }
}
