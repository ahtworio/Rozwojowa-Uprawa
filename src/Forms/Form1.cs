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
        private readonly MainMenuPanel mainMenuPanel = new();
        private readonly AboutPanel aboutPanel = new();
        private readonly GameSlotsPanel slotsPanel = new();
        private readonly HudPanel hudPanel = new();
        private readonly YardPanel yardPanel = new();
        private readonly LocationPanel locationPanel = new();
        private readonly PlotPanel plotPanel = new();
        private readonly MessagePanel messagePanel = new();
        private readonly PausePanel pausePanel = new();
        private readonly GameState gameState = new();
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
                Loc.Load(windowSettings.Language);
                windowSettings.ApplyTo(this);
                windowSettings.ApplyAudio();
                windowSettings.Save();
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
            confirmPanel.CloseRequested += (s, e) => confirmPanel.Dismiss();
            Controls.Add(confirmPanel);

            //placeholder popup construction
            messagePanel.Dock = DockStyle.Fill;
            messagePanel.UseBackdrop = true;                 // set in code, so it doesn't depend on the designer
            messagePanel.Visible = false;
            messagePanel.CloseRequested += (s, e) => messagePanel.Dismiss();
            Controls.Add(messagePanel);

            //game screens
            yardPanel.Visible = false;
            yardPanel.TravelRequested += (s, place) => ShowScreen(place);
            yardPanel.CloseRequested += (s, e) => pausePanel.Open(this);
            yardPanel.TabEdgeReached += (s, edgeArgs) => MoveFocusTo(hudPanel, edgeArgs);
            Controls.Add(yardPanel);

            locationPanel.Visible = false;
            locationPanel.YardRequested += (s, e) => ShowScreen(GameLocation.Yard);
            locationPanel.CloseRequested += (s, e) => pausePanel.Open(this);
            locationPanel.TabEdgeReached += (s, edgeArgs) => MoveFocusTo(hudPanel, edgeArgs);
            Controls.Add(locationPanel);

            plotPanel.Visible = false;
            plotPanel.YardRequested += (s, e) => ShowScreen(GameLocation.Yard);
            plotPanel.TimeSpent += (s, e) => UpdateHudClock();
            plotPanel.CloseRequested += (s, e) => pausePanel.Open(this);
            plotPanel.TabEdgeReached += (s, edgeArgs) => MoveFocusTo(hudPanel, edgeArgs);
            Controls.Add(plotPanel);

            hudPanel.Visible = false;
            hudPanel.PauseClicked += (s, e) => pausePanel.Open(this); 
            Controls.Add(hudPanel);
            hudPanel.NotepadClicked += (s, e) => Notify("", Loc.Get("placeholder.text")); //set this to correct location once the feature is done
            yardPanel.ChestClicked += (s, e) => Notify("", Loc.Get("placeholder.text")); //set this to correct location once the feature is done
            hudPanel.CloseRequested += (s, e) => pausePanel.Open(this);
            hudPanel.TabEdgeReached += (s, edgeArgs) => 
            {
                FocusScreen();
                edgeArgs.Handled = true;
            };
            UpdateHudClock();
            gameState.Clock.LastWeek += (s, e) => Debug.WriteLine("Last week happens");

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
            pausePanel.SaveClicked += (s, e) => SaveGame();
            pausePanel.MainMenuClicked += (s, e) => Confirm(Loc.Get("dialog.leaveGame.title"), Loc.Get("dialog.leaveGame.message"), ReturnToMenu);

            //main menu panel construction
            mainMenuPanel.OptionsClicked += (s, e) => OpenSettings();
            mainMenuPanel.AboutClicked += (s, e) => OpenAbout();
            mainMenuPanel.StartClicked += (s, e) => OpenSlots();
            mainMenuPanel.ContinueClicked += (s, e) =>
            {
                if (SaveManager.GetLatestOverall() is { } latest) StartGame(latest);
            };
            mainMenuPanel.CloseRequested += (s, e) => Confirm(Loc.Get("dialog.quitGame.title"),Loc.Get("dialog.quitGame.message"), Close);
            Controls.Add(mainMenuPanel);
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
                SaveManager.Save(slot, "", new SaveData(), SaveKind.Auto);
                slotsPanel.ReloadAll();
            };
            slotsPanel.DeleteSlotRequested += (s, slot) =>
                Confirm(Loc.Get("dialog.deleteSlot.title"),Loc.Format("dialog.deleteSlot.message", slot), () =>
                {
                    SaveManager.DeleteSlot(slot);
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
            //NOTE: this kind of panel construction is tiring to write and could possibly be completely unecessary
            //or at least much smaller if parts of construct sequence could be moved to the related panel.
#if DEBUG
            SetupDevPanel();
#endif
        }
        //background bullshit
        private readonly Image background = Properties.Resources.MMenu_BG;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            RectangleF bounds = ImageFit.Cover(ClientSize, background.Size);
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(background,bounds);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            windowSettings.ApplyTo(this); // starting state
            mainMenuPanel.setContinueEnabled();
            mainMenuPanel.Open(this, backdrop: false); // focus the menu on startup
            _=Audio.PlayMusicAsync("music/menu.opus");
        }
        private void UpdateHudClock()
        {
            hudPanel.SetTime(gameState.Clock.Week, gameState.Clock.WeeksLeft, gameState.Clock.TimeOfDay);
        }

        private void Confirm(string title, string message, Action? onYes)
        {
            confirmPanel.Ask(title, message, onYes);
            confirmPanel.Open(this);
        }
        private void Notify(string title, string message)
        {
            messagePanel.Tell(title, message);
            messagePanel.Open(this);
        }
        private void StartGame(SaveEntry entry)
        {
            if (slotsPanel.Visible) slotsPanel.Dismiss();
            if (mainMenuPanel.Visible) mainMenuPanel.Dismiss();
            if (!gameState.TryLoad(entry)) //this should never happen, but i prefer to be safe
            {
                ReturnToMenu();
                Notify(Loc.Get("dialog.information.saveBroken.title"), Loc.Get("dialog.information.saveBroken.message"));
                return;
            }
            UpdateHudClock();
            hudPanel.Visible = true;
            ShowScreen(GameLocation.Yard);
        }
        private void SaveGame()
        {
            try
            {
                SaveManager.Save(gameState.Slot, "", gameState.ToSaveData(), SaveKind.Manual);
                Notify(Loc.Get("dialog.information.saved.title"), Loc.Get("dialog.information.saved.message"));
            }
            catch(Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                //*Kaboom?*
                Notify(Loc.Get("dialog.information.saveFailed.title"), Loc.Get("dialog.information.saveFailed.message"));
                Debug.WriteLine(ex.Message);
            }
        }

        private void MoveFocusTo(NavigablePanel panel,TabEdgeEventArgs edgeArgs)
        {
            panel.FocusFirst();
            edgeArgs.Handled = true;
        }
        private void FocusScreen()
        {
            if (yardPanel.Visible) yardPanel.FocusFirst();
            else if (plotPanel.Visible) plotPanel.FocusFirst();
            else locationPanel.FocusFirst();
        }
        private void ShowScreen(GameLocation place)
        {
            if(locationPanel.Visible) locationPanel.Dismiss();
            if(yardPanel.Visible) yardPanel.Dismiss();
            if (plotPanel.Visible) plotPanel.Dismiss();
            
            if (place == GameLocation.Yard) {
                yardPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
                yardPanel.Open(this); 
            }
            else if (place == GameLocation.Bed)
            {
                PlacePlotPanel();
                plotPanel.Bind(gameState.BedWork, gameState.CurrentWeather.Temperature);
                plotPanel.Open(this);
            }
            else
            {
                locationPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
                locationPanel.Bind(place);
                locationPanel.Open(this);
            }
            
            hudPanel.BringToFront();
            PlaceHud();
        }

        private void PlacePlotPanel()
        {
            plotPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            plotPanel.PlaceContents(hudPanel.Width);
        }

        private void PlaceHud() => hudPanel.SetBounds(ClientSize.Width - hudPanel.Width, 0, hudPanel.Width, hudPanel.Height);

        private void ReturnToMenu()
        {
           
            if (hudPanel.Visible) hudPanel.Dismiss();
            if (yardPanel.Visible) yardPanel.Dismiss();
            if (locationPanel.Visible) locationPanel.Dismiss();
            if (plotPanel.Visible) plotPanel.Dismiss();
            if (pausePanel.Visible) pausePanel.Dismiss();
            if (settingsPanel.Visible) CloseSettings();
            mainMenuPanel.setContinueEnabled();
            mainMenuPanel.Open(this, backdrop: false);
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
            PlaceHud();
            if (yardPanel.Visible) yardPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            if (locationPanel.Visible) locationPanel.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            if (plotPanel.Visible) PlacePlotPanel();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            background.Dispose();
            Audio.Shutdown();
            base.OnFormClosed(e);
        }
    }
}