namespace CodeforcesAPI.Domain;
public record CodeforcesProblemStatistics
{
    public ulong? contestId;
    public string index;
    public int solvedCount;
}