using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;
using Rozwojowa_Uprawa.src.Panels;
using Rozwojowa_Uprawa.src.Panels.Gameplay;
using Rozwojowa_Uprawa.src.Panels.Popups;
using System.Diagnostics;

namespace Rozwojowa_Uprawa
{
    public partial class Form1 : Form
    {
        private readonly WindowSettings windowSettings;
        private readonly SettingsPanel settingsPanel = new();
        private readonly ConfirmPanel confirmPanel = new();
        private readonly TransitionPanel transition = new();
        private readonly MainMenuPanel mainMenuPanel = new();
        private readonly AboutPanel aboutPanel = new();
        private readonly GameSlotsPanel slotsPanel = new();
        private readonly HudPanel hudPanel = new();
        private readonly YardPanel yardPanel = new();
        private readonly PlotPanel bedPanel = new();
        private readonly PlotPanel fieldPanel = new();
        private readonly HomePanel homePanel = new();
        private readonly MarketPanel marketPanel = new();
        private readonly MessagePanel messagePanel = new();
        private readonly NotepadPanel notepadPanel = new();
        private readonly PausePanel pausePanel = new();
        private readonly StagePanel stage = new();
        private readonly GameState gameState = new();

        private const int AutosavesKept = 3;
        private NavigablePanel[] GameScreens => [yardPanel, bedPanel, fieldPanel, homePanel, marketPanel];

