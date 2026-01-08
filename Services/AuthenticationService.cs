using JournalApp_One.Models;
using System.Security.Cryptography;
using System.Text;

namespace JournalApp_One.Services
{
    public class AuthenticationService
    {
        private User? _currentUser;
        private readonly UserService _userService;

        public event Action? OnAuthenticationStateChanged;

        public AuthenticationService(UserService userService)
        {
            _userService = userService;
        }

        public User? CurrentUser => _currentUser;

        public bool IsAuthenticated => _currentUser != null;

        public async Task<(bool Success, string Message)> LoginAsync(string username, string pin)
        {
            try
            {
                await _userService.InitializeAsync();

                if (string.IsNullOrWhiteSpace(username))
                {
                    return (false, "Username is required");
                }

                if (string.IsNullOrWhiteSpace(pin))
                {
                    return (false, "PIN is required");
                }

                if (pin.Length != 4 || !int.TryParse(pin, out _))
                {
                    return (false, "PIN must be a 4-digit number");
                }

                var users = await _userService.GetUsersAsync();
                var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

                if (user == null)
                {
                    return (false, "Invalid username or PIN");
                }

                var hashedPin = HashPin(pin);
                if (user.PinHash != hashedPin)
                {
                    return (false, "Invalid username or PIN");
                }

                _currentUser = user;
                OnAuthenticationStateChanged?.Invoke();

                return (true, $"Welcome back, {user.Username}!");
            }
            catch (Exception ex)
            {
                return (false, $"Login failed: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> RegisterAsync(string username, string pin, string confirmPin)
        {
            try
            {
                await _userService.InitializeAsync();

                if (string.IsNullOrWhiteSpace(username))
                {
                    return (false, "Username is required");
                }

                if (username.Length < 3)
                {
                    return (false, "Username must be at least 3 characters long");
                }

                if (string.IsNullOrWhiteSpace(pin))
                {
                    return (false, "PIN is required");
                }

                if (pin.Length != 4 || !int.TryParse(pin, out _))
                {
                    return (false, "PIN must be a 4-digit number");
                }

                if (string.IsNullOrWhiteSpace(confirmPin))
                {
                    return (false, "Please confirm your PIN");
                }

                if (pin != confirmPin)
                {
                    return (false, "PINs do not match");
                }

                var users = await _userService.GetUsersAsync();
                var existingUser = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

                if (existingUser != null)
                {
                    return (false, "Username already exists. Please choose a different username.");
                }

                var newUser = new User
                {
                    Username = username,
                    PinHash = HashPin(pin),
                    CreatedAt = DateTime.UtcNow
                };

                await _userService.SaveUserAsync(newUser);

                return (true, "Account created successfully! Redirecting to login...");
            }
            catch (Exception ex)
            {
                return (false, $"Registration failed: {ex.Message}");
            }
        }

        public void Logout()
        {
            _currentUser = null;
            OnAuthenticationStateChanged?.Invoke();
        }

        private string HashPin(string pin)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(pin);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}