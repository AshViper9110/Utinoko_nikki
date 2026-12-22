using UnityEngine;

/// <summary>Registered user saved on the device (elder = game, family = dashboard).</summary>
public static class UserSession
{
    /// <summary>Key prefix of this running copy (test clients / cloned editors); "" normally.</summary>
    public static string ProfilePrefix => Pp.Prefix;

    static UserSession()
    {
        //"-reset": start this test client with no saved login
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-reset") >= 0) Logout();
    }

    /// <summary>PlayerPrefs with a per-project-copy key prefix, so a cloned editor (e.g. ParrelSync "_clone_N") keeps its own login.</summary>
    static class Pp
    {
        public static readonly string Prefix = MakePrefix();

        static string MakePrefix()
        {
            //standalone test clients: "-profile NAME" gives each running copy its own saved login
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == "-profile") return args[i + 1] + "_";
#if UNITY_EDITOR
            if (Application.dataPath.Contains("_clone_")) return "clone" + System.Math.Abs(Application.dataPath.GetHashCode()) + "_";
#endif
            return "";
        }

        public static bool HasKey(string k) => PlayerPrefs.HasKey(Prefix + k);
        public static int GetInt(string k, int d) => PlayerPrefs.GetInt(Prefix + k, d);
        public static string GetString(string k, string d) => PlayerPrefs.GetString(Prefix + k, d);
        public static void SetInt(string k, int v) => PlayerPrefs.SetInt(Prefix + k, v);
        public static void SetString(string k, string v) => PlayerPrefs.SetString(Prefix + k, v);
        public static void DeleteKey(string k) => PlayerPrefs.DeleteKey(Prefix + k);
        public static void Save() => PlayerPrefs.Save();
    }

    [System.Serializable] private class UserDto { public int id; public string name; public string link_code; }
    [System.Serializable] private class LinkDto { public int elder_user_id; public string elder_name; }

    public const string MenuScene = "MenuScene";
    public const string FamilyScene = "FamilyScene";
    public const string LoginScene = "Kimu Scene";

    public static bool HasUser => Pp.HasKey("user_id");
    public static int UserId => Pp.GetInt("user_id", 0);
    public static string UserType => Pp.GetString("user_type", "");
    public static bool IsElder => UserType == "elder";
    public static string LinkCode => Pp.GetString("link_code", "");
    public static int LinkedElderId => Pp.GetInt("linked_elder_id", 0);
    public static string LinkedElderName => Pp.GetString("linked_elder_name", "");

    /// <summary>Elder: registered. Family: registered and linked to an elder.</summary>
    public static bool IsReady => HasUser && (IsElder || LinkedElderId > 0);
    public static string NextScene => IsElder ? MenuScene : FamilyScene;

    /// <summary>Device-local ID sent as firebase_uid; created once and kept until Logout.</summary>
    public static string GetOrCreateUid()
    {
        string uid = Pp.GetString("device_uid", "");
        if (uid.Length == 0)
        {
            uid = System.Guid.NewGuid().ToString("N");
            Pp.SetString("device_uid", uid);
            Pp.Save();
        }
        return uid;
    }

    public static void Save(string userType, string responseBody)
    {
        UserDto dto = JsonUtility.FromJson<UserDto>(responseBody);
        if (dto == null || dto.id <= 0) return; // invalid response: do not create a half-registered user
        Pp.SetString("user_type", userType);
        Pp.SetInt("user_id", dto.id);
        Pp.SetString("user_name", dto?.name ?? "");
        Pp.SetString("link_code", dto?.link_code ?? "");
        Pp.Save();
    }

    public static void SetLinkCode(string code)
    {
        Pp.SetString("link_code", code ?? "");
        Pp.Save();
    }

    public static void SaveElderLink(string responseBody)
    {
        LinkDto dto = JsonUtility.FromJson<LinkDto>(responseBody);
        Pp.SetInt("linked_elder_id", dto != null ? dto.elder_user_id : 0);
        Pp.SetString("linked_elder_name", dto?.elder_name ?? "");
        Pp.Save();
    }

    /// <summary>Editor test only: fake a logged-in user (no server call).</summary>
    public static void StartTestSession(bool elder, int elderId)
    {
        Logout();
        Pp.SetString("user_type", elder ? "elder" : "family");
        Pp.SetInt("user_id", elder ? elderId : 1);
        Pp.SetString("user_name", "test");
        if (!elder)
        {
            Pp.SetInt("linked_elder_id", elderId);
            Pp.SetString("linked_elder_name", "test");
        }
        Pp.Save();
    }

    public static void Logout()
    {
        Pp.DeleteKey("user_id"); Pp.DeleteKey("user_type");
        Pp.DeleteKey("link_code"); Pp.DeleteKey("linked_elder_id");
        Pp.DeleteKey("linked_elder_name"); Pp.DeleteKey("user_name"); Pp.DeleteKey("device_uid");
        Pp.DeleteKey("DailyCare_CompletedDate"); Pp.DeleteKey("DailyCare_RewardItem"); Pp.DeleteKey("DailyCare_PendingRewards");
        Pp.Save();
    }
}
