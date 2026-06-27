using System;
using System.Collections.Generic;
using Firebase;
using Firebase.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckPersist : MonoBehaviour
{
  // Firebase Authentication instance.
  protected Firebase.Auth.FirebaseAuth auth;
  public DependencyStatus dependencyStatus;
  public GameObject waitPanel;

  // Firebase User keyed by Firebase Auth.
  protected Dictionary<string, Firebase.Auth.FirebaseUser> userByAuth =
    new Dictionary<string, Firebase.Auth.FirebaseUser>();

  // Flag to check if fetch token is in flight.
  private bool fetchingToken = false;

  private async void Awake()
    {
        await FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            dependencyStatus = task.Result;

            if (dependencyStatus == DependencyStatus.Available)
            {
                InitializeFirebase();
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
            }

        });
    }

  // Handle initialization of the necessary firebase modules:
  public void InitializeFirebase()
  {
    Debug.Log("Setting up Firebase Auth");
    auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
    auth.StateChanged += AuthStateChanged;
    auth.IdTokenChanged += IdTokenChanged;
    AuthStateChanged(this, null);
  }

  // Track state changes of the auth object.
  void AuthStateChanged(object sender, System.EventArgs eventArgs)
  {
    Firebase.Auth.FirebaseAuth senderAuth = sender as Firebase.Auth.FirebaseAuth;
    Firebase.Auth.FirebaseUser user = null;

    if (senderAuth != null) userByAuth.TryGetValue(senderAuth.App.Name, out user);
    if (senderAuth == auth && senderAuth.CurrentUser != user)
    {
      bool signedIn = user != senderAuth.CurrentUser && senderAuth.CurrentUser != null;
      if (!signedIn && user != null)
      {
        Debug.Log("Signed out " + user.UserId);
        waitPanel.SetActive(false);
        // SceneManager.LoadScene("SignInScene");
      }
      user = senderAuth.CurrentUser;
      userByAuth[senderAuth.App.Name] = user;
      if (signedIn)
      {
        // Debug.Log("Signed in " + user.DisplayName);
        // DisplayDetailedUserInfo(user, 1);
        SceneManager.LoadScene("StartScene");
      }
    }
  }

  // Track ID token changes.
  void IdTokenChanged(object sender, System.EventArgs eventArgs)
  {
    Firebase.Auth.FirebaseAuth senderAuth = sender as Firebase.Auth.FirebaseAuth;
    if (senderAuth == auth && senderAuth.CurrentUser != null && !fetchingToken)
    {
      senderAuth.CurrentUser.TokenAsync(false).ContinueWithOnMainThread(
        task => Debug.Log(String.Format("Token[0:8] = {0}", task.Result.Substring(0, 8))));
    }
  }

  // Clean up auth state and auth.
  void OnDestroy()
  {
    auth.StateChanged -= AuthStateChanged;
    auth = null;
  }


}