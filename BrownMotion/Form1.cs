using System.Windows.Forms;

namespace BrownMotion
{
    public partial class Form1 : Form
    {
        private TimerInitialization _timer;
        public Form1()
        {
            InitializeComponent();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.BackColor = System.Drawing.Color.White;
            _timer = new TimerInitialization(this);
        }

        protected override void OnMouseClick(MouseEventArgs left)
        {
            if (left.Button == MouseButtons.Left)
            {
                _timer.AddSmallBall(left.X, left.Y);
            }
        }
    }
}
    
