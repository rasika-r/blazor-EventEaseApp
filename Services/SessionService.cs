using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.JSInterop;

namespace EventEaseApp.Services
{
    public class SessionService
    {
        public class UserSession
        {
            public Guid SessionId { get; set; } = Guid.NewGuid();
            public string? UserName { get; set; }
            public string? Email { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public bool IsLoggedIn { get; set; } = false;
            public Dictionary<int, bool> Attendance { get; set; } = new(); // EventId -> Attended
        }

        // Event that fires when a new event is registered or attendance is updated
        public event Action? OnAttendanceChanged;
        public event Action? OnSessionChanged;

        private UserSession? _currentSession;
        private IJSRuntime? _jsRuntime;
        private const string SESSION_STORAGE_KEY = "eventease_session";

        public SessionService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task InitializeAsync()
        {
            if (_jsRuntime == null) return;
            try
            {
                var sessionJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", SESSION_STORAGE_KEY);
                if (!string.IsNullOrEmpty(sessionJson))
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    _currentSession = JsonSerializer.Deserialize<UserSession>(sessionJson, options);
                }
            }
            catch
            {
                // Fall back to new session if storage fails
                _currentSession = null;
            }
        }

        public UserSession? GetCurrentSession() => _currentSession;

        public bool IsUserLoggedIn() => _currentSession?.IsLoggedIn ?? false;

        public UserSession Login(string userName, string email)
        {
            // Try to restore existing session data for this email first
            UserSession? existingSession = null;
            try
            {
                // Check if there's a stored session for this email
                if (_jsRuntime != null)
                {
                    var sessionJson = _jsRuntime.InvokeAsync<string>("localStorage.getItem", SESSION_STORAGE_KEY).Result;
                    if (!string.IsNullOrEmpty(sessionJson))
                    {
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var storedSession = JsonSerializer.Deserialize<UserSession>(sessionJson, options);
                        // Only restore if it's the same user
                        if (storedSession?.Email == email)
                        {
                            existingSession = storedSession;
                        }
                    }
                }
            }
            catch
            {
                // If restoration fails, continue with fresh login
            }

            // Create or restore session
            if (existingSession != null)
            {
                // Restore existing session with same email and attendance
                _currentSession = existingSession;
                _currentSession.UserName = userName;
                _currentSession.IsLoggedIn = true;
            }
            else
            {
                // Create new session
                _currentSession = new UserSession 
                { 
                    UserName = userName, 
                    Email = email,
                    IsLoggedIn = true
                };
            }
            
            SaveSessionToStorage();
            OnSessionChanged?.Invoke();
            return _currentSession;
        }

        public void Logout()
        {
            _currentSession = null;
            ClearSessionFromStorage();
            OnSessionChanged?.Invoke();
        }

        public UserSession StartSession(string? userName = null)
        {
            _currentSession = new UserSession { UserName = userName };
            SaveSessionToStorage();
            return _currentSession;
        }

        public void MarkAttendance(int eventId, bool attended = true)
        {
            if (_currentSession == null) return;
            _currentSession.Attendance[eventId] = attended;
            SaveSessionToStorage();
            OnAttendanceChanged?.Invoke(); // Fire event to notify listeners
        }

        public bool? GetAttendance(int eventId)
        {
            if (_currentSession == null) return null;
            return _currentSession.Attendance.TryGetValue(eventId, out var attended) ? attended : (bool?)null;
        }

        private void SaveSessionToStorage()
        {
            if (_currentSession == null || _jsRuntime == null) return;
            try
            {
                var sessionJson = JsonSerializer.Serialize(_currentSession);
                _ = _jsRuntime.InvokeVoidAsync("localStorage.setItem", SESSION_STORAGE_KEY, sessionJson);
            }
            catch
            {
                // Silently fail if storage is unavailable
            }
        }

        private void ClearSessionFromStorage()
        {
            if (_jsRuntime == null) return;
            try
            {
                _ = _jsRuntime.InvokeVoidAsync("localStorage.removeItem", SESSION_STORAGE_KEY);
            }
            catch
            {
                // Silently fail if storage is unavailable
            }
        }
    }
}
