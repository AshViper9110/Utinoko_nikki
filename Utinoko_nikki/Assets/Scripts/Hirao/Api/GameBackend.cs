using System;
using AquaGarden.Data;
using UnityEngine;

namespace AquaGarden.Api
{
    /// <summary>
    /// サーバー連携の窓口。ゲーム側はこのインターフェースだけを呼ぶ。
    /// 既定は通信しない OfflineGameBackend。サーバー連携を有効にすると
    /// CoreSystemBootstrap が HttpGameBackend に差し替える。
    /// </summary>
    public interface IGameBackend
    {
        /// <summary>新しいペットを育て始めたことを通知する（user_pets 登録に相当）。</summary>
        void RegisterPet(PetInstanceData pet, int animalsId, Action<bool> onComplete = null);

        /// <summary>ペットが里親に引き取られたことを通知する。</summary>
        void ReportAdoption(AdoptionRecord record, Action<bool> onComplete = null);
    }

    /// <summary>通信を行わないダミー実装。常に成功を返す。</summary>
    public sealed class OfflineGameBackend : IGameBackend
    {
        /// <summary>ログを出すだけで、成功を返す。</summary>
        public void RegisterPet(PetInstanceData pet, int animalsId, Action<bool> onComplete = null)
        {
            if (Debug.isDebugBuild)
                Debug.Log("[Backend] Offline: RegisterPet skipped (no server). nickname=" +
                    (pet != null ? pet.petName : "null") + " animalsId=" + animalsId);
            onComplete?.Invoke(true);
        }

        /// <summary>ログを出すだけで、成功を返す。</summary>
        public void ReportAdoption(AdoptionRecord record, Action<bool> onComplete = null)
        {
            if (Debug.isDebugBuild)
                Debug.Log("[Backend] Offline: ReportAdoption skipped (no server). name=" +
                    (record != null ? record.petName : "null"));
            onComplete?.Invoke(true);
        }
    }

    /// <summary>
    /// 現在使うサーバー連携の実装を保持する。
    /// 使い方:
    /// <code>
    /// GameBackend.Current.RegisterPet(pet, animalsId, ok => { });
    /// GameBackend.Current.ReportAdoption(record);
    /// </code>
    /// サーバー連携を有効にするには、CoreSystemBootstrap の Inspector で Use Server Backend を ON にし、
    /// シーンに GameApiClient を置く（仮ユーザーIDは TestIdentity を使うためデバッグビルドのみ）。
    /// </summary>
    public static class GameBackend
    {
        /// <summary>使用中の実装。差し替えると通信先が切り替わる。</summary>
        public static IGameBackend Current { get; set; } = new OfflineGameBackend();
    }

    /// <summary>
    /// Laravel API (user-pets) と通信する実装。
    /// 育成状態そのものは端末のセーブが正で、サーバーには「飼い始めた／里親に出した」だけを送る。
    /// ログインは未実装のため、elder_user_id は仮ID(固定値)を使う。
    /// </summary>
    public sealed class HttpGameBackend : IGameBackend
    {
        /// <summary>user-pets API のパス。</summary>
        private const string UserPetsPath = "user-pets";

        /// <summary>通信に使うクライアント。</summary>
        private readonly GameApiClient client;
        /// <summary>仮の利用者ID。</summary>
        private readonly int elderUserId;

        /// <summary>通信クライアントと仮の利用者IDを受け取る。</summary>
        public HttpGameBackend(GameApiClient client, int provisionalElderUserId)
        {
            this.client = client;
            elderUserId = provisionalElderUserId;
        }

        /// <summary>登録時に送る JSON。フィールド名はサーバーに合わせている。</summary>
        [Serializable]
        private sealed class UserPetRequest
        {
            public int elder_user_id;
            public int animals_id;
            public string nickname;
        }

        /// <summary>登録の応答。サーバー側のペットIDを受け取る。</summary>
        [Serializable]
        private sealed class UserPetResponse
        {
            public int id;
        }

        /// <summary>ペットをサーバーに登録し、返ったIDを pet.serverPetId に保存する。</summary>
        public void RegisterPet(PetInstanceData pet, int animalsId, Action<bool> onComplete = null)
        {
            // animals_id が未設定なら送らない
            if (pet == null || animalsId <= 0)
            {
                Debug.LogWarning("HttpGameBackend: PetDefinition.ServerAnimalId is not set; skipped server registration.");
                onComplete?.Invoke(false);
                return;
            }

            string body = JsonUtility.ToJson(new UserPetRequest
            {
                elder_user_id = elderUserId,
                animals_id = animalsId,
                nickname = pet.petName
            });

            client.Post(UserPetsPath, body, (ok, response, status) =>
            {
                if (ok)
                {
                    UserPetResponse parsed = JsonUtility.FromJson<UserPetResponse>(response);
                    if (parsed != null) pet.serverPetId = parsed.id;
                }
                onComplete?.Invoke(ok);
            });
        }

        /// <summary>里親に出したペットをサーバーから削除する。</summary>
        public void ReportAdoption(AdoptionRecord record, Action<bool> onComplete = null)
        {
            // サーバーに登録されていないペットは何もしない
            if (record == null || record.serverPetId <= 0)
            {
                onComplete?.Invoke(true);
                return;
            }

            client.Delete(UserPetsPath + "/" + record.serverPetId,
                (ok, response, status) => onComplete?.Invoke(ok));
        }
    }
}
