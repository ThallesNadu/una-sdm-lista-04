public class AdviceResponse
{
    public Slip Slip { get; }

    public AdviceResponse(Slip slip)
    {
        Slip = slip;
    }
}

public class Slip
{
    public int Id { get; }
    public string Advice { get; }

    public Slip(int id, string advice)
    {
        Id = id;
        Advice = advice;
    }
}