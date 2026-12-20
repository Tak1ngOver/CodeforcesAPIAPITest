namespace CodeforcesAPI.Domain;

public record CodeforcesParty
{
    public ulong contestId;
    public List<CodeforcesMember> members;
    public CodeforcesParticipantType participantType;
    public ulong? teamId;
    public string? teamName;
    public bool ghost;
    public int? room;
    public ulong? startTimeSeconds;
}

public enum CodeforcesParticipantType
{
    CONTESTANT, 
    PRACTICE, 
    VIRTUAL, 
    MANAGER, 
    OUT_OF_COMPETITION
}
