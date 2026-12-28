using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;
using Rozwojowa_Uprawa.src.Panels.Gameplay;
using System.Diagnostics;

namespace Rozwojowa_Uprawa.src.Panels
{
    // A dark curtain that hides the game while something changes behind it. It slides in, waits, and slides out on the other side.
    // On the way it can show a title and the days of a week passing. While it moves, the game gets no input: a click or a key hurries it up instead.
    public class TransitionPanel : Control, IMessageFilter
    {
        private const int SlideTime = 400;    // milliseconds, like all of these
        private const int DayTime = 330;
        private const int TitleTime = 700;
        private const int RestTime = 330;
        private const int MaxWeekWidth = 760;
        private const int WeekHeight = 330;   // two rows of cards for the ForecastView, a week fills only the first
        private const int KeyDown = 0x100, FirstMouse = 0x200, LastMouse = 0x20E; // Windows messages
        private const long KeyRepeats = 1 << 30;

        private readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
        private readonly Stopwatch time = new();
        private readonly ForecastView weekView = new() { FirstIsToday = false };
        private readonly StringFormat centered = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        private string title = "";
        private List<ForecastDay> days = new();
        private int daysShown;

        // the part that is playing now
        private int length;
        private Action<double> step = _ => { };
        private Action done = () => { };
        private bool finishing; // true while done runs, so the next part knows it belongs to the same transition
        private bool hurry;

        public TransitionPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.FromArgb(36, 28, 22);
            ForeColor = Color.FromArgb(250, 246, 232);
            Font = new Font("Segoe UI", 24F);
            Visible = false;
            Controls.Add(weekView);
            timer.Tick += (s, e) => Tick();
            Application.AddMessageFilter(this);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Application.RemoveMessageFilter(this);
                timer.Dispose();
                centered.Dispose();
            }
            base.Dispose(disposing);
        }

        // ---------- the parts, played one after another ----------

        // Slides over the whole form. Afterwards the game behind it can change unseen.
        public void Cover(Form host, Action done)
        {
            Size = host.ClientSize;
            Left = -Width;
            int weekWidth = Math.Min(MaxWeekWidth, Width - 40);
            weekView.SetBounds((Width - weekWidth) / 2, Height / 2 - WeekHeight / 4, weekWidth, WeekHeight);
            weekView.Visible = false;
            title = "";
            Visible = true;
            BringToFront();
            Play(SlideTime, t => Left = (int)(-Width * (1 - t)), done);
        }

        // Gets a week ready, PassDays lets it pass
        public void ShowWeek(string title, List<ForecastDay> days)
        {
            this.days = days;
            daysShown = 0;
            weekView.ShowForecast([]);
            weekView.Visible = true;
            SetTitle(title);
        }

        // Shows one day after another, starting where the last call stopped, so an event can come in between
        public void PassDays(int until, Action done)
        {
            int first = daysShown;
            Play((until - first) * DayTime, t => ShowDays(first + (int)Math.Ceiling(t * (until - first))), done);
        }

        private void ShowDays(int count)
        {
            if (count == daysShown) return; // the timer is much faster than the days
            daysShown = count;
            weekView.ShowForecast(days.GetRange(0, count));
        }

        // An empty curtain for a moment, so the eyes let go of what was there before
        public void Rest(Action done)
        {
            weekView.Visible = false;
            SetTitle("");
            Play(RestTime, _ => { }, done);
        }

        public void ShowTitle(string title, Action done)
        {
            SetTitle(title);
            Play(TitleTime, _ => { }, done);
        }

        public void Uncover(Action? done = null)
        {
            Play(SlideTime, t => Left = (int)(Width * t), () =>
            {
                Visible = false;
                Play(1, _ => { }, () => done?.Invoke()); // a moment for the game to repaint: a popup takes a picture of it for its backdrop
            });
        }

        // ---------- inside ----------

        private void Play(int length, Action<double> step, Action done)
        {
            if (!finishing) hurry = false; // a click only hurries the transition it was made in
            this.length = length;
            this.step = step;
            this.done = done;
            time.Restart();
            timer.Start();
        }

        private void Tick()
        {
            bool over = hurry || time.ElapsedMilliseconds >= length; // a part can be empty: after an event on Sunday no day is left
            double t = over ? 1 : (double)time.ElapsedMilliseconds / length;
            step(t);
            if (!over) return;

            timer.Stop();
            finishing = true;
            done();
            finishing = false;
        }

        private void SetTitle(string text)
        {
            title = text;
            Invalidate();
        }

        // Every message to the whole program comes through here first. True = nobody else gets it.
        public bool PreFilterMessage(ref Message m)
        {
            if (!timer.Enabled) return false;

            bool mouse = m.Msg >= FirstMouse && m.Msg <= LastMouse;
            if (mouse && m.Msg != FirstMouse && MouseButtons != MouseButtons.None) hurry = true; // the first mouse message is only moving
            if (m.Msg == KeyDown && (m.LParam.ToInt64() & KeyRepeats) == 0) hurry = true;       // a key still held down from before doesn't count
            return mouse || m.Msg == KeyDown;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int bottom = weekView.Visible ? weekView.Top : Height;
            using var ink = new SolidBrush(ForeColor);
            e.Graphics.DrawString(title, Font, ink, new RectangleF(0, 0, Width, bottom), centered);
        }
    }
}
