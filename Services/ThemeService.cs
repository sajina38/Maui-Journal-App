namespace JournalApp_One.Services
{
    public class ThemeService
    {
        public string CurrentTheme { get; private set; } = "dark";
        public string PageTitle { get; private set; } = "";

        public event Action? Changed;

        public void Toggle()
        {
            CurrentTheme = CurrentTheme == "dark" ? "light" : "dark";
            Changed?.Invoke();
        }

        public void SetTitle(string title)
        {
            PageTitle = title ?? "";
            Changed?.Invoke();
        }
    }
}