using System.Runtime.InteropServices;
using System.Timers;
namespace ClickClick47
{
    public partial class ClickClick47 : Form
    {
        [DllImport("user32.dll")]
        static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extraInfo);

        [DllImport("user32.dll")]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, int vk);

        [DllImport("user32.dll")]
        static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        const uint LEFTDOWN = 0x02;
        const uint LEFTUP = 0x04;

        bool running = false;
        System.Windows.Forms.Timer timer = new();
        public ClickClick47()
        {
            InitializeComponent();
            timer.Tick += (s, e) =>
            {
                mouse_event(LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
                mouse_event(LEFTUP, 0, 0, 0, UIntPtr.Zero);
            };

            button1.Click += (s, e) => ToggleClicker();

            RegisterHotKey(this.Handle, 1, 0, (int)Keys.F7);
        }
        void ToggleClicker()
        {
            running = !running;

            if (running)
            {
                int cps = (int)CpsInput.Value;
                timer.Interval = Math.Max(1, 1000 / cps);
                timer.Start();
                button1.Text = "STOP F7";
            }
            else
            {
                timer.Stop();
                button1.Text = "START F7";
            }
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == 1)
                ToggleClicker();

            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer.Stop();
            UnregisterHotKey(this.Handle, 1);

            base.OnFormClosing(e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CpsInput_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

    }
}
