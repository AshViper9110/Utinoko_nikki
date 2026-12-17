using System;
using UnityEngine;
using AquaGarden.Api;

/// <summary>
/// Elder side: polls for pending family link requests and shows an approve/reject panel,
/// Created automatically for elder users.
/// </summary>
public class ElderLinkApproval : MonoBehaviour
{
    [Serializable] class Row { public int id; public int family_user_id; public string relationship; }
    [Serializable] class Rows { public Row[] items; }

    static ElderLinkApproval instance;
    GameApiClient api;
    Row pending;
    float nextPoll;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => Ensure();

    public static void Ensure()
    {
        if (instance != null || !UserSession.HasUser || !UserSession.IsElder) return;
        GameObject go = new GameObject("ElderLinkApproval");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<ElderLinkApproval>();
    }

    void Update()
    {
        if (!UserSession.IsElder) return;
        if (Time.unscaledTime < nextPoll) return;
        nextPoll = Time.unscaledTime + 5f;
        if (api == null) api = FindFirstObjectByType<GameApiClient>();
        if (api == null) return;
        api.Get("family-link?status=pending&elder_user_id=" + UserSession.UserId, (ok, body, s) =>
        {
            if (!ok) return;
            Rows rows = JsonUtility.FromJson<Rows>("{\"items\":" + body + "}");
            pending = (rows != null && rows.items != null && rows.items.Length > 0) ? rows.items[0] : null;
        });
    }

    void Decide(string action)
    {
        if (api == null || pending == null) return;
        string json = "{\"elder_user_id\":" + UserSession.UserId + "}";
        api.Post("family-link/" + pending.id + "/" + action, json, (ok, b, s) =>
        {
            if (ok) { pending = null; if (action == "approve") UserSession.SetLinkCode(""); }
        });
    }

    void OnGUI()
    {
        if (!UserSession.IsElder) return;
        float w = 360f;
        if (pending != null)
        {
            GUILayout.BeginArea(new Rect((Screen.width - w) / 2f, Screen.height * 0.3f, w, 160f), GUI.skin.box);
            GUILayout.Label("家族から連携の申請が届いています。\n許可しますか？");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("許可する", GUILayout.Height(40))) Decide("approve");
            if (GUILayout.Button("拒否する", GUILayout.Height(40))) Decide("reject");
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }
    }
}
