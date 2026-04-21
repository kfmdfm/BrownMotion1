using BrownMotion;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BrownMotion
{
    public class TimerInitialization
    {
        private MainBall _mainBall;
        private List<SmallBall> smallBalls;
        private Timer timer;
        private Form form;

        public TimerInitialization(Form form)
        {
            this.form = form;
            _mainBall = new MainBall(form, x: form.ClientSize.Width/2, y: form.ClientSize.Height/2);
            _mainBall.Show();

            smallBalls = new List<SmallBall>();

            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += OnTick;
            timer.Start();
        }

        public void AddSmallBall(int x, int y)
        {
            SmallBall ball = new SmallBall(form, x, y);
            ball.Show();
            smallBalls.Add(ball);
        }
        private void OnTick(object sender, System.EventArgs e)
        {
            for (int i = 0; i < smallBalls.Count; i++)
            {
                smallBalls[i].Move();
                smallBalls[i].CheckCollision(_mainBall);
            }
            _mainBall.Move();
        }
    }
}