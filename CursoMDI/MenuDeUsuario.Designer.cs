namespace CursoMDI
{
    partial class MenuDeUsuario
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
            groupBox1 = new GroupBox();
            lbl_nombre = new Label();
            lbl_apellido = new Label();
            lbl_direccion = new Label();
            txt_nombre = new TextBox();
            txt_apellido = new TextBox();
            txt_direccion = new TextBox();
            lbl_datos = new Label();
            btn_guardar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_guardar);
            groupBox1.Controls.Add(lbl_datos);
            groupBox1.Controls.Add(txt_direccion);
            groupBox1.Controls.Add(txt_apellido);
            groupBox1.Controls.Add(txt_nombre);
            groupBox1.Controls.Add(lbl_direccion);
            groupBox1.Controls.Add(lbl_apellido);
            groupBox1.Controls.Add(lbl_nombre);
            groupBox1.Location = new Point(73, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(565, 312);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Altas de Clientes";
            // 
            // lbl_nombre
            // 
            lbl_nombre.AutoSize = true;
            lbl_nombre.Location = new Point(69, 41);
            lbl_nombre.Name = "lbl_nombre";
            lbl_nombre.Size = new Size(51, 15);
            lbl_nombre.TabIndex = 0;
            lbl_nombre.Text = "Nombre";
            lbl_nombre.Click += label1_Click;
            // 
            // lbl_apellido
            // 
            lbl_apellido.AutoSize = true;
            lbl_apellido.Location = new Point(69, 83);
            lbl_apellido.Name = "lbl_apellido";
            lbl_apellido.Size = new Size(51, 15);
            lbl_apellido.TabIndex = 1;
            lbl_apellido.Text = "Apellido";
            lbl_apellido.Click += label2_Click;
            // 
            // lbl_direccion
            // 
            lbl_direccion.AutoSize = true;
            lbl_direccion.Location = new Point(69, 130);
            lbl_direccion.Name = "lbl_direccion";
            lbl_direccion.Size = new Size(57, 15);
            lbl_direccion.TabIndex = 2;
            lbl_direccion.Text = "Dirección";
            // 
            // txt_nombre
            // 
            txt_nombre.Location = new Point(194, 33);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(100, 23);
            txt_nombre.TabIndex = 3;
            // 
            // txt_apellido
            // 
            txt_apellido.Location = new Point(194, 83);
            txt_apellido.Name = "txt_apellido";
            txt_apellido.Size = new Size(100, 23);
            txt_apellido.TabIndex = 4;
            // 
            // txt_direccion
            // 
            txt_direccion.Location = new Point(194, 127);
            txt_direccion.Name = "txt_direccion";
            txt_direccion.Size = new Size(100, 23);
            txt_direccion.TabIndex = 5;
            // 
            // lbl_datos
            // 
            lbl_datos.BackColor = Color.FromArgb(192, 255, 255);
            lbl_datos.Location = new Point(30, 227);
            lbl_datos.Name = "lbl_datos";
            lbl_datos.Size = new Size(191, 55);
            lbl_datos.TabIndex = 6;
            // 
            // btn_guardar
            // 
            btn_guardar.Location = new Point(352, 259);
            btn_guardar.Name = "btn_guardar";
            btn_guardar.Size = new Size(75, 23);
            btn_guardar.TabIndex = 7;
            btn_guardar.Text = "Guardar";
            btn_guardar.UseVisualStyleBackColor = true;
            btn_guardar.Click += btn_guardar_Click;
            // 
            // MenuDeUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "MenuDeUsuario";
            Text = "MenuDeUsuario";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btn_guardar;
        private Label lbl_datos;
        private TextBox txt_direccion;
        private TextBox txt_apellido;
        private TextBox txt_nombre;
        private Label lbl_direccion;
        private Label lbl_apellido;
        private Label lbl_nombre;
    }
}