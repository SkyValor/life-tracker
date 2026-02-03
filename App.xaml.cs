namespace LifeTracker;

using System;
using System.IO;
using System.Net.Http;
using Windows.Storage;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Pages;
using Services;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public partial class App
{
    public new static App Current => (App)Application.Current;
    
    public HttpClient HttpClient { get; }
    public Window? Window { get; private set; }
    public string ConnectionString { get; }
    public string ThumbnailDirectory { get; }
    public IServiceProvider Services { get; }

    /// <summary>
    /// Initializes the singleton application object.  This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        Services = ConfigureServices();
        InitializeComponent();

        var local = ApplicationData.Current.LocalFolder.Path;
        
        // Setting up the database file.
        var databasePath = Path.Combine(local, "db");
        if (!Directory.Exists(databasePath))
            Directory.CreateDirectory(databasePath);
        
        databasePath = Path.Combine(databasePath, "link_manager_db.sqlite");
        if (!File.Exists(databasePath))
            File.Create(databasePath).Dispose();
        
        // Setting up the images' directory.
        ThumbnailDirectory = Path.Combine(local, "thumbnail");
        if (!Directory.Exists(ThumbnailDirectory))
            Directory.CreateDirectory(ThumbnailDirectory);
        
        // Set the connection string.
        ConnectionString = $"Data Source={databasePath} Version=3.38.0";
        Console.WriteLine("Connection string: " + ConnectionString);
        
        // Set the HttpClient.
        var socketsHandler = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(2),
        };
        HttpClient = new HttpClient(socketsHandler);
    }

    private void RecreateTables()
    {
        var connection = new SqliteConnection(ConnectionString);
        try
        {
            // Create database if necessary
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                var sql = """
                          CREATE TABLE IF NOT EXISTS Category(
                              id    INTEGER PRIMARY KEY,
                              name  TEXT    UNIQUE NOT NULL,
                              color TEXT,
                              CHECK(LENGTH(name) <= 36 AND LENGTH(color <= 11))
                          );
                          """;
                using var createCategories = new SqliteCommand(sql, connection, transaction);
                createCategories.ExecuteNonQuery();
                sql = """
                      CREATE TABLE IF NOT EXISTS Tag(
                          id          INTEGER PRIMARY KEY,
                          name        TEXT    UNIQUE NOT NULL,
                          description TEXT,
                          category_id INTEGER,
                          FOREIGN KEY (category_id) REFERENCES Category (id)
                              ON DELETE SET NULL
                      );
                      """;
                using var createTag = new SqliteCommand(sql, connection, transaction);
                createTag.ExecuteNonQuery();
                sql = """
                      CREATE TABLE IF NOT EXISTS Link(
                          id          INTEGER PRIMARY KEY,
                          url         TEXT    UNIQUE NOT NULL,
                          title       TEXT    NOT NULL,
                          description TEXT,
                          tag_ids     TEXT,
                          thumbnail   TEXT,
                          created_at  TEXT    NOT NULL
                      );
                      """;
                using var createLink = new SqliteCommand(sql, connection, transaction);
                createLink.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (SqliteException ex)
            {
                transaction.Rollback();
                Console.WriteLine(ex.Message);
            }
        }
        catch (SqliteException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            connection.Close();
        }
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();
            
        // Services
        services.AddSingleton<ICategoryService>(x => ActivatorUtilities.CreateInstance<CategoryServiceSqlite>(x));
        services.AddSingleton<ILinkService>(x => ActivatorUtilities.CreateInstance<LinkServiceSqlite>(x));
        services.AddSingleton<ITagService>(x => ActivatorUtilities.CreateInstance<TagServiceSqlite>(x));
            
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
        Window = new MainWindow();
        Window.Activate();
    }
        
}
