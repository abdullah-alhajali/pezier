using System;
using System.Drawing;
using System.Windows.Forms;

namespace programing
{
    public partial class Form1 : Form
    {
        //decasteljau algorithm
        public double DeCasteljau(double t, double[] cc1, double[] cc2)
        {
            double[] bb = (double[])cc1.Clone(); 
            int n = bb.Length;
            for (int i = 1; i < n; i++)
            {
                for (int j = 0; j < (n - i); j++)
                {
                    bb[j] = bb[j] * (1 - t) + bb[j + 1] * t;
                }
            }
            return bb[0];
        }
        //create matrix , counter , and default .
        int[] po_x = new int[26];
        int[] po_y = new int[26];
        int count = 0;
        string status = "null";
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        { 
            //drawing mode 
            if (status == "null")
            {
                status = "drawing";
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            // zero matrices
            po_x = new int[25];
            po_y = new int[25];
            count = 0;
            //wipe the plate 
            panel1.Invalidate();
            status = "null";
        }
        private void button3_Click(object sender, EventArgs e)
        {
           //the largest and the smallest coordinates 
            double minX = po_x[0];
            double minY = po_y[0];
            double maxX = po_x[0];
            double maxY = po_y[0];
            for (int i = 0; i < po_x.Length; i++)
            {
                if (minX > po_x[i] && po_x[i] != 0) minX = po_x[i]; //double maxX = po_x.Max();
           
                if (minY > po_y[i] && po_y[i] != 0) minY = po_y[i];// double maxY = po_y.Max();

                if (maxX < po_x[i] && po_x[i] != 0) maxX = po_x[i]; //double minX = po_x.Min() with zeros 
                
                if (maxY < po_y[i] && po_y[i] != 0) maxY = po_y[i];// double minY = po_y.Min() with zeros 
            }
               //width and length rectangle 
               double lo = maxX - minX;
                double hi = maxY - minY;
                using (Graphics g = panel1.CreateGraphics())
                {
                    g.DrawRectangle(Pens.Red, (int)minX, (int)minY, (float)lo, (float)hi);
                }

                
            int n; 
            for (n = 0; n < count; n++)
            {//graphing a curve at two points
             
                if (count >= 2)
                {
                    for (n = 1; n < count+1; n++)
                    {
                       
                        double[] coeff_x = new double[n];
                        double[] coeff_y = new double[n];

                        for (int i = 0; i < n; i++)
                        {
                            coeff_x[i] = po_x[i];
                            coeff_y[i] = po_y[i];
                        }
                        
                        for (double t = 0; t <= 1; t += 0.005) 
                        {
                            double bezier_X = DeCasteljau(t, coeff_x, coeff_y);
                            double bezier_Y = DeCasteljau(t, coeff_y, coeff_x); 

                            
                            using (Graphics g = panel1.CreateGraphics())
                            {
                                g.FillEllipse(Brushes.Red, (float)(bezier_X - 2), (float)(bezier_Y - 2), 4, 4);
                            }
                        }
                        
                    }
                }
                else
                {
                    MessageBox.Show("plase draw two point ");
                }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // draw coordinates for x and y 
            for (int i = 0; i < count; i++)
            {
                e.Graphics.FillEllipse(Brushes.Black, po_x[i] - 2, po_y[i] - 2, 4, 4);
                e.Graphics.DrawString($"({po_x[i]},{po_y[i]})", DefaultFont, Brushes.Black, po_x[i] + 5, po_y[i] + 5);
            }   
        }
        
        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            //drawing and counting 
            if (status == "drawing" && count < 25)
            {
                po_x[count] = e.X;
                po_y[count] = e.Y;
                count++;
                panel1.Invalidate();
            }
            //press the draw button
            else if (status != "drawing")
            {
                MessageBox.Show("You must click on drawing");
            }
            //warning to stop at more than 
            else if (status == "drawing" && count >= 25)
            {
                MessageBox.Show("Maximum points reached.");
            }
        }
    }
}
