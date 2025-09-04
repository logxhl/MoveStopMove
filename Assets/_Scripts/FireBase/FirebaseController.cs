using Firebase;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using System;
using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting;
using UnityEngine;

public class FirebaseController : MonoBehaviour
{
    public static FirebaseController Intance;
    public FirebaseApp app;
    private bool isOk = false;
    // Start is called before the first frame update
    void Start()
    {
        Intance = this;
        Init();
    }

    private void Init ()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available)
            {
                app = FirebaseApp.DefaultInstance;
                isOk = true;
                FetchValue();
                //Debug.LogError(  " Init done");
                
                //GlobalEventManager.Instance.OnLoadingStart();
            }
            else
            {
                Debug.LogError(  " Init fail");
            }
        });
    }

    private void FetchValue()
    {


        SetDefaultValue();
        TimeSpan time = new TimeSpan(0, 0, 10);
        FirebaseRemoteConfig.DefaultInstance.FetchAsync(time).ContinueWithOnMainThread(task =>
        {

            var info = FirebaseRemoteConfig.DefaultInstance.Info;
            if (info.LastFetchStatus == LastFetchStatus.Success)
            {
                FirebaseRemoteConfig.DefaultInstance.ActivateAsync();


            }
        });
    }
    private void SetDefaultValue()
    {
        if (PlayerPrefs.GetInt("SetDefaultConfig", 0) == 0)
        {
            Dictionary<string, object> defaults = new Dictionary<string, object>();
            defaults.Add("active_churn", "0");
            defaults.Add("active_spam_ads", "0");
            FirebaseRemoteConfig.DefaultInstance.SetDefaultsAsync(defaults);
            PlayerPrefs.SetInt("SetDefaultConfig", 1);
        }
    }





    public float GetRemoteConfigValue(string key)
    {
        // Retrieve the value of the key
        var value = FirebaseRemoteConfig.DefaultInstance.GetValue(key).LongValue;
        return value;
        Debug.Log($"Remote Config value for '{key}': {value}");
    }


}
