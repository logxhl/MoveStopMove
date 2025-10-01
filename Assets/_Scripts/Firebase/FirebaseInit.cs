using UnityEngine;
using Firebase.Extensions;

public class FirebaseInit : MonoBehaviour {
    public static Firebase.FirebaseApp app;
    public void Init(System.Action onFirebaseReady = null) {
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available) {
                app = Firebase.FirebaseApp.DefaultInstance;
                Debug.LogWarning("[Firebase] Init thành công");

                onFirebaseReady?.Invoke();
            }
            else {
                Debug.LogError($"Could not resolve Firebase dependencies: {dependencyStatus}");
            }
        });
    }
}
