using SQLiteApp.Services;

namespace SQLiteApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            Task.Run(async () =>
            {
                try
                {
                    await SQLiteDatabaseHelper.InitializeAsync();
                    System.Diagnostics.Debug.WriteLine("Database initialized successfully during app startup");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error initializing database during startup: {ex.Message}");
                }
            });
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}