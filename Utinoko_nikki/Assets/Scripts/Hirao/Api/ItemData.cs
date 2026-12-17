using System;
using UnityEngine;

namespace AquaGarden.Api
{
    /// <summary>アイテム1件分のデータ。</summary>
    [Serializable]
    public class ItemData
    {
        /// <summary>アイテムID。</summary>
        public int id;
        /// <summary>アイテム名。</summary>
        public string name;
        /// <summary>アイテムの種類（サーバー側の番号）。</summary>
        public int type;
    }

    /// <summary>JsonUtility で配列を読むための入れ物。</summary>
    [Serializable]
    public class ItemListResponse
    {
        public ItemData[] items;
    }

    /// <summary>
    /// API が返すアイテムの JSON 配列を ItemData[] に変換する。
    /// 使い方: <c>ItemData[] items = ItemJsonParser.Parse(body);</c>
    /// </summary>
    public static class ItemJsonParser
    {
        /// <summary>JSON 配列の文字列を変換する。中身がなければ空配列。</summary>
        public static ItemData[] Parse(string json)
        {
            // JsonUtility は配列を直接読めないので、オブジェクトで包む
            string wrappedJson = "{\"items\":" + json + "}";

            ItemListResponse response =
                JsonUtility.FromJson<ItemListResponse>(wrappedJson);

            return response?.items ?? new ItemData[0];
        }
    }
}
