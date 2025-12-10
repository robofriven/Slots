using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ReelPreviewUI : MonoBehaviour
{
    [SerializeField] private ReelManager reelManager;
    [SerializeField] private GameObject symbolPrefab;      // Image prefab for symbols
    [SerializeField] private Vector2 reelPanelSizePercent = new Vector2(0.33f, 1f);

    private Texture2D texture;

    private RectTransform parentRect;

    void Awake()
    {
        parentRect = GetComponent<RectTransform>();
    }

    public void SetReels(List<ReelModel> reels)
    {
        Clear();

        for (int i = 0; i < reels.Count; i++)
        {
            CreateReelPanel(reels[i], i);
        }
    }

    void CreateReelPanel(ReelModel reel, int index)
    {
        var panel = new GameObject("ReelPanel", typeof(RectTransform)).GetComponent<RectTransform>();
        panel.SetParent(parentRect);
        var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
    
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.spacing = 4f;

    
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        layout.childControlWidth = true;
        layout.childControlHeight = true;

        for (int i = 0; i < reel.Count; i++)
        {
            var symbol = reel.Symbols[i];
            CreateSymbolButton(panel, reel, symbol);
        }
        {
            Sprite sprite = Sprite.Create(symbol.Texture, new Rect(0, 0, symbol.Texture.width, symbol.Texture.height), new Vector2(0.5f, 0.5f));
            GameObject img = Instantiate(symbolPrefab, panel);
            SymbolPreviewButton button = img.GetComponent<SymbolPreviewButton>();

            img.GetComponent<Image>().sprite = sprite;
            button.Init(reelManager, reel.id, i);
        }
    }

    void Clear()
    {
        foreach (Transform child in parentRect)
            Destroy(child.gameObject);
    }
}
