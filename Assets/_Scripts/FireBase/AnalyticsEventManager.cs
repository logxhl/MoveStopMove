using System.Collections.Generic;
using UnityEngine;
using Firebase.Analytics;
// using AppsFlyerSDK;
public class AnalyticsEventManager : MonoBehaviour {
    public static void LogStartGame(int level) {
        // ----- Firebase -----
        if (FirebaseInit.app != null) {
            FirebaseAnalytics.LogEvent(
                "start_game",
                new Parameter("level", level)
            );
            Debug.Log($"[Firebase] Sent event: start_game, level={level}");
        }
        else {
            Debug.LogWarning("[Firebase] App chưa init, không thể gửi event start_game");
        }

        // ----- AppsFlyer -----
        var eventValues = new Dictionary<string, string>
        {
            { "level", level.ToString() }
        };
        // AppsFlyer.sendEvent("start_game", eventValues);
        Debug.Log($"[AppsFlyer] Sent event: start_game, level={level}");
    }
}
