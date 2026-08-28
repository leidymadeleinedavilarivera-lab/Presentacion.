namespace Presentacion
{
    partial class FrmGestionarCategorias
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
            btnProbarCategoria = new Button();
            dgvListaCategoria = new DataGridView();
            textBox1 = new TextBox();
            gbDatosCategoria = new GroupBox();
            btnCrearCategoria = new Button();
            label1 = new Label();
            txtDescripcion = new TextBox();
            label2 = new Label();
            txtNombre = new TextBox();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListaCategoria).BeginInit();
            gbDatosCategoria.SuspendLayout();
            SuspendLayout();
            // 
            // btnProbarCategoria
            // 
            btnProbarCategoria.Location = new Point(421, 48);
            btnProbarCategoria.Name = "btnProbarCategoria";
            btnProbarCategoria.Size = new Size(158, 23);
            btnProbarCategoria.TabIndex = 0;
            btnProbarCategoria.Text = "Probar Categoria ";
            btnProbarCategoria.TextAlign = ContentAlignment.BottomCenter;
            btnProbarCategoria.UseVisualStyleBackColor = true;
            btnProbarCategoria.Click += btnProbarCategoria_Click;
            // 
            // dgvListaCategoria
            // 
            dgvListaCategoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListaCategoria.Location = new Point(25, 237);
            dgvListaCategoria.Name = "dgvListaCategoria";
            dgvListaCategoria.Size = new Size(482, 199);
            dgvListaCategoria.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(370, 44);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(8, 23);
            textBox1.TabIndex = 2;
            // 
            // gbDatosCategoria
            // 
            gbDatosCategoria.Controls.Add(btnLimpiar);
            gbDatosCategoria.Controls.Add(btnCrearCategoria);
            gbDatosCategoria.Controls.Add(label1);
            gbDatosCategoria.Controls.Add(txtDescripcion);
            gbDatosCategoria.Controls.Add(label2);
            gbDatosCategoria.Controls.Add(txtNombre);
            gbDatosCategoria.Location = new Point(12, 12);
            gbDatosCategoria.Name = "gbDatosCategoria";
            gbDatosCategoria.Size = new Size(366, 162);
            gbDatosCategoria.TabIndex = 3;
            gbDatosCategoria.TabStop = false;
            gbDatosCategoria.Text = "Datos de la Categoria";
            // 
            // btnCrearCategoria
            // 
            btnCrearCategoria.BackColor = Color.FromArgb(192, 255, 192);
            btnCrearCategoria.Location = new Point(50, 115);
            btnCrearCategoria.Name = "btnCrearCategoria";
            btnCrearCategoria.Size = new Size(135, 30);
            btnCrearCategoria.TabIndex = 5;
            btnCrearCategoria.Text = "&Crear Categoria";
            btnCrearCategoria.UseVisualStyleBackColor = false;
            btnCrearCategoria.Click += btnCrearCategoria_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 40);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 4;
            label1.Text = "Nombre";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(116, 61);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(154, 23);
            txtDescripcion.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 61);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 2;
            label2.Text = "Descripción";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(116, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(154, 23);
            txtNombre.TabIndex = 1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(192, 255, 255);
            btnLimpiar.Location = new Point(237, 115);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(81, 30);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FrmGestionarCategorias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(635, 448);
            Controls.Add(gbDatosCategoria);
            Controls.Add(textBox1);
            Controls.Add(dgvListaCategoria);
            Controls.Add(btnProbarCategoria);
            Name = "FrmGestionarCategorias";
            Text = "Form1";
            Load += FrmGestionarCategorias_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListaCategoria).EndInit();
            gbDatosCategoria.ResumeLayout(false);
            gbDatosCategoria.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProbarCategoria;
        private DataGridView dgvListaCategoria;
        private TextBox textBox1;
        private GroupBox gbDatosCategoria;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private Label label2;
        private Label label1;
        private Button btnCrearCategoria;
        private Button btnLimpiar;
    }
}
