namespace ConexionBaseDeDatos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.butConectar = new System.Windows.Forms.Button();
            this.butDesconectar = new System.Windows.Forms.Button();
            this.labConnect = new System.Windows.Forms.Label();
            this.butInsertFormulario = new System.Windows.Forms.Button();
            this.labFormulario = new System.Windows.Forms.Label();
            this.labJobTitle = new System.Windows.Forms.Label();
            this.labMinSalary = new System.Windows.Forms.Label();
            this.labMaxSalary = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.numMinSalary = new System.Windows.Forms.NumericUpDown();
            this.numMaxSalary = new System.Windows.Forms.NumericUpDown();
            this.labJob = new System.Windows.Forms.Label();
            this.lisJobs = new System.Windows.Forms.ListBox();
            this.butSelect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSalary)).BeginInit();
            this.SuspendLayout();
            // 
            // butConectar
            // 
            this.butConectar.Location = new System.Drawing.Point(59, 80);
            this.butConectar.Name = "butConectar";
            this.butConectar.Size = new System.Drawing.Size(145, 40);
            this.butConectar.TabIndex = 0;
            this.butConectar.Text = "Conectar";
            this.butConectar.UseVisualStyleBackColor = true;
            this.butConectar.Click += new System.EventHandler(this.butConectar_Click);
            // 
            // butDesconectar
            // 
            this.butDesconectar.Location = new System.Drawing.Point(297, 80);
            this.butDesconectar.Name = "butDesconectar";
            this.butDesconectar.Size = new System.Drawing.Size(143, 40);
            this.butDesconectar.TabIndex = 1;
            this.butDesconectar.Text = "Desconectar";
            this.butDesconectar.UseVisualStyleBackColor = true;
            this.butDesconectar.Click += new System.EventHandler(this.butDesconectar_Click);
            // 
            // labConnect
            // 
            this.labConnect.BackColor = System.Drawing.Color.Red;
            this.labConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labConnect.Location = new System.Drawing.Point(52, 19);
            this.labConnect.Name = "labConnect";
            this.labConnect.Size = new System.Drawing.Size(414, 45);
            this.labConnect.TabIndex = 2;
            this.labConnect.Text = "CLOSED";
            this.labConnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // butInsertFormulario
            // 
            this.butInsertFormulario.Location = new System.Drawing.Point(177, 336);
            this.butInsertFormulario.Name = "butInsertFormulario";
            this.butInsertFormulario.Size = new System.Drawing.Size(131, 51);
            this.butInsertFormulario.TabIndex = 4;
            this.butInsertFormulario.Text = "Insert";
            this.butInsertFormulario.UseVisualStyleBackColor = true;
            this.butInsertFormulario.Click += new System.EventHandler(this.butInsertFormulario_Click);
            // 
            // labFormulario
            // 
            this.labFormulario.AutoSize = true;
            this.labFormulario.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labFormulario.Location = new System.Drawing.Point(87, 135);
            this.labFormulario.Name = "labFormulario";
            this.labFormulario.Size = new System.Drawing.Size(315, 29);
            this.labFormulario.TabIndex = 5;
            this.labFormulario.Text = "FORMULARIO NUEVO JOB";
            // 
            // labJobTitle
            // 
            this.labJobTitle.AutoSize = true;
            this.labJobTitle.Location = new System.Drawing.Point(56, 188);
            this.labJobTitle.Name = "labJobTitle";
            this.labJobTitle.Size = new System.Drawing.Size(33, 16);
            this.labJobTitle.TabIndex = 6;
            this.labJobTitle.Text = "Title";
            // 
            // labMinSalary
            // 
            this.labMinSalary.AutoSize = true;
            this.labMinSalary.Location = new System.Drawing.Point(56, 223);
            this.labMinSalary.Name = "labMinSalary";
            this.labMinSalary.Size = new System.Drawing.Size(73, 16);
            this.labMinSalary.TabIndex = 7;
            this.labMinSalary.Text = "Min. Salary";
            // 
            // labMaxSalary
            // 
            this.labMaxSalary.AutoSize = true;
            this.labMaxSalary.Location = new System.Drawing.Point(56, 270);
            this.labMaxSalary.Name = "labMaxSalary";
            this.labMaxSalary.Size = new System.Drawing.Size(77, 16);
            this.labMaxSalary.TabIndex = 8;
            this.labMaxSalary.Text = "Max. Salary";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(168, 182);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(152, 22);
            this.txtTitle.TabIndex = 9;
            // 
            // numMinSalary
            // 
            this.numMinSalary.Location = new System.Drawing.Point(168, 223);
            this.numMinSalary.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numMinSalary.Name = "numMinSalary";
            this.numMinSalary.Size = new System.Drawing.Size(152, 22);
            this.numMinSalary.TabIndex = 12;
            // 
            // numMaxSalary
            // 
            this.numMaxSalary.Location = new System.Drawing.Point(168, 264);
            this.numMaxSalary.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.numMaxSalary.Name = "numMaxSalary";
            this.numMaxSalary.Size = new System.Drawing.Size(152, 22);
            this.numMaxSalary.TabIndex = 13;
            // 
            // labJob
            // 
            this.labJob.AutoSize = true;
            this.labJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labJob.Location = new System.Drawing.Point(515, 135);
            this.labJob.Name = "labJob";
            this.labJob.Size = new System.Drawing.Size(295, 29);
            this.labJob.TabIndex = 14;
            this.labJob.Text = "MOSTRAR TODOS JOBS";
            // 
            // lisJobs
            // 
            this.lisJobs.FormattingEnabled = true;
            this.lisJobs.ItemHeight = 16;
            this.lisJobs.Location = new System.Drawing.Point(466, 182);
            this.lisJobs.Name = "lisJobs";
            this.lisJobs.Size = new System.Drawing.Size(411, 132);
            this.lisJobs.TabIndex = 15;
            // 
            // butSelect
            // 
            this.butSelect.Location = new System.Drawing.Point(626, 336);
            this.butSelect.Name = "butSelect";
            this.butSelect.Size = new System.Drawing.Size(94, 50);
            this.butSelect.TabIndex = 16;
            this.butSelect.Text = "Select";
            this.butSelect.UseVisualStyleBackColor = true;
            this.butSelect.Click += new System.EventHandler(this.butSelect_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 438);
            this.Controls.Add(this.butSelect);
            this.Controls.Add(this.lisJobs);
            this.Controls.Add(this.labJob);
            this.Controls.Add(this.numMaxSalary);
            this.Controls.Add(this.numMinSalary);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.labMaxSalary);
            this.Controls.Add(this.labMinSalary);
            this.Controls.Add(this.labJobTitle);
            this.Controls.Add(this.labFormulario);
            this.Controls.Add(this.butInsertFormulario);
            this.Controls.Add(this.labConnect);
            this.Controls.Add(this.butDesconectar);
            this.Controls.Add(this.butConectar);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numMinSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSalary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butConectar;
        private System.Windows.Forms.Button butDesconectar;
        private System.Windows.Forms.Label labConnect;
        private System.Windows.Forms.Button butInsertFormulario;
        private System.Windows.Forms.Label labFormulario;
        private System.Windows.Forms.Label labJobTitle;
        private System.Windows.Forms.Label labMinSalary;
        private System.Windows.Forms.Label labMaxSalary;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.NumericUpDown numMinSalary;
        private System.Windows.Forms.NumericUpDown numMaxSalary;
        private System.Windows.Forms.Label labJob;
        private System.Windows.Forms.ListBox lisJobs;
        private System.Windows.Forms.Button butSelect;
    }
}