        public Form1(WindowSettings settings)
        {
            windowSettings = settings;
            
            //form init
            InitializeComponent();
            Audio.Init();
            windowSettings.ApplyAudio();
            DoubleBuffered = true;
            ResizeRedraw = true;
            StartPosition = FormStartPosition.CenterScreen;
            
            //NOTE: NEVER use docking on any panel here except for panels like popups that use useBackdrop because doing so breaks the stupid "background dim/blur" illusion

            //settings panel construction
            settingsPanel.Visible = false;
            settingsPanel.CloseRequested += (s, e) => CloseSettings();
            settingsPanel.ApplyClicked += (s, e) =>
            {
                var oldLook = (ClientSize, Loc.Code);
                Loc.Load(windowSettings.Language);
                windowSettings.ApplyTo(this);
                windowSettings.ApplyAudio();
                windowSettings.Save();

                if (pausePanel.Visible && oldLook != (ClientSize, Loc.Code)) // the picture of the game behind the menu is out of date: open both again
                {
                    CloseSettings();
                    pausePanel.Dismiss();
                    pausePanel.Open(this);
                    OpenSettings();
                }
            };
            Controls.Add(settingsPanel);
            settingsPanel.BringToFront(); // draws over the other controls

            //about panel construction
            aboutPanel.Visible = false;
            aboutPanel.Width = settingsPanel.Width;   //so that it has the same footprint as settings
            aboutPanel.CloseRequested += (s, e) => aboutPanel.Dismiss(); //we can simply dismiss the panel since it doesn't change anything
            Controls.Add(aboutPanel);
            aboutPanel.BringToFront();

            //confirm panel construction
            confirmPanel.Dock = DockStyle.Fill;   // covers the whole form, so nothing behind is clickable
            confirmPanel.UseBackdrop = true;
            confirmPanel.Visible = false;
            confirmPanel.CloseRequested += (s, e) =>
            {
                confirmPanel.Dismiss();
                confirmPanel.WhenClosed?.Invoke();
            };
            Controls.Add(confirmPanel);

            //placeholder popup construction
            messagePanel.Dock = DockStyle.Fill;
            messagePanel.UseBackdrop = true;                 // set in code, so it doesn't depend on the designer
            messagePanel.Visible = false;
            messagePanel.CloseRequested += (s, e) =>
            {
                messagePanel.Dismiss();
                messagePanel.WhenClosed?.Invoke();
            };
            Controls.Add(messagePanel);

            notepadPanel.Dock = DockStyle.Fill;
            notepadPanel.Visible = false;
            notepadPanel.CloseRequested += (s, e) =>
            {
                notepadPanel.Dismiss();
                UpdateTutorial();
            };
            Controls.Add(notepadPanel);

            //game screens
            yardPanel.Visible = false;
            yardPanel.TravelRequested += (s, place) => ShowScreen(place);
            yardPanel.CloseRequested += (s, e) => pausePanel.Open(this);
            yardPanel.TabEdgeReached += (s, edgeArgs) => MoveFocusTo(hudPanel, edgeArgs);
            stage.Controls.Add(yardPanel);

            foreach (var screen in new GameplayPanel[] { bedPanel, fieldPanel, homePanel, marketPanel })
            {
                screen.Visible = false;
                screen.YardRequested += (s, e) => ShowScreen(GameLocation.Yard);
                screen.PlayerActed += (s, e) =>
                {
                    UpdateHudClock();
                    UpdateTutorial();
                };
                screen.CloseRequested += (s, e) => pausePanel.Open(this);
                screen.TabEdgeReached += (s, edgeArgs) => MoveFocusTo(hudPanel, edgeArgs);
                stage.Controls.Add(screen);
            }
            homePanel.SleepRequested += (s, e) => AskToSleep();

            hudPanel.Visible = false;
            hudPanel.PauseClicked += (s, e) => pausePanel.Open(this); 
            stage.Controls.Add(hudPanel);
            hudPanel.NotepadClicked += (s, e) => OpenNotepad();
            yardPanel.ChestClicked += (s, e) =>
            {
                gameState.Tutorial.Saw(TutorialStep.Chest);
                UpdateTutorial();
                Notify(Loc.Get("yard.chest"), ChestText.Describe(gameState.BedWork));
            };
            hudPanel.CloseRequested += (s, e) => pausePanel.Open(this);
            hudPanel.TabEdgeReached += (s, edgeArgs) => 
            {
                FocusScreen();
                edgeArgs.Handled = true;
            };
            UpdateHudClock();
            SetupTutorial();
            hudPanel.BringToFront(); // they lie on top of the screens, and the screens never move
            label_Hint.BringToFront();

            Controls.Add(transition);

            //pause menu construction
            pausePanel.Dock = DockStyle.Fill;
            pausePanel.UseBackdrop = true;
            pausePanel.Visible = false;
            Controls.Add(pausePanel);
            pausePanel.CloseRequested += (s, e) =>
            {
                if (settingsPanel.Visible) CloseSettings();
                pausePanel.Dismiss();
            };
            pausePanel.OptionsClicked += (s, e) => OpenSettings();
            pausePanel.SaveClicked += (s, e) =>
            {
                if (TrySave(SaveKind.Manual)) Notify(Loc.Get("dialog.information.saved.title"), Loc.Get("dialog.information.saved.message"));
                else NotifySaveFailed();
            };
            pausePanel.MainMenuClicked += (s, e) => Confirm(Loc.Get("dialog.leaveGame.title"), Loc.Get("dialog.leaveGame.message"), () => transition.Cover(this, () =>
            {
                ReturnToMenu();
                transition.Rest(() => transition.Uncover());
            }));

            //main menu panel construction
            mainMenuPanel.OptionsClicked += (s, e) => OpenSettings();
            mainMenuPanel.AboutClicked += (s, e) => OpenAbout();
            mainMenuPanel.StartClicked += (s, e) => OpenSlots();
            mainMenuPanel.ContinueClicked += (s, e) =>
            {
                if (SaveManager.GetLatestOverall() is { } latest) StartGame(latest);
            };
            mainMenuPanel.CloseRequested += (s, e) => Confirm(Loc.Get("dialog.quitGame.title"),Loc.Get("dialog.quitGame.message"), Close);
            stage.Controls.Add(mainMenuPanel);
            mainMenuPanel.SendToBack();

            //slots panel construction
            slotsPanel.UseBackdrop = true;   // dims the menu behind it, like the confirm popup
            slotsPanel.Visible = false;
            slotsPanel.CloseRequested += (s, e) =>
            {
                slotsPanel.Dismiss();
                mainMenuPanel.setContinueEnabled();
            };
            slotsPanel.StartNewGameRequested += (s, slot) =>
            {
                // a slot only counts as used after its first save, so a new game writes one right away
                if (!TryDiskWork(() => SaveManager.Save(slot, "", GameState.NewGame(), SaveKind.Auto))) NotifySaveFailed();
                slotsPanel.ReloadAll();
            };
            slotsPanel.DeleteSlotRequested += (s, slot) =>
                Confirm(Loc.Get("dialog.deleteSlot.title"),Loc.Format("dialog.deleteSlot.message", slot), () =>
                {
                    if (!TryDiskWork(() => SaveManager.DeleteSlot(slot))) NotifySaveFailed();
                    slotsPanel.ReloadAll();
                });
            slotsPanel.ContinueRequested += (s, entry) =>
            {
                System.Diagnostics.Debug.WriteLine($"Continue: {entry.GetDisplayName()}, week {entry.Data.Week}");
                StartGame(entry);
            };
            slotsPanel.LoadEntryRequested += (s, entry) =>
            {
                System.Diagnostics.Debug.WriteLine($"Load: {entry.GetDisplayName()}, week {entry.Data.Week}");
                StartGame(entry);
            };
            Controls.Add(slotsPanel);
            Controls.Add(stage); // the last one lies at the bottom, under all menus and popups
            //NOTE: this kind of panel construction is tiring to write and could possibly be completely unecessary
            //or at least much smaller if parts of construct sequence could be moved to the related panel.
#if DEBUG
            SetupDevPanel();
#endif
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HideFromScreen(true); // until the first picture is painted, or the window is seen white and half its size
            windowSettings.ApplyTo(this); // starting state
            mainMenuPanel.setContinueEnabled();
            settingsPanel.CreateWindows();
            _=Audio.PlayMusicAsync("music/menu.opus");
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            mainMenuPanel.FocusFirst(); // not in Load: before the window is shown, nothing can take the focus
            Refresh();
            HideFromScreen(false);
        }

