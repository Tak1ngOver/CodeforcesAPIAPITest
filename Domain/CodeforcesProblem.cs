using Microsoft.EntityFrameworkCore;

namespace CodeforcesAPI.Domain;
[PrimaryKey(nameof(ContestId), nameof(Index), nameof(Name))]
public class CodeforcesProblem
{
    public ulong ContestId { get; set; }
    public string? ProblemsetName { get; set; }
    public string Index { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int? Rating { get; set; }
    public CodeforcesProblemType Type { get; set; }
    public decimal? Points { get; set; }
    public List<string>? Tags { get; set; }

    public override int GetHashCode()
    {
        return HashCode.Combine(ContestId, Index, Name, Rating);
    }
    public override bool Equals(object? obj)
    {
        
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }
        CodeforcesProblem other = (CodeforcesProblem)obj;
        
        return this.ContestId == other.ContestId && this.Index == other.Index && this.Name == other.Name;
    }
    
}

public enum CodeforcesProblemType
{
    PROGRAMMING,
    QUESTION
}