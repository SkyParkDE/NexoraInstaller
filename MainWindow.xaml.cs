
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace NexoraInstaller
{
    public partial class MainWindow : Window
    {
        private UIElement _homeContent = null!;

        private readonly string _defaultFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs",
            "NEXORA"
        );

        public MainWindow()
        {
            InitializeComponent();
            _homeContent = (UIElement)Content;
        }

        // Startseite
        private void Home_Click(object sender, RoutedEventArgs e)
        {
            Content = _homeContent;
        }

        // Installationsseite
        private void InstallButton_Click(object sender, RoutedEventArgs e)
        {
            ShowSetupPage();
        }

        private void PrepareInstall_Click(object sender, RoutedEventArgs e)
        {
            ShowSetupPage();
        }

        // Navigation: Versionen
        private void Versions_Click(object sender, RoutedEventArgs e)
        {
            ShowInfoPage(
                "VERSIONEN",
                "Die Versionsverwaltung wird noch eingerichtet."
            );
        }

        // Navigation: Einstellungen
        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            ShowInfoPage(
                "EINSTELLUNGEN",
                "Die NEXORA-Einstellungen werden noch eingerichtet."
            );
        }

        // Navigation: Über
        private void About_Click(object sender, RoutedEventArgs e)
        {
            ShowInfoPage(
                "ÜBER NEXORA",
                "NEXORA – Dein Minecraft Launcher."
            );
        }

        // Allgemeine Informationsseite
        private void ShowInfoPage(string title, string message)
        {
            var panel = new StackPanel
            {
                Margin = new Thickness(65),
                VerticalAlignment = VerticalAlignment.Center
            };

            panel.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 30,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 20)
            });

            panel.Children.Add(new TextBlock
            {
                Text = message,
                FontSize = 15,
                Foreground = Brushes.LightGray,
                Margin = new Thickness(0, 0, 0, 25)
            });

            var back = new Button
            {
                Content = "Zurück",
                Width = 140,
                Height = 36,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            back.Click += (s, e) => Content = _homeContent;
            panel.Children.Add(back);

            Content = new Grid
            {
                Background = new SolidColorBrush(Color.FromRgb(9, 11, 22)),
                Children = { panel }
            };
        }

        // Setup-Assistent
        private void ShowSetupPage()
        {
            var page = new Grid
            {
                Background = new SolidColorBrush(Color.FromRgb(9, 11, 22)),
                Margin = new Thickness(65)
            };

            var layout = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center
            };

            TextBlock MakeText(string text, double size, bool bold = false)
            {
                return new TextBlock
                {
                    Text = text,
                    FontSize = size,
                    FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = Brushes.White,
                    Margin = new Thickness(0, 0, 0, 14)
                };
            }

            layout.Children.Add(MakeText("NEXORA SETUP", 30, true));
            layout.Children.Add(MakeText(
                "Installiere NEXORA auf deinem Computer.", 15));

            layout.Children.Add(MakeText("Installationsordner", 14, true));

            var folderBox = new TextBox
            {
                Text = _defaultFolder,
                Height = 38,
                FontSize = 14,
                Padding = new Thickness(8),
                Background = new SolidColorBrush(Color.FromRgb(24, 27, 44)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(70, 75, 110))
            };

            layout.Children.Add(folderBox);

            var browseButton = new Button
            {
                Content = "Durchsuchen",
                Width = 140,
                Height = 36,
                Margin = new Thickness(0, 10, 0, 20),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            browseButton.Click += (s, e) =>
            {
                var dialog = new OpenFolderDialog
                {
                    Title = "NEXORA-Installationsordner auswählen"
                };

                if (dialog.ShowDialog(this) == true)
                    folderBox.Text = dialog.FolderName;
            };

            layout.Children.Add(browseButton);

            var desktopCheck = new CheckBox
            {
                Content = "Desktop-Verknüpfung erstellen",
                IsChecked = true,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 5, 0, 12)
            };

            var startCheck = new CheckBox
            {
                Content = "Eintrag im Startmenü erstellen",
                IsChecked = true,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 20)
            };

            layout.Children.Add(desktopCheck);
            layout.Children.Add(startCheck);

            var progress = new ProgressBar
            {
                Height = 12,
                Minimum = 0,
                Maximum = 100,
                Margin = new Thickness(0, 10, 0, 10)
            };

            var status = MakeText("Bereit zur Installation.", 13);

            layout.Children.Add(progress);
            layout.Children.Add(status);

            var installButton = new Button
            {
                Content = "NEXORA INSTALLIEREN",
                Width = 250,
                Height = 48,
                Background = new SolidColorBrush(Color.FromRgb(121, 85, 255)),
                Foreground = Brushes.White,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 10, 0, 0)
            };

            layout.Children.Add(installButton);

            var backButton = new Button
            {
                Content = "Zurück zur Startseite",
                Width = 180,
                Height = 36,
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 18, 0, 0)
            };

            backButton.Click += (s, e) => Content = _homeContent;
            layout.Children.Add(backButton);

            installButton.Click += async (s, e) =>
            {
                installButton.IsEnabled = false;
                browseButton.IsEnabled = false;
                backButton.IsEnabled = false;

                try
                {
                    string target = folderBox.Text.Trim();

                    if (string.IsNullOrWhiteSpace(target))
                        throw new Exception("Bitte einen Installationsordner auswählen.");

                    string source = AppContext.BaseDirectory;

                    if (Path.GetFullPath(target).TrimEnd('\\').Equals(
                        Path.GetFullPath(source).TrimEnd('\\'),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new Exception("Bitte einen anderen Installationsordner wählen.");
                    }

                    string[] files = Directory.GetFiles(
                        source, "*", SearchOption.AllDirectories);

                    if (files.Length == 0)
                        throw new Exception("Keine Programmdateien gefunden.");

                    Directory.CreateDirectory(target);

                    int completed = 0;

                    foreach (string file in files)
                    {
                        string relative = Path.GetRelativePath(source, file);
                        string destination = Path.Combine(target, relative);

                        Directory.CreateDirectory(
                            Path.GetDirectoryName(destination)!);

                        await Task.Run(() => File.Copy(file, destination, true));

                        completed++;
                        progress.Value = completed * 100.0 / files.Length;
                        status.Text = $"Installiere Dateien: {completed}/{files.Length}";
                    }

                    string exe = Path.Combine(target, "NexoraInstaller.exe");

                    if (!File.Exists(exe))
                    {
                        throw new Exception(
                            "NexoraInstaller.exe fehlt. Bitte zuerst das Programm veröffentlichen."
                        );
                    }

                    if (desktopCheck.IsChecked == true)
                    {
                        string desktop = Environment.GetFolderPath(
                            Environment.SpecialFolder.DesktopDirectory);

                        CreateShortcut(
                            Path.Combine(desktop, "NEXORA.lnk"), exe);
                    }

                    if (startCheck.IsChecked == true)
                    {
                        string programs = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
                            "Programs");

                        Directory.CreateDirectory(programs);

                        CreateShortcut(
                            Path.Combine(programs, "NEXORA.lnk"), exe);
                    }

                    progress.Value = 100;
                    status.Text = "NEXORA wurde erfolgreich installiert!";
                    installButton.Content = "INSTALLATION ABGESCHLOSSEN";
                }
                catch (Exception ex)
                {
                    status.Text = "Fehler: " + ex.Message;
                    installButton.IsEnabled = true;
                    browseButton.IsEnabled = true;
                    backButton.IsEnabled = true;
                }
            };

            page.Children.Add(layout);
            Content = page;
        }
        private static void CreateShortcut(string path, string target)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell")
                ?? throw new Exception("Windows-Verknüpfungen sind nicht verfügbar.");

            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic shortcut = shell.CreateShortcut(path);
            shortcut.TargetPath = target;
            shortcut.WorkingDirectory = Path.GetDirectoryName(target);
            shortcut.Description = "NEXORA Launcher";
            shortcut.Save();
        }
    }
}
