using BrownMotion;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BrownMotion
{
    public class SmallBall : Ball
    {
        private float vx, vy;      
        private int formWidth, formHeight;
        private static Random rnd = new Random();

        public SmallBall(Form form, float x, float y)
            : base(form, x, y, radius: 5, Color.Black)
        {
            formWidth = form.ClientSize.Width;
            formHeight = form.ClientSize.Height;
            vx = rnd.Next(-15, 15);
            vy = rnd.Next(-15, 15);
            //if speed is 0
            if (vx == 0) vx = 5;
            if (vy == 0) vy = 5;
        }

        public void Move()
        {
            Hide();
            X += vx;
            Y += vy;
            if (X - Radius < 0 || X + Radius > formWidth) vx = -vx;
            if (Y - Radius < 0 || Y + Radius > formHeight) vy = -vy;
            Show();
        }

        public void CheckCollision(MainBall _mainBall)
        {
            //дистанция между центрами
            float Center_x = X - _mainBall.GetX();
            float Center_y = Y - _mainBall.GetY();
            float distance = (float)Math.Sqrt(Center_x * Center_x + Center_y * Center_y);
            //дистанция между радиусами
            int radiusDistance = Radius + _mainBall.GetRadius();
            if (distance < radiusDistance)
            {
                _mainBall.ImpulseForce(vx/10f, vy/10f);
                vx = -vx;
                vy = -vy;
            }
        }
    }
}