        // The window is there and paints itself, but Windows doesn't put it on the screen
        private void HideFromScreen(bool hide)
        {
            const int DWMWA_CLOAK = 13;
            int value = hide ? 1 : 0;
            DwmSetWindowAttribute(Handle, DWMWA_CLOAK, ref value, sizeof(int));
        }

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        private void UpdateHudClock()
        {
            int? weeksLeft = gameState.IsTutorial ? null : gameState.Clock.WeeksLeft;
            hudPanel.SetTime(gameState.Clock.Week, weeksLeft, gameState.Clock.TimeOfDay);
        }

        private void Confirm(string title, string message, Action? onYes, Action? onNo = null)
        {
            confirmPanel.Ask(title, message, onYes, onNo);
            confirmPanel.Open(this);
        }
        private void Notify(string title, string message, Action? whenClosed = null)
        {
            messagePanel.Tell(title, message, whenClosed);
            messagePanel.Open(this);
        }
        private void StartGame(SaveEntry entry)
        {
            transition.Cover(this, () =>
            {
                var news = EnterGame(entry);
                if (hudPanel.Visible) transition.ShowTitle(DateTitle(), () => transition.Uncover(news));
                else transition.Rest(() => transition.Uncover(news)); // back on the menu
            });
        }

        private string DateTitle()
        {
            if (gameState.IsTutorial) return Loc.Format("transition.week", gameState.Clock.Week);
            return Loc.Format("transition.season", gameState.Cycle, gameState.Clock.Week);
        }

        // Returns the popup that waits for the player there, if there is one
        private Action? EnterGame(SaveEntry entry)
        {
            if (slotsPanel.Visible) slotsPanel.Dismiss();
            if (settingsPanel.Visible) CloseSettings();
            if (aboutPanel.Visible) aboutPanel.Dismiss();
            if (mainMenuPanel.Visible) mainMenuPanel.Dismiss();
            if (!gameState.TryLoad(entry)) //this should never happen, but i prefer to be safe
            {
                ReturnToMenu();
                return () => Notify(Loc.Get("dialog.information.saveBroken.title"), Loc.Get("dialog.information.saveBroken.message"));
            }
            if (gameState.IsGameOver)
            {
                ReturnToMenu();
                return ShowEnding;
            }
            UpdateHudClock();
            hudPanel.Visible = true;
            ShowScreen(GameLocation.Home); // a day starts at home
            return gameState.IsTutorial ? NotifyTutorialDay : null;
        }
        private bool TrySave(SaveKind kind) => TryDiskWork(() =>
        {
            SaveManager.Save(gameState.Slot, "", gameState.ToSaveData(), kind);
            SaveManager.Prune(gameState.Slot, SaveKind.Auto, AutosavesKept);
        });

