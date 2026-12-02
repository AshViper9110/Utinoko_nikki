using System;
using AquaGarden.Data;
using UnityEngine;

namespace AquaGarden.Api
{
    /// <summary>
    /// サーバー連携の窓口。ゲーム側はこのインターフェースだけを呼ぶ。
    /// 現在は通信しない OfflineGameBackend が使われる。
    /// サーバー連携時は、GameApiClient を使う実装を作って
    /// GameBackend.Current に差し替えるだけでよい。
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
        public void RegisterPet(PetInstanceData pet, int animalsId, Action<bool> onComplete = null)
        {
            if (Debug.isDebugBuild)
                Debug.Log("[Backend] Offline: RegisterPet skipped (no server). nickname=" +
                    (pet != null ? pet.petName : "null") + " animalsId=" + animalsId);
            onComplete?.Invoke(true);
        }

        public void ReportAdoption(AdoptionRecord record, Action<bool> onComplete = null)
        {
            if (Debug.isDebugBuild)
                Debug.Log("[Backend] Offline: ReportAdoption skipped (no server). name=" +
                    (record != null ? record.petName : "null"));
            onComplete?.Invoke(true);
        }
    }

    public static class GameBackend
    {
        public static IGameBackend Current { get; set; } = new OfflineGameBackend();
    }
}
