using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;
using Rozwojowa_Uprawa.src.Panels.Gameplay;

namespace Rozwojowa_Uprawa
{
    // The tutorial's half of Form1: the box under the HUD that says what to do next, and the popup that opens each day.
    public partial class Form1
    {
        private const int HintHeight = 190;

        private readonly Label label_Hint = new()
        {
            Visible = false,
            Padding = new Padding(8),
            Font = new Font("Segoe UI", 11F),
            BackColor = Color.FromArgb(250, 246, 232),
            BorderStyle = BorderStyle.FixedSingle
        };
        private TutorialStep? shownStep;

        private void SetupTutorial()
        {
            stage.Controls.Add(label_Hint);
            Loc.Changed += (s, e) => UpdateTutorial();
        }

        // Call it after anything that can finish a step
        private void UpdateTutorial()
        {
            bool playing = hudPanel.Visible; // before the first load there is no game to ask
            TutorialStep? step = playing && gameState.IsTutorial ? gameState.Tutorial.Step : null;
            label_Hint.Visible = step != null;
            if (step != null) label_Hint.Text = Loc.Get($"tutorial.hint.{step}");
            if (playing) hudPanel.LockNotepad(gameState.Tutorial.LockOf(TutorialStep.Notepad));

            if (step == shownStep) return;
            shownStep = step;
            if (!playing || GameScreens.FirstOrDefault(screen => screen.Visible) is not { } current) return;
            if (current is GameplayPanel gameplay) gameplay.RefreshAll();
            else yardPanel.Bind(gameState);
            current.FocusFirst(); // the button that was just used may be locked now
        }

        private void NotifyTutorialDay()
        {
            int day = gameState.Tutorial.Day;
            Notify(Loc.Get($"tutorial.day{day}.title"), Loc.Get($"tutorial.day{day}.message"));
        }
    }
}
