using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// YuseiMagic SDF を高解像度で作り直す。GUIDとマテリアルは維持するのでシーンの参照は切れない。
/// </summary>
public static class RebuildYuseiMagicFont
{
    const string Dir = "Assets/TextMesh Pro/Resources/Fonts & Materials/";

    [MenuItem("Tools/YuseiMagicフォントを高画質化")]
    static void Rebuild()
    {
        var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Dir + "YuseiMagic-Regular SDF.asset");
        var font = AssetDatabase.LoadAssetAtPath<Font>(Dir + "YuseiMagic-Regular.ttf");
        // Dynamic + 複数アトラス: 使う文字だけを大きいサイズで焼く
        var fresh = TMP_FontAsset.CreateFontAsset(font, 64, 7, GlyphRenderMode.SDFAA, 2048, 2048,
            AtlasPopulationMode.Dynamic, true);

        string name = asset.name;
        Material material = asset.material;
        Texture2D[] oldTextures = asset.atlasTextures;
        Texture2D texture = fresh.atlasTextures[0];

        EditorUtility.CopySerialized(fresh, asset);
        asset.name = name;
        asset.material = material;

        foreach (Texture2D old in oldTextures)
            if (old != null) Object.DestroyImmediate(old, true);
        texture.name = name + " Atlas";
        AssetDatabase.AddObjectToAsset(texture, asset);

        material.SetTexture(ShaderUtilities.ID_MainTex, texture);
        material.SetFloat(ShaderUtilities.ID_TextureWidth, 2048);
        material.SetFloat(ShaderUtilities.ID_TextureHeight, 2048);
        material.SetFloat(ShaderUtilities.ID_GradientScale, 8); // padding + 1

        var so = new SerializedObject(asset);
        so.FindProperty("m_SourceFontFileGUID").stringValue =
            AssetDatabase.AssetPathToGUID(Dir + "YuseiMagic-Regular.ttf");
        so.ApplyModifiedPropertiesWithoutUndo();

        asset.ReadFontAssetDefinition();
        Object.DestroyImmediate(fresh.material);
        Object.DestroyImmediate(fresh);

        EditorUtility.SetDirty(material);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, asset);
        Debug.Log("YuseiMagic SDF を再生成しました。");
    }
}
