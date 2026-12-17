using UnityEngine;

namespace AquaGarden.Systems
{
    /// <summary>
    /// ログイン実装までの間、テスト用のユーザーIDなどをまとめて持つ。
    /// サーバーのシード(ElderUserSeeder / FamilyUserSeeder)に合わせた値が初期値。
    /// ログイン実装後は、この値をログイン結果で上書きするか、このオブジェクトを削除する。
    /// </summary>
    public sealed class TestIdentity : MonoBehaviour
    {
        [Header("高齢者ユーザー (elder_users)")]
        [SerializeField, Min(1)] private int elderUserId = 1;
        [SerializeField] private string elderName = "山田太郎";
        [SerializeField] private string elderFirebaseUid = "firebase_test_uid_001";

        [Header("家族ユーザー (family_users)")]
        [SerializeField, Min(1)] private int familyUserId = 1;

        [Header("セーブ (デバッグ/エディタ専用)")]
        [Tooltip("ON: 既存のセーブを読み込まず、ペット選択から始める。OFF: セーブの続きから始める。")]
        [SerializeField] private bool startFromNewGame = true;
        [Tooltip("OFF: セーブ書き込みを止める（既存のセーブを壊さずにテストしたいとき）。")]
        [SerializeField] private bool allowSaving = true;

        public int ElderUserId => Mathf.Max(1, elderUserId);
        public string ElderName => elderName;
        public string ElderFirebaseUid => elderFirebaseUid;
        public int FamilyUserId => Mathf.Max(1, familyUserId);

        private void Awake()
        {
            // エディタ以外（ビルド）ではテスト用IDを使わない
            if (!Application.isEditor)
                Destroy(gameObject);
        }

        /// <summary>起動時にセーブを読み込むか。TestIdentity が無い／エディタ以外なら常に true。</summary>
        public static bool ShouldLoadSave()
        {
            if (!Application.isEditor) return true;
            TestIdentity identity = FindFirstObjectByType<TestIdentity>();
            return identity == null || !identity.startFromNewGame;
        }

        /// <summary>セーブを書き込んでよいか。</summary>
        public static bool IsSavingAllowed()
        {
            if (!Application.isEditor) return true;
            TestIdentity identity = FindFirstObjectByType<TestIdentity>();
            return identity == null || identity.allowSaving;
        }

        /// <summary>セーブファイルを削除する（インスペクタの右上メニューから実行）。</summary>
        [ContextMenu("Delete save file")]
        private void DeleteSaveFile()
        {
            string path = System.IO.Path.Combine(Application.persistentDataPath, "aquagarden_save.json");
            foreach (string p in new[] { path, path + ".bak", path + ".tmp" })
            {
                if (System.IO.File.Exists(p))
                {
                    System.IO.File.Delete(p);
                    Debug.Log("[TestIdentity] Deleted: " + p, this);
                }
            }
        }

        /// <summary>
        /// テスト用の高齢者IDを返す。エディタ以外ではログイン済みユーザーのID、エディタでTestIdentityが無い場合は 0（=ID未確定）。
        /// </summary>
        public static int ResolveElderUserId()
        {
            if (UserSession.IsElder && UserSession.UserId > 0)
                return UserSession.UserId;

            if (!Application.isEditor)
                return 0;

            TestIdentity identity = FindFirstObjectByType<TestIdentity>();
            return identity != null ? identity.ElderUserId : 0;
        }
    }
}
