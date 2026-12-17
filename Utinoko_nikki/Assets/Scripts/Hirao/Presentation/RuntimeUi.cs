using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquaGarden.Presentation
{
    /// <summary>コードからUGUIを組み立てる小さなヘルパー（シーンを編集せずに画面を出すため）。</summary>
    internal static class RuntimeUi
    {
        private static TMP_FontAsset font;

        public static TMP_FontAsset Font
        {
            get
            {
                if (font == null)
                    font = Resources.Load<TMP_FontAsset>("Fonts & Materials/YuseiMagic-Regular SDF");
                if (font == null)
                    font = TMP_Settings.defaultFontAsset;
                return font;
            }
        }

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Stretch(RectTransform rt, float pad = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        public static Image Panel(Transform parent, string name, Color color)
        {
            RectTransform rt = Rect(parent, name);
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static TextMeshProUGUI Text(
            Transform parent, string text, float size,
            Color color, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            RectTransform rt = Rect(parent, "Text");
            TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            return t;
        }

        public static LayoutElement Layout(GameObject go, float preferredHeight = -1f, float flexibleHeight = -1f)
        {
            LayoutElement le = go.GetComponent<LayoutElement>();
            if (le == null) le = go.AddComponent<LayoutElement>();
            if (preferredHeight >= 0f) le.preferredHeight = preferredHeight;
            if (flexibleHeight >= 0f) le.flexibleHeight = flexibleHeight;
            return le;
        }

        public static Button Button(
            Transform parent, string label, Color color, float height, Action onClick)
        {
            Image bg = Panel(parent, "Button_" + label, color);
            Button btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick?.Invoke());
            TextMeshProUGUI t = Text(bg.transform, label, 34f, Color.white);
            Stretch(t.rectTransform, 8f);
            Layout(bg.gameObject, height);
            return btn;
        }

        public static TMP_InputField InputField(
            Transform parent, string placeholder, int characterLimit, float height)
        {
            Image bg = Panel(parent, "NameInput", Color.white);
            Layout(bg.gameObject, height);

            RectTransform viewport = Rect(bg.transform, "Text Area");
            Stretch(viewport, 14f);
            viewport.gameObject.AddComponent<RectMask2D>();

            TextMeshProUGUI text = Text(viewport, string.Empty, 36f,
                new Color(0.1f, 0.1f, 0.1f), TextAlignmentOptions.MidlineLeft);
            Stretch(text.rectTransform);

            TextMeshProUGUI ph = Text(viewport, placeholder, 36f,
                new Color(0.5f, 0.5f, 0.5f), TextAlignmentOptions.MidlineLeft);
            Stretch(ph.rectTransform);

            TMP_InputField input = bg.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic = bg;
            input.textViewport = viewport;
            input.textComponent = text;
            input.placeholder = ph;
            input.fontAsset = Font;
            input.characterLimit = characterLimit;
            input.lineType = TMP_InputField.LineType.SingleLine;
            return input;
        }

        public static Image Icon(Transform parent, Sprite sprite)
        {
            RectTransform rt = Rect(parent, "Icon");
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.enabled = sprite != null;
            return img;
        }
    }
}
