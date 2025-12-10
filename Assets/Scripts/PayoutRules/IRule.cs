

public interface IRule
{
    bool Evaluate(SpinResult spin, out RuleMatchContext context);
    float GetProbabilityEstimate();
    
}