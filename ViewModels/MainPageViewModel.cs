using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using SQLiteApp.Data;
using SQLiteApp.Models;
using SQLiteApp.Services;

namespace SQLiteApp.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private readonly IUserRepository _userRepository;
        private string _statusMessage = "";

        public MainPageViewModel()
        {
            _userRepository = new UserRepository();
            Users = new ObservableCollection<User>();

            CreateUserCommand = new Command(async () => await CreateUserAsync());
            DisplayAllUsersCommand = new Command(async () => await DisplayAllUsersAsync());
            DeleteDatabaseCommand = new Command(async () => await DeleteDatabaseAsync());
            GetDatabaseInfoCommand = new Command(async () => await GetDatabaseInfoAsync());
        }

        public ObservableCollection<User> Users { get; }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand CreateUserCommand { get; }
        public ICommand DisplayAllUsersCommand { get; }
        public ICommand DeleteDatabaseCommand { get; }
        public ICommand GetDatabaseInfoCommand { get; }

        private async Task CreateUserAsync()
        {
            try
            {
                var user = new User
                {
                    UserId = Guid.NewGuid().ToString(),
                    Email = $"user{DateTime.Now.Ticks}@test.com",
                    PasswordHash = "test_hash"
                };

                await _userRepository.CreateUserAsync(user);
                StatusMessage = $"User created: {user.Email}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error creating user: {ex.Message}";
            }
        }

        private async Task DisplayAllUsersAsync()
        {
            try
            {
                Users.Clear();
                var connection = await SQLiteDatabaseHelper.GetConnectionAsync();
                var allUsers = await connection.Table<User>().ToListAsync();

                foreach (var user in allUsers)
                {
                    Users.Add(user);
                }

                StatusMessage = $"Found {Users.Count} users";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error displaying users: {ex.Message}";
            }
        }

        private async Task DeleteDatabaseAsync()
        {
            try
            {
                await SQLiteDatabaseHelper.DisposeAsync();                             

                Users.Clear();
                StatusMessage = await SQLiteDatabaseHelper.DeleteDatabase();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting database: {ex.Message}";
            }
        }

        private async Task GetDatabaseInfoAsync()
        {
            try
            {
                var dbInfo = await SQLiteDatabaseHelper.GetDatabaseInfoAsync();
                StatusMessage = $"DB Info: {dbInfo}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error getting database info: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}