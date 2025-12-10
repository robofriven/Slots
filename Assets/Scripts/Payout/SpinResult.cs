using System.Collections.Generic;
using System.Linq;

public class SpinResult
{

    public List<ReelResult> reelResults {get; private set; }

    public int ReelCount => reelResults.Count;
    public SpinResult()
    {
        this.reelResults = new List<ReelResult>();
    }

    public void AddReelResult(int reelId, ReelResult reelResult)
    {
        reelResults.Add(reelResult);
    }

    public override string ToString()
    {
        string resultString = "";
        for (int i = 0; i < reelResults.Count; i++)
        {
            ReelResult rr = reelResults[i];
            resultString += $"Reel {rr.reelId}: Symbol Index {rr.symbolIndex}";
            if (i < reelResults.Count - 1)
            {
                resultString += ", ";
            }
        }
        return resultString;
    }
}