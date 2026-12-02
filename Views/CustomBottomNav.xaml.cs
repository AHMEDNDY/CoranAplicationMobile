namespace CoranWarshSynchroniser.Views;

public partial class CustomBottomNav : ContentView
{
    private static readonly Color ActiveBackground =
        Color.FromArgb("#1557BC");

    private static readonly Color ActiveStroke =
        Color.FromArgb("#F1C665");

    private static readonly Color ActiveText =
        Color.FromArgb("#FFD971");

    private bool _isNavigating;

    private Shell? _subscribedShell;

    public CustomBottomNav()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        if (_subscribedShell is not null)
            _subscribedShell.Navigated -= ShellNavigated;

        _subscribedShell = Shell.Current;

        if (_subscribedShell is not null)
            _subscribedShell.Navigated += ShellNavigated;

        RefreshActiveTab();
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        if (_subscribedShell is not null)
        {
            _subscribedShell.Navigated -= ShellNavigated;
            _subscribedShell = null;
        }
    }

    private void ShellNavigated(
        object? sender,
        ShellNavigatedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(RefreshActiveTab);
    }

    // Gestion de l'onglet actif

    private void RefreshActiveTab()
    {
        string page = Shell.Current?
            .CurrentPage?.GetType().Name ?? "MainPage";

        string key = page switch
        {
            "MainPage" => "home",
            "DuaHubPage" or "DuasPage" => "dua",
            "FavoriteHubPage" => "favorite",
            "QuranSettingsPage" => "settings",

            "SouratesPage" or "AudioPage"
                or "QuranReaderPage" => "quran",

            _ when page.Contains("Dua",
                StringComparison.OrdinalIgnoreCase) => "dua",

            _ when page.Contains("Favorite",
                StringComparison.OrdinalIgnoreCase) => "favorite",

            _ when page.Contains("Settings",
                StringComparison.OrdinalIgnoreCase) => "settings",

            _ => "quran"
        };

        (Border tab, Label label, Image image,
            string imageName, string id)[] items =
        {
        (TabQuran, TextQuran, IconQuran,
            "ui_footer_quran", "quran"),

        (TabDua, TextDua, IconDua,
            "ui_footer_dua", "dua"),

        (TabHome, TextHome, IconHome,
            "ui_footer_home", "home"),

        (TabFavorites, TextFavorites, IconFavorites,
            "ui_footer_bookmark", "favorite"),

        (TabSettings, TextSettings, IconSettings,
            "ui_footer_settings", "settings")
    };

        foreach (var item in items)
        {
            bool active = item.id == key;

            item.tab.BackgroundColor = active
                ? Color.FromArgb("#1557BC")
                : Colors.Transparent;

            item.tab.Stroke = new SolidColorBrush(
                active
                    ? Color.FromArgb("#F1C665")
                    : Colors.Transparent);

            item.tab.StrokeThickness = active ? 2 : 0;

            item.tab.StrokeShape =
                new Microsoft.Maui.Controls.Shapes.RoundRectangle
                {
                    CornerRadius = new CornerRadius(
                        item.id == "home" ? 27 : 18)
                };

            item.label.TextColor = active
                ? Color.FromArgb("#FFD971")
                : Colors.White;

            string suffix = active ? "gold" : "white";

            item.image.Source =
                $"{item.imageName}_{suffix}.png";

            item.image.IsVisible = true;
            item.image.Opacity = 1;
        }
    }


    // Navigation sécurisée
    private async Task GoAsync(string route)
    {
        var shell = Shell.Current;

        if (shell is null || _isNavigating)
            return;

        if (shell.CurrentPage?.GetType().Name == route)
            return;

        if (route == "home" &&
            shell.CurrentPage?.GetType().Name == "MainPage")
            return;

        try
        {
            _isNavigating = true;

            if (route == "home")
            {
                await shell.GoToAsync("//home");
            }
            else
            {
                // Réinitialiser l'historique
                await shell.GoToAsync("//home", false);

                // Naviguer vers la page sélectionnée
                await shell.GoToAsync(route);
            }

            RefreshActiveTab();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Navigation error: {ex.Message}");
        }
        finally
        {
            _isNavigating = false;
        }
    }

    // القرآن
    private async void OnQuranTapped(
        object sender, TappedEventArgs e)
    {
        await GoAsync(nameof(SouratesPage));
    }

    // الأدعية
    private async void OnDuaTapped(
        object sender, TappedEventArgs e)
    {
        await GoAsync(nameof(DuasPage));
    }

    // الرئيسية
    private async void OnHomeTapped(
        object sender, TappedEventArgs e)
    {
        await GoAsync("home");
    }

    // المفضلة
    private async void OnFavoritesTapped(
        object sender, TappedEventArgs e)
    {
        await GoAsync(nameof(FavoriteHubPage));
    }

    // الإعدادات
    private async void OnSettingsTapped(
        object sender, TappedEventArgs e)
    {
        await GoAsync(nameof(QuranSettingsPage));
    }
}
