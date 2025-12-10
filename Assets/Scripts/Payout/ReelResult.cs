

public class ReelResult
{
    public int reelId;
    public int symbolIndex;
    public ReelModel reelModel;

    public ReelResult(int index, ReelModel model)
    {
        reelId = model.id;
        symbolIndex = index;
        reelModel = model;
    }
}
