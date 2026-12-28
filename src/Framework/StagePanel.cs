namespace Rozwojowa_Uprawa.src.Framework
{
    // Holds everything that isn't a popup: the main menu, the game screens and the HUD.
    // They are painted as one picture, so none of them is seen a moment before the others.
    internal sealed class StagePanel : Panel
    {
        public StagePanel() => DoubleBuffered = true;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= NavigablePanel.WS_EX_COMPOSITED;
                return cp;
            }
        }
    }
}