        // Everything that writes or deletes save files goes through here: a full or locked disk doesn't crash the game.
        // False = it failed, and the caller tells the player when there is something to see (NotifySaveFailed).
        private bool TryDiskWork(Action work)
        {
            try
            {
                work();
                return true;
            }
            catch(Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                //*Kaboom?*
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        private void NotifySaveFailed(Action? whenClosed = null)
            => Notify(Loc.Get("dialog.information.saveFailed.title"), Loc.Get("dialog.information.saveFailed.message"), whenClosed);

        private void OpenNotepad()
        {
            gameState.Tutorial.Saw(TutorialStep.Notepad);
            notepadPanel.Bind(gameState);
            notepadPanel.Open(this);
        }

        // ---------- the end of a day ----------

        private void AskToSleep()
        {
            if (gameState.IsLastDay && gameState.IsAnythingGrowing)
            {
                Confirm(Loc.Get("sleep.leftovers.title"), Loc.Get("sleep.leftovers.message"), GoToSleep);
                return;
            }
            GoToSleep();
        }

        private void GoToSleep()
        {
            transition.Cover(this, () =>
            {
                // the tutorial skips weeks, and after the last day no week follows, so there are no days to watch
                bool watching = !gameState.IsTutorial && !gameState.IsLastDay;
                if (watching) transition.ShowWeek(DateTitle(), gameState.ThisWeek());

                var result = gameState.Sleep();
                if (gameState.Event is { } kind) transition.PassDays(gameState.EventDay + 1, () => AskForHelp(kind));
                else if (watching) transition.PassDays(GameState.DaysInWeek, () => WakeUp(result));
                else WakeUp(result);
            });
        }

        // Something stopped the week. The rest of it passes after the answer.
        private void AskForHelp(EventKind kind)
        {
            string question = Loc.Get($"event.{kind}.question") + "\n\n" + Loc.Format("event.cost", WeekEvents.HoursOf(kind));
            Confirm(Loc.Get($"event.{kind}.title"), question, () => Answer(kind, true), () => Answer(kind, false));
        }

        private void Answer(EventKind kind, bool help)
        {
            int number = gameState.AnswerEvent(help);
            string news = Loc.Format($"event.{kind}.{(help ? "helped" : "ignored")}", number);
            transition.PassDays(GameState.DaysInWeek, () => WakeUp(null, kind, news));
        }

        // Behind the curtain: the new day gets ready, then the curtain opens
        private void WakeUp(CycleResult? result, EventKind? happened = null, string news = "")
        {
            bool rescued = !gameState.IsGameOver && gameState.TryRescue();
            if (gameState.IsGameOver) ReturnToMenu();
            else ShowScreen(GameLocation.Home);
            UpdateHudClock();

            // Saved right away, so quitting now loses nothing. If it fails, the player hears about it once the curtain is open, and the news of the day come after it.
            bool saved = TrySave(SaveKind.Auto);
            void Start() => StartDay(result, rescued, happened, news);
            void Open() => transition.Uncover(saved ? Start : () => NotifySaveFailed(Start));
            transition.Rest(() =>
            {
                if (gameState.IsGameOver) Open();
                else transition.ShowTitle(DateTitle(), Open);
            });
        }

        private void StartDay(CycleResult? result, bool rescued, EventKind? happened, string news)
        {
            if (gameState.IsGameOver) ShowEnding();
            else if (result != null) ShowCycleResult(result);
            else if (gameState.IsTutorial) NotifyTutorialDay();
            else if (happened != null) // it may be the reason for the rescue, so both fit in one message
            {
                if (rescued) news += "\n\n" + Loc.Get("rescue.message");
                Notify(Loc.Get($"event.{happened}.title"), news);
            }
            else if (rescued) Notify(Loc.Get("rescue.title"), Loc.Get("rescue.message"));
        }

        private void ShowCycleResult(CycleResult result)
        {
            if (result.Cycle == 0) Notify(Loc.Get("cycle.tutorial.title"), Loc.Format("cycle.tutorial.message", result.Grade));
            else Notify(Loc.Format("cycle.finished.title", result.Cycle), Loc.Format("cycle.finished.message", result.Grade));
        }

        private void ShowEnding()
        {
            var lines = new List<string>();
            for (int cycle = 1; cycle <= GameState.LastCycle; cycle++) lines.Add(Loc.Format("ending.cycle", cycle, gameState.GradeOf(cycle)));
            lines.Add(Loc.Format("ending.average", gameState.AverageGrade));

            string ending = gameState.AverageGrade >= Grades.Passing ? "ending.good" : "ending.bad";
            Notify(Loc.Get("ending.title"), $"{string.Join("\n", lines)}\n\n{Loc.Get(ending)}");
        }

        private void MoveFocusTo(NavigablePanel panel,TabEdgeEventArgs edgeArgs)
        {
            panel.FocusFirst();
            edgeArgs.Handled = true;
        }
        private void FocusScreen() => GameScreens.First(screen => screen.Visible).FocusFirst();

        // keep: a screen that stays open, so going to sleep at home doesn't make it blink
        private void HideGameScreens(NavigablePanel? keep = null)
        {
            foreach (var screen in GameScreens)
            {
                if (screen != keep && screen.Visible) screen.Dismiss();
            }
        }
        private void ShowScreen(GameLocation place)
        {
            NavigablePanel screen;
            switch (place)
            {
                case GameLocation.Yard:
                    yardPanel.Bind(gameState);
                    screen = yardPanel;
                    break;
                case GameLocation.Bed:
                    bedPanel.Bind(gameState, gameState.BedWork);
                    screen = bedPanel;
                    break;
                case GameLocation.Field:
                    fieldPanel.Bind(gameState, gameState.FieldWork);
                    screen = fieldPanel;
                    break;
                case GameLocation.Home:
                    homePanel.Bind(gameState);
                    screen = homePanel;
                    break;
                case GameLocation.Market:
                    marketPanel.Bind(gameState);
                    screen = marketPanel;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(place), place, null);
            }
            HideGameScreens(keep: screen);
            PlaceScreen(screen);
            screen.Open(this, toFront: false);
            PlaceHud();
            UpdateTutorial();
        }

        private void PlaceScreen(NavigablePanel screen)
        {
            screen.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            if (screen is GameplayPanel gameplay) gameplay.PlaceContents(hudPanel.Width);
        }

        private void PlaceHud()
        {
            hudPanel.SetBounds(ClientSize.Width - hudPanel.Width, 0, hudPanel.Width, hudPanel.Height);
            label_Hint.SetBounds(hudPanel.Left, hudPanel.Bottom, hudPanel.Width, HintHeight);
        }

        private void ReturnToMenu()
        {
           
            if (hudPanel.Visible) hudPanel.Dismiss();
            HideGameScreens();
            UpdateTutorial();
            if (pausePanel.Visible) pausePanel.Dismiss();
            if (settingsPanel.Visible) CloseSettings();
            mainMenuPanel.setContinueEnabled();
            mainMenuPanel.Open(this, backdrop: false, toFront: false);
        }

        private void OpenSettings()
        {
            if (settingsPanel.Visible) { CloseSettings(); return; }
            if (aboutPanel.Visible) aboutPanel.Dismiss();      // they share the right side
            settingsPanel.LoadFrom(windowSettings, Screen.FromControl(this).WorkingArea.Size);
            PlaceRightPanel(settingsPanel);   // after LoadFrom, so the content is final
            settingsPanel.Open(this);
        }
        private void CloseSettings()
        {
            windowSettings.ApplyAudio(); // drops any unapplied slider preview
            settingsPanel.Dismiss();
        }
        private void OpenAbout()
        {
            if (aboutPanel.Visible) { aboutPanel.Dismiss(); return; }
            if (settingsPanel.Visible) CloseSettings();        // also drops unapplied slider previews
            PlaceRightPanel(aboutPanel);
            aboutPanel.Open(this);
        }
        private void OpenSlots()
        {
            // OLD: settingsPanel (and aboutPanel) are hidden right before slotsPanel.Open(),
            // but the backdrop screenshot still shows them. Fix at the root, not with a delay hack.
            
            //adding host.Update() in BackdropCapture.cs was the solution to this problem
            if (settingsPanel.Visible) CloseSettings();
            if (aboutPanel.Visible) aboutPanel.Dismiss();
            slotsPanel.Setup();
            slotsPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height); // full size, without docking
            slotsPanel.Open(this);
        }
        private void PlaceRightPanel(Control panel)
        {
            panel.SetBounds(ClientSize.Width - panel.Width, 0, panel.Width, ClientSize.Height);
        }
        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (windowSettings.MuteOnLostFocus) Audio.SetMuted(true);
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Audio.SetMuted(false);
        }
        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            if (settingsPanel.Visible) PlaceRightPanel(settingsPanel);
            if (aboutPanel.Visible) PlaceRightPanel(aboutPanel);
            if (slotsPanel.Visible) slotsPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            stage.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            mainMenuPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            PlaceHud();
            foreach (var screen in GameScreens)
            {
                if (screen.Visible) PlaceScreen(screen);
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Audio.Shutdown();
            base.OnFormClosed(e);
        }
    }
}