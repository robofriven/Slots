using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Logger;

public class UI : MonoBehaviour
{
    public GameController gameController;
    public Image[] symbolImages;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI scoreText;

    private EventHub eventHub;

    public void Init(EventHub eventHub)
    {
        this.eventHub = eventHub;

        if (eventHub == null)
        {
            Debug.LogError("EventHub is null in UI Init.");
            throw new System.ArgumentNullException("eventHub");
        }
        
        //eventHub.OnSpinStart.Subscribe(HandleSpinButton);
        //eventHub.OnPayout.Subscribe(HandleCurrencyChange);
    }

    public void HandleSpinButton()
    {
        Debug.Log("Spin button pressed");
        eventHub.OnSpinButton.Publish();
    }
    

    public void HandleCurrencyChange(int coins, int score)
    {
//        Debug.Log("Updating UI Currency: Coins = " + coins + ", Score = " + score);
        if (coinText != null)
        {
            coinText.text = coins.ToString();
        }
        else
        {
            Debug.LogError("coinText is null. Make sure it is assigned in the Inspector.");
        }

        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        else
        {
            Debug.LogError("scoreText is null. Make sure it is assigned in the Inspector.");
        }
    }
}