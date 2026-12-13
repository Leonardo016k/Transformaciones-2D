namespace AD26_Transformaciones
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnCombinado = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.chkTrasladar = new System.Windows.Forms.CheckBox();
            this.chkEscalar = new System.Windows.Forms.CheckBox();
            this.chkRotar = new System.Windows.Forms.CheckBox();
            this.chkSesgar = new System.Windows.Forms.CheckBox();
            this.btnTrasladar = new System.Windows.Forms.Button();
            this.btnEscalar = new System.Windows.Forms.Button();
            this.btnRotar = new System.Windows.Forms.Button();
            this.txtTx = new System.Windows.Forms.TextBox();
            this.txtTy = new System.Windows.Forms.TextBox();
            this.txtSx = new System.Windows.Forms.TextBox();
            this.txtSy = new System.Windows.Forms.TextBox();
            this.txtAngulo = new System.Windows.Forms.TextBox();
            this.txtShX = new System.Windows.Forms.TextBox();
            this.txtShY = new System.Windows.Forms.TextBox();
            this.btnSesgar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(22, 75);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(434, 400);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(22, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(209, 43);
            this.button1.TabIndex = 1;
            this.button1.Text = "Dibujar Poligono";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCombinado
            // 
            this.btnCombinado.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnCombinado.Location = new System.Drawing.Point(247, 12);
            this.btnCombinado.Name = "btnCombinado";
            this.btnCombinado.Size = new System.Drawing.Size(209, 42);
            this.btnCombinado.TabIndex = 2;
            this.btnCombinado.Text = "Aplicar combinadas";
            this.btnCombinado.UseVisualStyleBackColor = true;
            this.btnCombinado.Click += new System.EventHandler(this.btnCombinado_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(139, 543);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(219, 42);
            this.button3.TabIndex = 3;
            this.button3.Text = "Limpiar";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(882, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Traslacion";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(881, 165);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Escalamiento";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(881, 302);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Rotacion";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(884, 462);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Sesgado";
            // 
            // chkTrasladar
            // 
            this.chkTrasladar.AutoSize = true;
            this.chkTrasladar.Location = new System.Drawing.Point(22, 494);
            this.chkTrasladar.Name = "chkTrasladar";
            this.chkTrasladar.Size = new System.Drawing.Size(110, 17);
            this.chkTrasladar.TabIndex = 8;
            this.chkTrasladar.Text = "Aplicar Traslacion";
            this.chkTrasladar.UseVisualStyleBackColor = true;
            // 
            // chkEscalar
            // 
            this.chkEscalar.AutoSize = true;
            this.chkEscalar.Location = new System.Drawing.Point(139, 494);
            this.chkEscalar.Name = "chkEscalar";
            this.chkEscalar.Size = new System.Drawing.Size(124, 17);
            this.chkEscalar.TabIndex = 9;
            this.chkEscalar.Text = "Aplicar Escalamiento";
            this.chkEscalar.UseVisualStyleBackColor = true;
            // 
            // chkRotar
            // 
            this.chkRotar.AutoSize = true;
            this.chkRotar.Location = new System.Drawing.Point(269, 494);
            this.chkRotar.Name = "chkRotar";
            this.chkRotar.Size = new System.Drawing.Size(104, 17);
            this.chkRotar.TabIndex = 10;
            this.chkRotar.Text = "Aplicar Rotacion";
            this.chkRotar.UseVisualStyleBackColor = true;
            // 
            // chkSesgar
            // 
            this.chkSesgar.AutoSize = true;
            this.chkSesgar.Location = new System.Drawing.Point(376, 494);
            this.chkSesgar.Name = "chkSesgar";
            this.chkSesgar.Size = new System.Drawing.Size(103, 17);
            this.chkSesgar.TabIndex = 11;
            this.chkSesgar.Text = "Aplicar Sesgado";
            this.chkSesgar.UseVisualStyleBackColor = true;
            // 
            // btnTrasladar
            // 
            this.btnTrasladar.Location = new System.Drawing.Point(887, 119);
            this.btnTrasladar.Name = "btnTrasladar";
            this.btnTrasladar.Size = new System.Drawing.Size(75, 23);
            this.btnTrasladar.TabIndex = 12;
            this.btnTrasladar.Text = "trasladar";
            this.btnTrasladar.UseVisualStyleBackColor = true;
            this.btnTrasladar.Click += new System.EventHandler(this.btnTrasladar_Click);
            // 
            // btnEscalar
            // 
            this.btnEscalar.Location = new System.Drawing.Point(887, 272);
            this.btnEscalar.Name = "btnEscalar";
            this.btnEscalar.Size = new System.Drawing.Size(75, 23);
            this.btnEscalar.TabIndex = 13;
            this.btnEscalar.Text = "Escalar";
            this.btnEscalar.UseVisualStyleBackColor = true;
            this.btnEscalar.Click += new System.EventHandler(this.btnEscalar_Click);
            // 
            // btnRotar
            // 
            this.btnRotar.Location = new System.Drawing.Point(863, 425);
            this.btnRotar.Name = "btnRotar";
            this.btnRotar.Size = new System.Drawing.Size(75, 23);
            this.btnRotar.TabIndex = 14;
            this.btnRotar.Text = "Rotar";
            this.btnRotar.UseVisualStyleBackColor = true;
            this.btnRotar.Click += new System.EventHandler(this.btnRotar_Click);
            // 
            // txtTx
            // 
            this.txtTx.Location = new System.Drawing.Point(780, 75);
            this.txtTx.Name = "txtTx";
            this.txtTx.Size = new System.Drawing.Size(100, 20);
            this.txtTx.TabIndex = 15;
            this.txtTx.Text = "3";
            // 
            // txtTy
            // 
            this.txtTy.Location = new System.Drawing.Point(920, 75);
            this.txtTy.Name = "txtTy";
            this.txtTy.Size = new System.Drawing.Size(100, 20);
            this.txtTy.TabIndex = 16;
            this.txtTy.Text = "2";
            // 
            // txtSx
            // 
            this.txtSx.Location = new System.Drawing.Point(780, 218);
            this.txtSx.Name = "txtSx";
            this.txtSx.Size = new System.Drawing.Size(100, 20);
            this.txtSx.TabIndex = 17;
            this.txtSx.Text = "1.5";
            // 
            // txtSy
            // 
            this.txtSy.Location = new System.Drawing.Point(936, 218);
            this.txtSy.Name = "txtSy";
            this.txtSy.Size = new System.Drawing.Size(100, 20);
            this.txtSy.TabIndex = 18;
            this.txtSy.Text = "1.5";
            // 
            // txtAngulo
            // 
            this.txtAngulo.Location = new System.Drawing.Point(838, 346);
            this.txtAngulo.Name = "txtAngulo";
            this.txtAngulo.Size = new System.Drawing.Size(100, 20);
            this.txtAngulo.TabIndex = 19;
            this.txtAngulo.Text = "45";
            // 
            // txtShX
            // 
            this.txtShX.Location = new System.Drawing.Point(780, 494);
            this.txtShX.Name = "txtShX";
            this.txtShX.Size = new System.Drawing.Size(100, 20);
            this.txtShX.TabIndex = 20;
            this.txtShX.Text = "0.5";
            // 
            // txtShY
            // 
            this.txtShY.Location = new System.Drawing.Point(936, 494);
            this.txtShY.Name = "txtShY";
            this.txtShY.Size = new System.Drawing.Size(100, 20);
            this.txtShY.TabIndex = 21;
            this.txtShY.Text = "0";
            // 
            // btnSesgar
            // 
            this.btnSesgar.Location = new System.Drawing.Point(863, 543);
            this.btnSesgar.Name = "btnSesgar";
            this.btnSesgar.Size = new System.Drawing.Size(75, 23);
            this.btnSesgar.TabIndex = 22;
            this.btnSesgar.Text = "Sesgado";
            this.btnSesgar.UseVisualStyleBackColor = true;
            this.btnSesgar.Click += new System.EventHandler(this.btnSesgar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 597);
            this.Controls.Add(this.btnSesgar);
            this.Controls.Add(this.txtShY);
            this.Controls.Add(this.txtShX);
            this.Controls.Add(this.txtAngulo);
            this.Controls.Add(this.txtSy);
            this.Controls.Add(this.txtSx);
            this.Controls.Add(this.txtTy);
            this.Controls.Add(this.txtTx);
            this.Controls.Add(this.btnRotar);
            this.Controls.Add(this.btnEscalar);
            this.Controls.Add(this.btnTrasladar);
            this.Controls.Add(this.chkSesgar);
            this.Controls.Add(this.chkRotar);
            this.Controls.Add(this.chkEscalar);
            this.Controls.Add(this.chkTrasladar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnCombinado);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnCombinado;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkTrasladar;
        private System.Windows.Forms.CheckBox chkEscalar;
        private System.Windows.Forms.CheckBox chkRotar;
        private System.Windows.Forms.CheckBox chkSesgar;
        private System.Windows.Forms.Button btnTrasladar;
        private System.Windows.Forms.Button btnEscalar;
        private System.Windows.Forms.Button btnRotar;
        private System.Windows.Forms.TextBox txtTx;
        private System.Windows.Forms.TextBox txtTy;
        private System.Windows.Forms.TextBox txtSx;
        private System.Windows.Forms.TextBox txtSy;
        private System.Windows.Forms.TextBox txtAngulo;
        private System.Windows.Forms.TextBox txtShX;
        private System.Windows.Forms.TextBox txtShY;
        private System.Windows.Forms.Button btnSesgar;
    }
}

