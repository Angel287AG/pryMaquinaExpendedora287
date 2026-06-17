namespace WinFormsApp1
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
            cmbProductos = new ComboBox();
            label1 = new Label();
            lblStock = new Label();
            lblPrecio = new Label();
            nudCantidad = new NumericUpDown();
            btnComprar = new Button();
            button1 = new Button();
            label2 = new Label();
            listView1 = new ListView();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // cmbProductos
            // 
            cmbProductos.FormattingEnabled = true;
            cmbProductos.Location = new Point(54, 119);
            cmbProductos.Margin = new Padding(4, 4, 4, 4);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(154, 29);
            cmbProductos.TabIndex = 0;
            cmbProductos.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 90);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(80, 21);
            label1.TabIndex = 1;
            label1.Text = "productos";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(54, 217);
            lblStock.Margin = new Padding(4, 0, 4, 0);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(80, 21);
            lblStock.TabIndex = 2;
            lblStock.Text = "existencia:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(54, 182);
            lblPrecio.Margin = new Padding(4, 0, 4, 0);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(56, 21);
            lblPrecio.TabIndex = 3;
            lblPrecio.Text = "precio:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(354, 118);
            nudCantidad.Margin = new Padding(4, 4, 4, 4);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(154, 29);
            nudCantidad.TabIndex = 4;
            // 
            // btnComprar
            // 
            btnComprar.Location = new Point(545, 151);
            btnComprar.Margin = new Padding(4, 4, 4, 4);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(96, 32);
            btnComprar.TabIndex = 5;
            btnComprar.Text = "comprar";
            btnComprar.UseVisualStyleBackColor = true;
            btnComprar.Click += btnComprar_Click;
            // 
            // button1
            // 
            button1.Location = new Point(545, 210);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(96, 32);
            button1.TabIndex = 6;
            button1.Text = "Abastecer";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(355, 90);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(199, 21);
            label2.TabIndex = 7;
            label2.Text = "Unidades vender/abastecer";
            // 
            // listView1
            // 
            listView1.Location = new Point(51, 266);
            listView1.Margin = new Padding(4, 4, 4, 4);
            listView1.Name = "listView1";
            listView1.Size = new Size(566, 193);
            listView1.TabIndex = 8;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(96, 32);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(368, 38);
            label3.TabIndex = 9;
            label3.Text = "MAQUINA EXPENDEDORA";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1029, 630);
            Controls.Add(label3);
            Controls.Add(listView1);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(btnComprar);
            Controls.Add(nudCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(lblStock);
            Controls.Add(label1);
            Controls.Add(cmbProductos);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProductos;
        private Label label1;
        private Label lblStock;
        private Label lblPrecio;
        private NumericUpDown nudCantidad;
        private Button btnComprar;
        private Button button1;
        private Label label2;
        private ListView listView1;
        private Label label3;
    }
}
