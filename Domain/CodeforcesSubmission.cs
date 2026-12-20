namespace CodeforcesAPI.Domain;

public record CodeforcesSubmission
{
    public ulong id;
    public ulong? contestId;
    public CodeforcesProblem problem;
    public CodeforcesVerdict verdict;
    public CodeforcesParty author;
    public string testset;
    public int passedTestCount;
    public int timeConsumedMillis;
    public int memoryConsumedBytes;
    public string programmingLanguage;
}

public enum CodeforcesVerdict
{
    FAILED,
    OK,
    PARTIAL,
    COMPILATION_ERROR,
    RUNTIME_ERROR,
    WRONG_ANSWER,
    TIME_LIMIT_EXCEEDED,
    MEMORY_LIMIT_EXCEEDED,
    IDLENESS_LIMIT_EXCEEDED,
    SECURITY_VIOLATED,
    CRASHED,
    INPUT_PREPARATION_CRASHED,
    CHALLENGED,
    SKIPPED,
    TESTING,
    REJECTED,
    SUBMITTED
}