using SQLite;
using SQLiteApp.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace SQLiteApp.Services
{
    public static class SQLiteDatabaseHelper
    {
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static SQLiteAsyncConnection? _connection;
        private static string? _databasePath;

        /// <summary>
        /// Gets the database path with validation and logging
        /// </summary>
        private static string GetDatabasePath()
        {
            if (string.IsNullOrEmpty(_databasePath))
            {
                var appDataDir = FileSystem.AppDataDirectory;
                System.Diagnostics.Debug.WriteLine($"App data directory: {appDataDir}");

                // Ensure the directory exists
                if (!Directory.Exists(appDataDir))
                {
                    Directory.CreateDirectory(appDataDir);
                    System.Diagnostics.Debug.WriteLine($"Created app data directory: {appDataDir}");
                }

                _databasePath = Path.Combine(appDataDir, "TestApp.db3");
                System.Diagnostics.Debug.WriteLine($"Database path: {_databasePath}");
            }
            return _databasePath;
        }

        /// <summary>
        /// Validates connection health and reconnects if necessary
        /// </summary>
        private static async Task<bool> ValidateConnectionAsync()
        {
            if (_connection == null) return false;

            try
            {
                // Test connection with a simple query
                await _connection.ExecuteScalarAsync<int>("SELECT 1");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection validation failed: {ex.Message}");
                _connection = null;
                return false;
            }
        }

        /// <summary>
        /// Initializes the SQLite database connection and creates tables if they don't exist.
        /// This method is thread-safe and can be called multiple times safely.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when database initialization fails</exception>
        public static async Task InitializeAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                // Check if we have a valid connection
                if (_connection != null && await ValidateConnectionAsync())
                {
                    System.Diagnostics.Debug.WriteLine("Database connection already valid");
                    return;
                }

                string dbPath = GetDatabasePath();
                bool dbExisted = File.Exists(dbPath);

                System.Diagnostics.Debug.WriteLine($"Database exists before init: {dbExisted}");

                var connectionString = new SQLiteConnectionString(dbPath,
                    storeDateTimeAsTicks: false,
                    openFlags: SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);

                _connection = new SQLiteAsyncConnection(connectionString);

                await _connection.CreateTableAsync<User>();

                System.Diagnostics.Debug.WriteLine($"Database initialized successfully at: {dbPath}");

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization failed: {ex.Message}");
                _connection = null;
                throw new InvalidOperationException("Failed to initialize database", ex);
            }
            finally
            {
                _semaphore.Release();
            }
        }

      
        /// <summary>
        /// Gets the SQLite database connection, initializing it if necessary.
        /// This method is thread-safe and ensures the database is properly initialized.
        /// </summary>
        /// <returns>The SQLite async connection instance</returns>
        /// <exception cref="InvalidOperationException">Thrown when database initialization fails</exception>
        public static async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            // Always validate connection before returning
            if (_connection == null || !await ValidateConnectionAsync())
            {
                System.Diagnostics.Debug.WriteLine("Connection invalid or null, reinitializing...");
                await InitializeAsync();
            }

            if (_connection == null)
            {
                throw new InvalidOperationException("Failed to establish database connection");
            }

            return _connection;
        }

        /// <summary>
        /// Closes the database connection and releases resources.
        /// Should be called during app shutdown.
        /// </summary>
        public static async Task DisposeAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                if (_connection != null)
                {
                    string dbPath = GetDatabasePath();
                    bool fileExistsBeforeClose = File.Exists(dbPath);

                    System.Diagnostics.Debug.WriteLine($"Disposing database connection. File exists before: {fileExistsBeforeClose}");

                    await _connection.CloseAsync();
                    _connection = null;

                    bool fileExistsAfterClose = File.Exists(dbPath);
                    System.Diagnostics.Debug.WriteLine($"Database disposed. File exists after: {fileExistsAfterClose}");

                    // Verify database file still exists after disposal
                    if (fileExistsBeforeClose && !fileExistsAfterClose)
                    {
                        System.Diagnostics.Debug.WriteLine("WARNING: Database file disappeared after connection disposal!");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in DisposeAsync: {ex.Message}");
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// Gets database information for diagnostic purposes
        /// </summary>
        public static async Task<string> GetDatabaseInfoAsync()
        {
            try
            {
                string dbPath = GetDatabasePath();
                bool exists = File.Exists(dbPath);
                long size = exists ? new FileInfo(dbPath).Length : 0;

                var connection = await GetConnectionAsync();
                int userCount = await connection.Table<User>().CountAsync();

                return $"Path: {dbPath}, Exists: {exists}, Size: {size} bytes, Users: {userCount}";
            }
            catch (Exception ex)
            {
                return $"Error getting database info: {ex.Message}";
            }
        }

        /// <summary>
        /// Gets database information for diagnostic purposes
        /// </summary>
        public static async Task<string> DeleteDatabase()
        {
            try
            {
                string dbPath = GetDatabasePath();
                bool exists = File.Exists(dbPath);

                if (exists)
                {
                    File.Delete(dbPath);
                    return $"Database Deleted";

                }

                return $"No File found for the Database";
            }
            catch (Exception ex)
            {
                return $"Error getting database info: {ex.Message}";
            }
        }
    }
}
