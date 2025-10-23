namespace PracticaTodo3556136
{
    public partial class App : Application
    {
        public App(AppShell appShell)  // ✅ Inyectar AppShell
        {
            InitializeComponent();
            MainPage = appShell;
        }
    }
}
