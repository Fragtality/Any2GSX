using Any2GSX.AppConfig;
using Any2GSX.UI.Views.Audio;
using Any2GSX.UI.Views.Automation;
using Any2GSX.UI.Views.Monitor;
using Any2GSX.UI.Views.Plugins;
using Any2GSX.UI.Views.Profiles;
using Any2GSX.UI.Views.Settings;
using CFIT.AppTools;
using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Any2GSX.UI
{
    public interface IView
    {
        public void Start();
        public void Stop();
    }

    public partial class AppWindow : Window
    {
        public static UiIconLoader IconLoader { get; } = new(Assembly.GetExecutingAssembly(), IconLoadSource.Embedded, "Any2GSX.UI.Icons.");
        protected virtual Button CurrentButton { get; set; } = null;
        protected virtual IView CurrentView { get; set; } = null;
        public virtual bool IsFirstOpen { get; set; } = true;
        protected static SolidColorBrush BrushDefault { get; } = SystemColors.WindowFrameBrush;
        protected static SolidColorBrush BrushHighlight { get; } = SystemColors.HighlightBrush;
        protected static Thickness ThicknessDefault { get; } = new(1);
        protected static Thickness ThicknessHighlight { get; } = new(1.5);

        protected virtual IView ViewMonitor { get; } = new ViewMonitor();
        protected virtual IView ViewAutomation { get; } = new ViewAutomation();
        protected virtual IView ViewAudio { get; } = new ViewAudio();
        protected virtual IView ViewProfiles { get; } = new ViewProfiles();
        protected virtual IView ViewPlugins { get; }
        protected virtual IView ViewSettings { get; } = new ViewSettings();

        protected virtual Config Config => AppService.Instance?.Config;

        public AppWindow()
        {
            InitializeComponent();
            this.Loaded += OnWindowLoaded;
            this.IsVisibleChanged += OnVisibleChanged;
            ViewPlugins = new ViewPlugins(this);

            ButtonMonitor.Click += (_, _) => SetView(ButtonMonitor, ViewMonitor);
            ButtonAutomation.Click += (_, _) => SetView(ButtonAutomation, ViewAutomation);
            ButtonAudio.Click += (_, _) => SetView(ButtonAudio, ViewAudio);
            ButtonProfiles.Click += (_, _) => SetView(ButtonProfiles, ViewProfiles);
            ButtonPlugins.Click += (_, _) => SetView(ButtonPlugins, ViewPlugins);
            ButtonSettings.Click += (_, _) => SetView(ButtonSettings, ViewSettings);

            Any2GSX.Instance.NewVersion += (version, timestamp) => SetAppUpdateNotice("Version", $"{version.ToString(3)}-{timestamp}");
            Any2GSX.Instance.NewBuild += (version, timestamp) => SetAppUpdateNotice("Build", $"{version.ToString(3)}-{timestamp}");

            if (string.IsNullOrWhiteSpace(Config?.SimbriefUser))
            {
                SetView(ButtonSettings, ViewSettings);
                Config.ForceOpen = true;
            }
        }

        public virtual void SetAppUpdateNotice(string type, string version)
        {
            LabelVersionCheck.Inlines.Add($"New App {type} ");
            var run = new Run($"{version}");

            Hyperlink hyperlink = new(run)
            {
                NavigateUri = new Uri(AppService.Instance.Definition.ProductLatestUrl)
            };
            LabelVersionCheck.Inlines.Add(hyperlink);
            LabelVersionCheck.Inlines.Add(" available!");
            this.AddHandler(Hyperlink.RequestNavigateEvent, new RequestNavigateEventHandler(Nav.RequestNavigateHandler));
            PanelVersion.Visibility = Visibility.Visible;
            Any2GSX.Instance.NotifyIcon.SetIconUpdate();
            this.Icon = Any2GSX.Instance.NotifyIcon.Model.AppIcon.ToImageSource();
        }

        public virtual void SetPluginUpdateNotice()
        {
            LabelPluginUpdate.Inlines.Clear();
            LabelPluginUpdate.Inlines.Add("Plugin/Channel/Profile Updates available!");
            PanelPluginUpdate.Visibility = Visibility.Visible;
        }

        public virtual void RemovePluginUpdateNotice()
        {
            LabelPluginUpdate.Inlines.Clear();
            PanelPluginUpdate.Visibility = Visibility.Collapsed;
        }

        protected virtual void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            AppService.Instance.NotifyProfileChanged();
            if (CurrentButton == null)
                SetView(ButtonAutomation, ViewAutomation);
        }

        protected virtual void OnVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (this.Visibility != Visibility.Visible)
                CurrentView?.Stop();
            else
            {
                CurrentView?.Start();
                if (IsFirstOpen)
                    _ = TaskTools.RunDelayed(() => this.IsFirstOpen = false, 125);
            }
        }

        protected virtual void SetView(Button menuButton, IView viewControl)
        {
            CurrentView?.Stop();

            if (CurrentButton != null)
            {
                CurrentButton.IsHitTestVisible = true;
                CurrentButton.BorderBrush = BrushDefault;
                CurrentButton.BorderThickness = ThicknessDefault;
            }

            if (CurrentView != null)
                ViewControl.SizeChanged -= OnViewSizeChanged;

            CurrentButton = menuButton;
            CurrentButton.IsHitTestVisible = false;
            CurrentButton.BorderBrush = BrushHighlight;
            CurrentButton.BorderThickness = ThicknessHighlight;

            ViewControl.Content = viewControl;
            CurrentView = viewControl;
            ViewControl.SizeChanged += OnViewSizeChanged;
            viewControl.Start();
            InvalidateArrange();
            InvalidateMeasure();
            InvalidateVisual();
        }

        protected virtual void OnViewSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                double height = Math.Max(ViewControl.ActualHeight + 96, 0);
                this.MinHeight = height;
                this.Height = height;
            }
            catch { }
        }
    }
}
