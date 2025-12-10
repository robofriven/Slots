using UnityEngine;
using static Logger;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    [SerializeField] private UI ui;
    [SerializeField] private ReelManager reelManager;
    [SerializeField] private PayoutManager payoutManager;
    public int initialCoins = 20;
    public int initialScore = 0;
    public int spinCost = 1;
    public SymbolLibrary symbolLibrary;
    public ScoringModel scoringModel;
    public SpinResult spinResults;
    public CurrencyManager currencyManager { get; private set; }

    // Factrories
    public SymbolFactory symbolFactory { get; private set; }
    public ReelFactory reelFactory { get; private set; }

    // Utilities
    public static RandomGenerator RNG { get; private set; }

    //Event System
    private EventHub eventHub = new EventHub();
    void Awake()
    {
        int seed = (int)System.DateTime.Now.Ticks;
        RNG = new RandomGenerator(seed);
        Debug.Log("RNG initialized with seed: " + seed);
    }
    void Start()
    {

        Debug.Log("Subscribing to EventHub events");
        eventHub.OnSpinButton.Subscribe(HandleSpinButton);
        Debug.Log("Starting Slot Machine Game");
        
        //Initialize Systems
        symbolFactory = new SymbolFactory(symbolLibrary);
        symbolLibrary.Init();
        //Initialize Managers
        reelManager.Init(symbolFactory, eventHub);
        ui.Init(eventHub);
        payoutManager.Init(eventHub);

    }


    public void HandleSpinButton()
    {
        // Debug.Log("Holy shit we be spinnin' boys!!!");
        if (CanSpin())
        {
            eventHub.OnSpinStart.Publish();
        }
        return;
    }
    
    public bool CanSpin()
    {
        return true;
    }
}