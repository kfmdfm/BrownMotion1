using System.Drawing;
using System.Windows.Forms;

namespace BrownMotion
{
        public class Ball
        {
            protected Graphics g;      
            protected float X, Y;       
            protected int Radius;     
            protected Color Color;     
            public Ball(Form form, float x, float y, int radius, Color color)
            {
                g = form.CreateGraphics();
                X = x;
                Y = y;
                Radius = radius;
                Color = color;
            }
            public void Show()
            {
                g.FillEllipse(new SolidBrush(Color), X - Radius, Y - Radius, 2 * Radius, 2 * Radius);
            }
            public void Hide()
            {
                g.FillEllipse(Brushes.White, X - Radius, Y - Radius, 2 * Radius, 2 * Radius);
            }
        }  
}