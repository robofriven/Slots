using UnityEngine;
using UnityEngine.UI;

public class SymbolPreviewButton : MonoBehaviour
{
    private int index;
    private int reelId;
    private ReelManager reelManager;

    public void Init(ReelManager manager, int reelId, int index)
    {
        this.reelManager = manager;
        this.reelId = reelId;
        this.index = index;
    }

    public void OnClick()
    {
        reelManager.OnSymbolClicked(reelId, index);
    }
}
