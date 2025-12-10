using UnityEngine;
using System.Collections.Generic;


public class PayoutManager : MonoBehaviour
{
    [SerializeField]
    private List<PayoutRuleSO> payoutRules;

    [SerializeField]
    private EventHub hub;

    private PayoutEvaluator evaluator;

    private void Awake()
    {
        evaluator = new PayoutEvaluator(payoutRules);
    }

    public void Init(EventHub eventHub)
    {
        hub = eventHub;
        Debug.Log("PayoutManager initialized with EventHub.");
        Debug.Log("PayoutManager subscribing to OnSpinComplete event.");
        hub.OnSpinComplete.Subscribe(HandleOnSpinComplete);
    }

    private void OnDisable()
    {
        hub.OnSpinComplete.Unsubscribe(HandleOnSpinComplete);
    }

    private void HandleOnSpinComplete(SpinResult spin)
    {
        var result = evaluator.Evaluate(spin);
        hub.OnPayout.Publish(result);
        Debug.Log($"Payout evaluated. Total Payout: {result.totalPayout}");
    }
}
