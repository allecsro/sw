using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase.Auth;
using Firebase.Extensions;

namespace StealAKendama.Firebase
{
    /// <summary>
    /// Manages user authentication with Firebase Auth
    /// </summary>
    public class AuthManager : MonoBehaviour
    {
        public static AuthManager Instance { get; private set; }

        public FirebaseAuth Auth { get; private set; }
        public FirebaseUser CurrentUser => Auth?.CurrentUser;
        public bool IsSignedIn => CurrentUser != null;
        public string UserId => CurrentUser?.UserId;

        public event Action<FirebaseUser> OnUserSignedIn;
        public event Action OnUserSignedOut;
        public event Action<string> OnAuthError;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (FirebaseManager.Instance.IsInitialized)
            {
                InitializeAuth();
            }
            else
            {
                FirebaseManager.Instance.OnFirebaseInitialized += InitializeAuth;
            }
        }

        private void InitializeAuth()
        {
            Auth = FirebaseAuth.DefaultInstance;
            Auth.StateChanged += OnAuthStateChanged;
            OnAuthStateChanged(this, null);
        }

        private void OnAuthStateChanged(object sender, EventArgs e)
        {
            if (Auth.CurrentUser != null && Auth.CurrentUser != CurrentUser)
            {
                Debug.Log($"User signed in: {Auth.CurrentUser.UserId}");
                OnUserSignedIn?.Invoke(Auth.CurrentUser);
            }
            else if (Auth.CurrentUser == null && CurrentUser != null)
            {
                Debug.Log("User signed out");
                OnUserSignedOut?.Invoke();
            }
        }

        /// <summary>
        /// Register new user with email and password
        /// </summary>
        public Task<FirebaseUser> RegisterAsync(string email, string password)
        {
            var tcs = new TaskCompletionSource<FirebaseUser>();

            Auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    OnAuthError?.Invoke("Registration cancelled");
                    tcs.SetCanceled();
                    return;
                }

                if (task.IsFaulted)
                {
                    var error = GetAuthErrorMessage(task.Exception);
                    OnAuthError?.Invoke(error);
                    tcs.SetException(task.Exception);
                    return;
                }

                var user = task.Result.User;
                Debug.Log($"User registered successfully: {user.UserId}");

                // Initialize user data in database
                DatabaseManager.Instance.InitializeNewUser(user.UserId, email);

                tcs.SetResult(user);
            });

            return tcs.Task;
        }

        /// <summary>
        /// Sign in existing user with email and password
        /// </summary>
        public Task<FirebaseUser> SignInAsync(string email, string password)
        {
            var tcs = new TaskCompletionSource<FirebaseUser>();

            Auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    OnAuthError?.Invoke("Sign in cancelled");
                    tcs.SetCanceled();
                    return;
                }

                if (task.IsFaulted)
                {
                    var error = GetAuthErrorMessage(task.Exception);
                    OnAuthError?.Invoke(error);
                    tcs.SetException(task.Exception);
                    return;
                }

                var user = task.Result.User;
                Debug.Log($"User signed in successfully: {user.UserId}");

                // Update last login timestamp
                DatabaseManager.Instance.UpdateLastLogin(user.UserId);

                tcs.SetResult(user);
            });

            return tcs.Task;
        }

        /// <summary>
        /// Sign out current user
        /// </summary>
        public void SignOut()
        {
            if (Auth != null && CurrentUser != null)
            {
                Auth.SignOut();
                Debug.Log("User signed out");
            }
        }

        /// <summary>
        /// Send password reset email
        /// </summary>
        public Task SendPasswordResetEmailAsync(string email)
        {
            var tcs = new TaskCompletionSource<bool>();

            Auth.SendPasswordResetEmailAsync(email).ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    OnAuthError?.Invoke("Password reset cancelled");
                    tcs.SetCanceled();
                    return;
                }

                if (task.IsFaulted)
                {
                    var error = GetAuthErrorMessage(task.Exception);
                    OnAuthError?.Invoke(error);
                    tcs.SetException(task.Exception);
                    return;
                }

                Debug.Log($"Password reset email sent to {email}");
                tcs.SetResult(true);
            });

            return tcs.Task;
        }

        private string GetAuthErrorMessage(AggregateException exception)
        {
            if (exception == null) return "Unknown error";

            var firebaseEx = exception.GetBaseException() as FirebaseException;
            if (firebaseEx != null)
            {
                var errorCode = (AuthError)firebaseEx.ErrorCode;
                return errorCode switch
                {
                    AuthError.EmailAlreadyInUse => "Email is already in use",
                    AuthError.InvalidEmail => "Invalid email address",
                    AuthError.WeakPassword => "Password is too weak",
                    AuthError.WrongPassword => "Incorrect password",
                    AuthError.UserNotFound => "User not found",
                    AuthError.UserDisabled => "User account has been disabled",
                    AuthError.TooManyRequests => "Too many requests. Please try again later",
                    _ => $"Authentication error: {errorCode}"
                };
            }

            return exception.Message;
        }

        private void OnDestroy()
        {
            if (Auth != null)
            {
                Auth.StateChanged -= OnAuthStateChanged;
            }
        }
    }
}
