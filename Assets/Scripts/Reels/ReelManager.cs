using UnityEngine;
using static Logger;
using System.Collections.Generic;

public class ReelManager : MonoBehaviour
{
    [SerializeField] public SymbolLibrary symbolLibrary;
    [SerializeField] public ReelPreviewUI reelPreview;
    [SerializeField] public ReelFactory reelFactory;
    [SerializeField] private int numberOfReels = 3;
    [SerializeField] private float reelOffset = 0.06f;
    [SerializeField] private List<ReelDie> reelDies;
    [SerializeField] private float spinSpeed = 500f;

    private List<ReelModel> reels;
    private List<ReelVisual> reelVisuals;
    private SpinResult spinResult;
    private RandomGenerator rng;
    private EventHub eventHub;
    private int reelsStopped;

    // =========================
    // PUBLIC ENTRY POINT
    // =========================

    public void Init(SymbolFactory symbolFactory, EventHub eventHub)
    {
        ValidateInputs(eventHub);
        WireEvents(eventHub);
        BuildFactories(symbolFactory);
        BuildReelModels();
        BuildReelVisuals();

        Log("ReelManager initialized with " + reels.Count + " reels.");
    }

    // =========================
    // INIT PHASES
    // =========================

    private void ValidateInputs(EventHub eventHub)
    {
        if (eventHub == null)
            throw new System.ArgumentNullException(nameof(eventHub));
    }

    private void WireEvents(EventHub hub)
    {
        this.eventHub = hub;
        this.eventHub.OnSpinStart.Subscribe(HandleSpinStart);
        this.eventHub.OnReelStop.Subscribe(HandleReelStopped);
    }

    private void BuildFactories(SymbolFactory symbolFactory)
    {
        reelFactory = new ReelFactory(symbolFactory, eventHub);
        Debug.Log($"Initializing ReelManager... with RNG {GameController.RNG}");
    }

    private void BuildReelModels()
    {
        ReelSpec reelSpec = new ReelSpec(new ReelStripLayout(), reelDies[0]);

        reels = new List<ReelModel>();

        for (int i = 0; i < numberOfReels; i++)
        {
            reelSpec.reelDie = reelDies[i];

            ReelModel reel = reelFactory.CreateReel(reelSpec);
            reel.id = i;
            reel.reelManager = this;

            reels.Add(reel);
        }
    }

    private void BuildReelVisuals()
    {
        reelVisuals = new List<ReelVisual>();

        for (int i = 0; i < reels.Count; i++)
        {
            GameObject reelGO = new GameObject("ReelVisual_" + i);
            reelGO.transform.SetParent(this.transform, false);
            reelGO.transform.localPosition = new Vector3(i * -reelOffset, 0f, 0f);

            ReelVisual reelVisual = reelGO.AddComponent<ReelVisual>();
            ReelSpinner spinner = reelGO.AddComponent<ReelSpinner>();

            spinner.Init(reels[i], eventHub);
            reels[i].reelSpinner = spinner;

            reelVisual.BuildReelVisuals(reels[i]);

            reelVisuals.Add(reelVisual);
        }
        
        reelPreview.SetReels(reels);
    }

    public void OnSymbolClicked(int reelId, int symbolIndex)
{
    ReelModel reel = reels[reelId];
    Symbol oldSymbol = reel.Symbols[symbolIndex];

    SymbolType[] values =
        (SymbolType[])System.Enum.GetValues(typeof(SymbolType));

    int currentEnumIndex =
        System.Array.IndexOf(values, oldSymbol.Type);

    int nextEnumIndex =
        (currentEnumIndex + 1) % values.Length;

    SymbolType nextType = values[nextEnumIndex];

    Symbol newSymbol =
        symbolFactory.CreateSymbol(nextType);

    reel.ReplaceSymbol(symbolIndex, newSymbol);

    reelVisuals[reelId].UpdateSymbol(symbolIndex, newSymbol);
}



    // =========================
    // SPIN FLOW
    // =========================

    public void HandleSpinStart()
    {
        Debug.Log("ReelManager received SpinStart event");
        SpinReels();
    }

    public void SpinReels()
    {
        foreach (var reel in reels)
            reel.Spin(spinSpeed);
    }

    public void HandleReelStopped()
    {
        Debug.Log("ReelManager received ReelStopped event");

        reelsStopped++;
        Debug.Log($"Reel has stopped. Total stopped: {reelsStopped}/{reels.Count}");

        if (reelsStopped >= reels.Count)
        {
            Debug.Log("All reels have stopped.");
            PublishSpinResults();
            reelsStopped = 0;
        }
    }

    private void PublishSpinResults()
    {
        SpinResult result = new SpinResult();

        for (int i = 0; i < reels.Count; i++)
        {
            ReelResult reelResult = reels[i].reelSpinner.reelResult;
            result.AddReelResult(reelResult.reelId, reelResult);
        }

        Debug.Log("Publishing OnSpinComplete event with results: " + result);
        eventHub.OnSpinComplete.Publish(result);
    }
}
