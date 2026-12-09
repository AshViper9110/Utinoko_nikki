using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class PlaylistItemButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Image background;
    [SerializeField] private Color normalColor = new Color(1, 1, 1, 0.05f);
    [SerializeField] private Color selectedColor = new Color(1, 0, 0, 0.35f);

    public void Setup(string title, UnityAction onClick)
    {
        titleText.text = title;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(onClick);
    }

    public void SetSelected(bool selected)
    {
        background.color = selected ? selectedColor : normalColor;
    }
}