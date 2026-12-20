using Microsoft.EntityFrameworkCore;
namespace CodeforcesAPI.Domain;
[PrimaryKey(nameof(Id))]
public record CodeforcesContest
{
    public int Id { get; set; }
    public string Name { get; set; }
    public long StartTimeSeconds { get; set; }
}
