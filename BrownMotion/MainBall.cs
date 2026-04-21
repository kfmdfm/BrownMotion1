using BrownMotion;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BrownMotion
{
    public class MainBall : Ball
    {
        private float vx, vy;          
        private float lossImpulse = 0.95f; 
        private int formWidth, formHeight;

        public MainBall(Form form, float x, float y)
            : base(form, x, y, radius: 60, Color.DarkBlue)
        {
            vx = 0;
            vy = 0;
            formWidth = form.ClientSize.Width;
            formHeight = form.ClientSize.Height;
        }

        public void ImpulseForce(float fx, float fy)
        {
            vx += fx;
            vy += fy;
        }

        public void Move()
        {
            Hide();
            X += vx;
            Y += vy;
            if (X - Radius < 0) { X = Radius; vx = 0; }
            if (X + Radius > formWidth) { X = formWidth - Radius; vx = 0; }
            if (Y - Radius < 0) { Y = Radius; vy = 0; }
            if (Y + Radius > formHeight) { Y = formHeight - Radius; vy = 0; }
            vx *= lossImpulse;
            vy *= lossImpulse;
            Show();
        }
        public float GetX() => X;
        public float GetY() => Y;
        public int GetRadius() => Radius;
    }
}