namespace LifeTracker
{
    using System;
    using System.IO;
    using Windows.Storage;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.UI.Xaml;
    using Pages;
    using Services;

    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            Services = ConfigureServices();
            InitializeComponent();
            CreateAppFolder();
        }

        private static void CreateAppFolder()
        {
            var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var subFolderPath = Path.Combine(path, "LifeTracker");
            if (Directory.Exists(subFolderPath))
                return;

            try
            {
                // Try to create the directory
                Directory.CreateDirectory(subFolderPath);
                Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(subFolderPath));
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("The caller does not have the required permission to create `{0}`", path);
            }
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();
            
            // Services
            services.AddSingleton<ICategoryService>(x => 
                ActivatorUtilities.CreateInstance<CategoryService>(x, ApplicationData.Current.LocalFolder));
            
            // Views
            services.AddTransient<CategoriesPage>();
            
            return services.BuildServiceProvider();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }
    }
}
