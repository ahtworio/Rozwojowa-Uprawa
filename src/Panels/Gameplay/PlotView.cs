using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // Comes while the button is down, on every tile it touches. IsClick = the button went down and up on the same tile,
    // so the player really meant this one. A press can still turn into a careless drag.
    // IsDrag = the mouse just came here from another tile with the button down.
    public class TileEventArgs(Point tile, bool isClick, bool isDrag) : EventArgs
    {
        public Point Tile => tile;
        public bool IsClick => isClick;
        public bool IsDrag => isDrag;
    }

    // Draws a plot from above and tells which tile is being worked on. It never changes the plot.
    // Mouse: press, drag or hold. Keyboard: Enter goes in, arrows move the cursor, Space works, Enter leaves.
    public class PlotView : Control
    {
        private const int ArtTile = 16; // px in the pixel art; tiles are always a whole multiple of this
        private const int HoldInterval = 80; // ms between two bits of work while the button is held

        public event EventHandler<TileEventArgs>? TileWorked;
        public event EventHandler? CursorMoved;

        private readonly System.Windows.Forms.Timer holdTimer = new() { Interval = HoldInterval };
        private Plot plot = new();
        private double temperature;
        private Point cursor;
        private Point? pressedTile; // null once the mouse has left it

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TileSize { get; private set; } = ArtTile;
        public Point CursorTile => cursor;
        private Size Tiles => PlotWork.SizeOf(plot.Kind);
        private int Border => TileSize / 2; // a frame around the tiles, so big plants at the edge aren't cut off

        public PlotView()
        {
            SetStyle(ControlStyles.Selectable | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            TabStop = true;
            holdTimer.Tick += (s, e) =>
            {
                if (MouseButtons.HasFlag(MouseButtons.Left)) Work(false);
                else holdTimer.Stop(); // released outside the window
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) holdTimer.Dispose();
            base.Dispose(disposing);
        }

        public void ShowPlot(Plot plot, double temperature)
        {
            this.plot = plot;
            this.temperature = temperature;
            Invalidate();
        }

        // The biggest whole-number zoom that fits the area, centered in it
        public void FitInto(Rectangle area)
        {
            // + 1: the border adds half a tile on each side
            int zoom = Math.Min(area.Width / ((Tiles.Width + 1) * ArtTile), area.Height / ((Tiles.Height + 1) * ArtTile));
            TileSize = Math.Max(1, zoom) * ArtTile;
            int width = (Tiles.Width + 1) * TileSize;
            int height = (Tiles.Height + 1) * TileSize;
            SetBounds(area.X + (area.Width - width) / 2, area.Y + (area.Height - height) / 2, width, height);
        }

        // ---------- input ----------

        private void Work(bool isClick, bool isDrag = false) => TileWorked?.Invoke(this, new TileEventArgs(cursor, isClick, isDrag));

        private Point TileUnder(MouseEventArgs e) => new((e.X - Border) / TileSize, (e.Y - Border) / TileSize);

        private void MoveCursor(int x, int y)
        {
            var tile = new Point(Math.Clamp(x, 0, Tiles.Width - 1), Math.Clamp(y, 0, Tiles.Height - 1));
            if (tile == cursor) return;
            cursor = tile;
            Invalidate();
            CursorMoved?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus();
            MoveCursor(TileUnder(e).X, TileUnder(e).Y);
            holdTimer.Start();
            pressedTile = cursor;
            Work(false);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            // a fast mouse jumps over tiles, so walk through all of them on the way
            var from = cursor;
            var to = TileUnder(e);
            int steps = Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y));
            for (int step = 1; step <= steps; step++)
            {
                var before = cursor;
                MoveCursor(from.X + (to.X - from.X) * step / steps, from.Y + (to.Y - from.Y) * step / steps);
                if (!holdTimer.Enabled || cursor == before) continue; // cursor == before: the mouse is past the edge
                pressedTile = null;
                Work(false, isDrag: true);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            holdTimer.Stop();
            if (cursor == pressedTile) Work(true);
            pressedTile = null;
        }

        // A menu or popup opened with the button still down: the work ends here, and letting go later is not a click
        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            holdTimer.Stop();
            pressedTile = null;
        }

        protected override bool IsInputKey(Keys keyData) => keyData is Keys.Up or Keys.Down or Keys.Left or Keys.Right || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Up: MoveCursor(cursor.X, cursor.Y - 1); break;
                case Keys.Down: MoveCursor(cursor.X, cursor.Y + 1); break;
                case Keys.Left: MoveCursor(cursor.X - 1, cursor.Y); break;
                case Keys.Right: MoveCursor(cursor.X + 1, cursor.Y); break;
                case Keys.Space: Work(false); Work(true); break;
            }
        }

        // ---------- drawing (circles until the pixel art exists) ----------

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;

            int width = Tiles.Width * TileSize;
            int height = Tiles.Height * TileSize;
            g.Clear(Color.FromArgb(112, 84, 60));
            g.TranslateTransform(Border, Border); // from here on, (0, 0) is the corner of the first tile
            using (var soil = new SolidBrush(SoilColor(plot.Water))) g.FillRectangle(soil, 0, 0, width, height);
            using (var line = new Pen(Color.FromArgb(60, 0, 0, 0)))
            {
                for (int x = 1; x < Tiles.Width; x++) g.DrawLine(line, x * TileSize, 0, x * TileSize, height);
                for (int y = 1; y < Tiles.Height; y++) g.DrawLine(line, 0, y * TileSize, width, y * TileSize);
            }

            if (plot.LooseTop) DrawFurrows(g, width, height);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var crop in plot.Crops) DrawCrop(g, crop);
            using var blade = NewBladePen(TileSize);
            foreach (int tile in plot.Weeds) DrawWeed(g, blade, tile % Tiles.Width * TileSize, tile / Tiles.Width * TileSize, TileSize);
            g.SmoothingMode = SmoothingMode.None;

            if (!Enabled) return; // only a picture
            using var frame = new Pen(Color.White, 2);
            g.DrawRectangle(frame, cursor.X * TileSize + 1, cursor.Y * TileSize + 1, TileSize - 2, TileSize - 2);
        }

        public static Color SoilColor(double water)
        {
            var dry = Color.FromArgb(196, 160, 116);
            var wet = Color.FromArgb(84, 56, 36);
            if (water > PlotSimulation.FieldCapacity) return Color.FromArgb(62, 58, 72); // more than it can hold
            return Mix(dry, wet, water / PlotSimulation.FieldCapacity);
        }

        // Freshly loosened soil. A proper rain washes the furrows away, and with them what they do.
        private void DrawFurrows(Graphics g, int width, int height)
        {
            using var furrow = new Pen(Color.FromArgb(70, 0, 0, 0), Math.Max(1, TileSize / 16)) { DashPattern = [3, 2] };
            for (int y = TileSize / 4; y < height; y += TileSize / 4)
            {
                if (y % TileSize != 0) g.DrawLine(furrow, 0, y, width, y); // the grid is there already
            }
        }

        private void DrawCrop(Graphics g, PlantedCrop crop)
        {
            if (!Plants.All.TryGetValue(crop.Plant, out var type)) return;

            var (problem, factor) = PlotSimulation.FindProblem(plot, crop, temperature);
            var color = Mix(PlantColor(crop.Plant), ProblemColor(problem), 0.9 * (1 - factor));
            DrawPlant(g, color, crop.Growth, new PointF((crop.X + 0.5f) * TileSize, (crop.Y + 0.5f) * TileSize), TileSize * type.Spacing);
        }

        // Also draws the pictures in the notepad. Space: how much room a ripe plant takes, in pixels.
        public static void DrawPlant(Graphics g, Color color, double growth, PointF center, double space)
        {
            float size = (float)(space * (0.25 + 0.65 * growth)); // a sprout is small, a ripe plant fills its space
            var circle = new RectangleF(center.X - size / 2, center.Y - size / 2, size, size);
            using var body = new SolidBrush(color);
            g.FillEllipse(body, circle);

            using var outline = growth >= 1 ? new Pen(Color.Gold, 3) : new Pen(Color.FromArgb(120, 0, 0, 0)); // gold = ripe
            g.DrawEllipse(outline, circle);
        }

        // Three blades of grass, on top of the plants so that none can hide. Also drawn in the notepad. Size: of the tile, in pixels.
        public static void DrawWeed(Graphics g, Pen blade, float left, float top, float size)
        {
            float bottom = top + 0.95f * size;
            g.DrawLine(blade, left + 0.25f * size, bottom, left + 0.12f * size, bottom - 0.4f * size);
            g.DrawLine(blade, left + 0.28f * size, bottom, left + 0.28f * size, bottom - 0.55f * size);
            g.DrawLine(blade, left + 0.31f * size, bottom, left + 0.46f * size, bottom - 0.4f * size);
        }

        public static Pen NewBladePen(float tileSize) => new(Color.FromArgb(40, 95, 30), tileSize / 12f);

        public static Color PlantColor(string plant) => plant switch
        {
            "radish" => Color.FromArgb(214, 62, 96),
            "lettuce" => Color.FromArgb(120, 200, 70),
            "lettuce_heat" => Color.FromArgb(170, 190, 60),
            "onion" => Color.FromArgb(226, 170, 80),
            "bean" => Color.FromArgb(50, 140, 60),
            _ => Color.Magenta
        };

        public static Color ProblemColor(Problem problem) => problem switch
        {
            Problem.Dry => Color.FromArgb(240, 220, 90),
            Problem.Wet => Color.FromArgb(40, 80, 200),
            Problem.Cold => Color.FromArgb(170, 220, 255),
            Problem.Hot => Color.FromArgb(230, 60, 20),
            Problem.Hungry => Color.FromArgb(235, 235, 220),
            Problem.Crowded => Color.FromArgb(150, 60, 170),
            Problem.Packed => Color.FromArgb(110, 110, 110),
            Problem.Weeds => Color.FromArgb(70, 90, 40),
            _ => Color.Black
        };

        public static Color Mix(Color from, Color to, double share)
        {
            share = Math.Clamp(share, 0, 1);
            return Color.FromArgb(Blend(from.R, to.R), Blend(from.G, to.G), Blend(from.B, to.B));

            int Blend(int a, int b) => (int)(a + (b - a) * share);
        }
    }
}
