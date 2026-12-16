using System;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using KinetikNotes.Core;
using Microsoft.Win32;

namespace KinetikNotes
{
    public partial class App : Application
    {
        public const string Version = "3.0.1-moha.1";
        static string? dataOverride;
        public static string DataFolder => dataOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MOHA-KinetikNotes");
        public static bool SelfTesting { get; private set; }
        public static string SettingsPath => Path.Combine(DataFolder, "settings.json");
        public static string LayoutPath => Path.Combine(DataFolder, "layout.json");

        Mutex? single;
        EventWaitHandle? wake;
        public static NoteManager Manager { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            if (e.Args.Length >= 2 && e.Args[0] == "--self-test")
            {
                // Developer check: runs a copy against a scratch folder, opens every window, saves screenshots, then quits.
                SelfTesting = true;
                dataOverride = Path.Combine(e.Args[1], "data");
                SelfTest.Prepare(e.Args[1]);
            }
            single = new Mutex(true, SelfTesting ? "MOHA-KinetikNotes.v3.SelfTest" : "MOHA-KinetikNotes.v3.Single", out bool first);
            if (!first)
            {
                // Already running: ask that copy to open its library, then leave.
                try { EventWaitHandle.OpenExisting("MOHA-KinetikNotes.v3.Wake").Set(); } catch (WaitHandleCannotBeOpenedException) { }
                Shutdown();
                return;
            }
            DispatcherUnhandledException += (s, ex) =>
            {
                Log(ex.Exception);
                if (SelfTesting) { SelfTest.Fail(ex.Exception); ex.Handled = true; return; }
                MessageBox.Show(Loc.Get("Something went wrong:\n\n") + ex.Exception.Message + Loc.Get("\n\nYour notes are safe. Details were written to ") + Path.Combine(DataFolder, "error.log"), Loc.Get("Kinetik Notes"), MessageBoxButton.OK, MessageBoxImage.Warning);
                ex.Handled = true;
            };

            var settings = Json.LoadOrNew<AppSettings>(SettingsPath);
            // Do not import a different product’s folder or registry automatically.
            settings.Sanitize();
            Loc.Initialize(settings.Language);
            Themes.Apply(settings.Theme);

            if (string.IsNullOrWhiteSpace(settings.Folder) || !Directory.Exists(settings.Folder))
            {
                var folder = AskForFolder(settings.Folder);
                if (folder == null) { Shutdown(); return; }
                settings.Folder = folder;
            }
            Json.Save(SettingsPath, settings);

            Manager = new NoteManager(settings);
            Manager.Start();

            if (SelfTesting) { SelfTest.Run(Manager); return; }
            var signal = new EventWaitHandle(false, EventResetMode.AutoReset, "MOHA-KinetikNotes.v3.Wake");
            wake = signal;
            var waiter = new Thread(() =>
            {
                while (true)
                {
                    try { signal.WaitOne(); } catch (ObjectDisposedException) { return; }
                    Dispatcher.BeginInvoke(new Action(() => Manager.ShowLibrary()));
                }
            }) { IsBackground = true, Name = "Wake" };
            waiter.Start();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try { Manager?.Dispose(); } catch (Exception ex) { Log(ex); }
            wake?.Dispose();
            single?.Dispose();
            base.OnExit(e);
        }

        public static string? AskForFolder(string? current)
        {
            var d = new OpenFolderDialog { Title = Loc.Get("Choose the folder for your notes (Markdown files)"), Multiselect = false };
            if (!string.IsNullOrEmpty(current) && Directory.Exists(current)) d.InitialDirectory = current;
            if (d.ShowDialog() == true) return d.FolderName;
            if (!string.IsNullOrEmpty(current) && Directory.Exists(current)) return current;
            // First run and no folder picked: make one in Documents with a welcome note.
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MOHA-KinetikNotes");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                SafeFile.CreateNew(folder, Loc.Arabic ? "مرحبًا" : "Welcome", Loc.Arabic ? WelcomeArabic : WelcomeEnglish);
            }
            return folder;
        }

        const string WelcomeArabic = "---\ncolor: yellow\n---\n# مرحبًا بك في MOHA-KinetikNotes\n\nتُحفظ كل ملاحظة في ملف Markdown.\n\n- [ ] انقر مرتين لتحرير الملاحظة.\n- [ ] استخدم Ctrl+Alt+Space لفتح ملاحظة سريعة.\n- [ ] استخدم Ctrl+Alt+L لفتح المكتبة.\n";

        const string WelcomeEnglish = "---\ncolor: yellow\n---\n# Welcome to Kinetik Notes\n\nEach note is a Markdown file in this folder.\n\n- [ ] Double-click this note to edit it\n- [ ] Drag the title bar; notes snap to edges and each other\n- [ ] Press Ctrl+Alt+Space for a quick note\n- [ ] Press Ctrl+Alt+L for the notes library\n- [ ] Right-click the title for colours, reminders and attaching\n";

        public static void Log(Exception ex)
        {
            try
            {
                Directory.CreateDirectory(DataFolder);
                File.AppendAllText(Path.Combine(DataFolder, "error.log"), DateTime.Now.ToString("s") + " " + Version + "\n" + ex + "\n\n");
            }
            catch (IOException) { }
        }
    }
}
