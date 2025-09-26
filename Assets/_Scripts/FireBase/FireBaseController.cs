using Firebase;
using Firebase.Extensions;
// using Firebase.Analytics;
// using Firebase.RemoteConfig;
using System;
using System.Collections;
using System.Collections.Generic;
// using Unity.VisualScripting;
using UnityEngine;

public class FireBaseController : MonoBehaviour {
    public static FireBaseController Intance;
    public FirebaseApp app;
    private bool isOk = false;
    // Start is called before the first frame update
    void Start() {
        Intance = this;
        Init();
    }

    private void Init() {
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available) {
                // Create and hold a reference to your FirebaseApp,
                // where app is a Firebase.FirebaseApp property of your application class.
                app = Firebase.FirebaseApp.DefaultInstance;
                // Debug.LogError(" Init done");

                // Set a flag here to indicate whether Firebase is ready to use by your app.
            }
            else {
                UnityEngine.Debug.LogError(System.String.Format(
                  "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                // Firebase Unity SDK is not safe to use here.
                Debug.LogError(" Init fail");
            }
        });

        // FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
        //     FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        // });
    }

    // private void FetchValue()
    // {


    //     SetDefaultValue();
    //     TimeSpan time = new TimeSpan(0, 0, 10);
    //     FirebaseRemoteConfig.DefaultInstance.FetchAsync(time).ContinueWithOnMainThread(task =>
    //     {

    //         var info = FirebaseRemoteConfig.DefaultInstance.Info;
    //         if (info.LastFetchStatus == LastFetchStatus.Success)
    //         {
    //             FirebaseRemoteConfig.DefaultInstance.ActivateAsync();


    //         }
    //     });
    // }
    // private void SetDefaultValue()
    // {
    //     if (PlayerPrefs.GetInt("SetDefaultConfig", 0) == 0)
    //     {
    //         Dictionary<string, object> defaults = new Dictionary<string, object>();
    //         defaults.Add("active_churn", "0");
    //         defaults.Add("active_spam_ads", "0");
    //         FirebaseRemoteConfig.DefaultInstance.SetDefaultsAsync(defaults);
    //         PlayerPrefs.SetInt("SetDefaultConfig", 1);
    //     }
    // }





    // public float GetRemoteConfigValue(string key)
    // {
    //     // Retrieve the value of the key
    //     var value = FirebaseRemoteConfig.DefaultInstance.GetValue(key).LongValue;
    //     return value;
    //     Debug.Log($"Remote Config value for '{key}': {value}");
    // }
}
