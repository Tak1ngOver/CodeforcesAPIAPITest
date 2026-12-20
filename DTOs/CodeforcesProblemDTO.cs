using CodeforcesAPI.Domain;

namespace CodeforcesAPI.DTO;

public record CodeforcesProblemDTO(
    ulong ContestId,
    string Index,
    string Name, 
    int? Rating,
    List<string>? Tags
)
{
    
    public CodeforcesProblemDTO(CodeforcesProblem problem) : this(problem.ContestId, problem.Index, problem.Name, problem.Rating, problem.Tags){}
}