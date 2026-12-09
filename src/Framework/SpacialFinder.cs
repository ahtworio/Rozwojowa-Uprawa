namespace Rozwojowa_Uprawa.src.Framework
{
    // Picks the neighbouring control in an arrow-key direction, by screen position.
    // Pure geometry: it knows nothing about panels, groups or focus.
    internal static class SpatialFinder
    {
        private const int NotLinedUpPenalty = 10000; // any lined-up item beats any item that isn't

        private static Point Center(Rectangle r) => new(r.Left + r.Width / 2, r.Top + r.Height / 2);

        // Nearest candidate in the pressed direction, or null if there is none.
        //  - Candidates lined up with 'from' win (same row for left/right, same column for up/down).
        //  - If nothing is lined up, the nearest one by position is used instead.
        public static Control? FindNeighbor(IEnumerable<Control> candidates, Control from, Keys key)
        {
            bool vertical = key is Keys.Up or Keys.Down;
            int sign = key is Keys.Down or Keys.Right ? 1 : -1;
            var a = from.RectangleToScreen(from.ClientRectangle);

            Control? best = null;
            int bestScore = int.MaxValue;
            int bestAcross = int.MaxValue;

            foreach (var item in candidates)
            {
                if (item == from) continue;
                var b = item.RectangleToScreen(item.ClientRectangle);

                // along = distance in the pressed direction, across = how far off to the side
                int along, across;
                if (vertical)
                {
                    along = Center(b).Y - Center(a).Y;
                    across = Math.Abs(Center(b).X - Center(a).X);
                }
                else
                {
                    along = Center(b).X - Center(a).X;
                    across = Math.Abs(Center(b).Y - Center(a).Y);
                }
                along *= sign;
                if (along <= 0) continue; // not in that direction

                bool sameColumn = a.Left < b.Right && b.Left < a.Right;
                bool sameRow = a.Top < b.Bottom && b.Top < a.Bottom;
                bool lined = vertical ? sameColumn : sameRow;

                // an item above or below us belongs to up/down, never to left/right
                if (!vertical && sameColumn) continue;

                int score;
                if (lined) score = along;
                else if (vertical) score = NotLinedUpPenalty + along + across;
                else score = NotLinedUpPenalty + along * 3 + across; // weigh distance more, so the next card beats the one after it

                // on a tie, the item closer sideways wins (otherwise the first in the list would)
                if (score < bestScore || (score == bestScore && across < bestAcross))
                {
                    bestScore = score;
                    bestAcross = across;
                    best = item;
                }
            }
            return best;
        }
    }
}