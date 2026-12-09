using System;
using AquaGarden.Data;
using UnityEngine;

namespace AquaGarden.Api
{
    /// <summary>
    /// Laravel API (user-pets) と通信する実装。
    /// 育成状態そのものは端末のセーブが正で、サーバーには「飼い始めた／里親に出した」だけを送る。
    /// ログインは未実装のため、elder_user_id は仮ID(固定値)を使う。
    /// </summary>
    public sealed class HttpGameBackend : IGameBackend
    {
        private const string UserPetsPath = "user-pets";

        private readonly GameApiClient client;
        private readonly int elderUserId;

        public HttpGameBackend(GameApiClient client, int provisionalElderUserId)
        {
            this.client = client;
            elderUserId = provisionalElderUserId;
        }

        [Serializable]
        private sealed class UserPetRequest
        {
            public int elder_user_id;
            public int animals_id;
            public string nickname;
        }

        [Serializable]
        private sealed class UserPetResponse
        {
            public int id;
        }

        public void RegisterPet(PetInstanceData pet, int animalsId, Action<bool> onComplete = null)
        {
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
