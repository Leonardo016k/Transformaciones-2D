using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AD26_Transformaciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Point[] Poligono;
        private Graphics g;
        private int cX, cY;

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Pen pluma = new Pen(Color.Black);
            Font f = new Font("Arial", 10);
            Brush b = new SolidBrush(Color.Black);
            g = e.Graphics;

            cX = pictureBox1.Width / 2;
            cY = pictureBox1.Height / 2;

            // Dibujar Ejes X e Y
            g.DrawLine(pluma, cX, 0, cX, pictureBox1.Height);
            g.DrawLine(pluma, 0, cY, pictureBox1.Width, cY);

            // Dibujar marcas numéricas en ambos ejes
            for (int i = -10; i <= 10; i++)
            {
                int x = cX + i * 20;
                int y = cY - i * 20;

                g.DrawString(i.ToString(), f, b, new PointF(x, cY));
                g.DrawString(i.ToString(), f, b, new PointF(cX, y));
            }

            g = pictureBox1.CreateGraphics();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            g = pictureBox1.CreateGraphics();

            // Puntos originales en coordenadas cartesianas reales
            int[,] puntosOriginales = new int[,] {
                { -4, 2 },
                {  4, 2 },
                {  0, 10 }
            };

            Poligono = new Point[puntosOriginales.GetLength(0)];

            // Conversión de cartesiano a pantalla (Fórmula de tu clase)
            for (int i = 0; i < Poligono.Length; i++)
            {
                Poligono[i].X = puntosOriginales[i, 0] * 20 + cX;
                Poligono[i].Y = cY - puntosOriginales[i, 1] * 20;
            }

            g.DrawPolygon(Pens.Red, Poligono);
        
        }

        private void btnCombinado_Click(object sender, EventArgs e)
        {
            if (Poligono == null) return;
            g = pictureBox1.CreateGraphics();

            Point[] resultado = new Point[Poligono.Length];

            for (int i = 0; i < Poligono.Length; i++)
            {
                // Obtener coordenada cartesiana inicial
                double x = (Poligono[i].X - cX) / 20.0;
                double y = (cY - Poligono[i].Y) / 20.0;

                // Aplicar Traslación si el CheckBox está activo
                if (chkTrasladar.Checked)
                {
                    double dx = double.Parse(string.IsNullOrEmpty(txtTx.Text) ? "0" : txtTx.Text);
                    double dy = double.Parse(string.IsNullOrEmpty(txtTy.Text) ? "0" : txtTy.Text);
                    x += dx;
                    y += dy;
                }

                // Aplicar Escalamiento si el CheckBox está activo
                if (chkEscalar.Checked)
                {
                    double sx = double.Parse(string.IsNullOrEmpty(txtSx.Text) ? "1" : txtSx.Text);
                    double sy = double.Parse(string.IsNullOrEmpty(txtSy.Text) ? "1" : txtSy.Text);
                    x *= sx;
                    y *= sy;
                }

                // Aplicar Rotación si el CheckBox está activo
                if (chkRotar.Checked)
                {
                    double angulo = double.Parse(string.IsNullOrEmpty(txtAngulo.Text) ? "0" : txtAngulo.Text);
                    double rad = angulo * Math.PI / 180.0;
                    double xTemp = x;
                    x = xTemp * Math.Cos(rad) - y * Math.Sin(rad);
                    y = xTemp * Math.Sin(rad) + y * Math.Cos(rad);
                }

                // Aplicar Sesgado si el CheckBox está activo
                if (chkSesgar.Checked)
                {
                    double shx = double.Parse(string.IsNullOrEmpty(txtShX.Text) ? "0" : txtShX.Text);
                    double shy = double.Parse(string.IsNullOrEmpty(txtShY.Text) ? "0" : txtShY.Text);
                    double xTemp = x;
                    x = xTemp + shx * y;
                    y = y + shy * xTemp;
                }

                // Convertir punto final a pantalla
                resultado[i].X = (int)(x * 20 + cX);
                resultado[i].Y = (int)(cY - y * 20);
            }

            // Dibujar resultado en color Magenta
            g.DrawPolygon(Pens.Magenta, resultado);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnTrasladar_Click(object sender, EventArgs e)
        {
            if (Poligono == null) return;
            g = pictureBox1.CreateGraphics();

            int dx = int.Parse(txtTx.Text);
            int dy = int.Parse(txtTy.Text);

            Point[] resultado = new Point[Poligono.Length];
            for (int i = 0; i < Poligono.Length; i++)
            {
                // En pantalla: sumar en X, restar en Y por la inversión de ejes
                resultado[i].X = Poligono[i].X + (dx * 20);
                resultado[i].Y = Poligono[i].Y - (dy * 20);
            }

            g.DrawPolygon(Pens.Blue, resultado);
        

        }

        private void btnEscalar_Click(object sender, EventArgs e)
        {
            if (Poligono == null) return;
            g = pictureBox1.CreateGraphics();

            double sx = double.Parse(txtSx.Text);
            double sy = double.Parse(txtSy.Text);

            Point[] resultado = new Point[Poligono.Length];
            for (int i = 0; i < Poligono.Length; i++)
            {
                // 1. Obtener coordenada cartesiana real desde la pantalla
                double xReal = (Poligono[i].X - cX) / 20.0;
                double yReal = (cY - Poligono[i].Y) / 20.0;

                // 2. Aplicar fórmula de Escalamiento
                double xNuevo = xReal * sx;
                double yNuevo = yReal * sy;

                // 3. Regresar a coordenadas de pantalla
                resultado[i].X = (int)(xNuevo * 20 + cX);
                resultado[i].Y = (int)(cY - yNuevo * 20);
            }

            g.DrawPolygon(Pens.Green, resultado);
        }

        private void btnRotar_Click(object sender, EventArgs e)
        {
            if (Poligono == null) return;
            g = pictureBox1.CreateGraphics();

            double angulo = double.Parse(txtAngulo.Text);
            double rad = angulo * Math.PI / 180.0; // Grados a radianes

            Point[] resultado = new Point[Poligono.Length];
            for (int i = 0; i < Poligono.Length; i++)
            {
                // 1. Coordenada real
                double xReal = (Poligono[i].X - cX) / 20.0;
                double yReal = (cY - Poligono[i].Y) / 20.0;

                // 2. Fórmula de Rotación 2D
                double xNuevo = xReal * Math.Cos(rad) - yReal * Math.Sin(rad);
                double yNuevo = xReal * Math.Sin(rad) + yReal * Math.Cos(rad);

                // 3. Regresar a pantalla
                resultado[i].X = (int)(xNuevo * 20 + cX);
                resultado[i].Y = (int)(cY - yNuevo * 20);
            }

            g.DrawPolygon(Pens.Orange, resultado);
        }

        private void btnSesgar_Click(object sender, EventArgs e)
        {
            if (Poligono == null) return;
            g = pictureBox1.CreateGraphics();

            double shx = double.Parse(txtShX.Text);
            double shy = double.Parse(txtShY.Text);

            Point[] resultado = new Point[Poligono.Length];
            for (int i = 0; i < Poligono.Length; i++)
            {
                // 1. Coordenada real
                double xReal = (Poligono[i].X - cX) / 20.0;
                double yReal = (cY - Poligono[i].Y) / 20.0;

                // 2. Fórmula de Sesgado
                double xNuevo = xReal + shx * yReal;
                double yNuevo = yReal + shy * xReal;

                // 3. Regresar a pantalla
                resultado[i].X = (int)(xNuevo * 20 + cX);
                resultado[i].Y = (int)(cY - yNuevo * 20);
            }

            g.DrawPolygon(Pens.Purple, resultado);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Limpiar la variable que guarda el polígono
            Poligono = null;

            // 2. Forzar al PictureBox a redibujarse (esto borra todos los trazos y vuelve a pintar solo el plano)
            pictureBox1.Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
