namespace CodeforcesAPI.RequestReciever;

using CodeforcesAPI.Domain;
public class QueryResult
{
    public string status;
    public string? comment;
    public bool CheckFailure()
    {
        if (status.Equals("FAILED"))
        {
            Console.WriteLine($"An error has occured: {comment}");
            return true;
        }
        return false;
    }
}
public class ProblemsQueryOutput
{
    public List<CodeforcesProblem> problems;
    public List<CodeforcesProblemStatistics> problemStatistics;
}
public class ProblemsQueryResult : QueryResult
{
    public ProblemsQueryOutput result;

    public bool CheckFailure()
    {
        if (status.Equals("FAILED"))
        {
            Console.WriteLine($"An error has occured: {comment}");
            return true;
        }
        return false;
    }
}

public class UserDataQueryResult : QueryResult
{
    public List<CodeforcesUser> result;

    public bool CheckFailure()
    {
        if (status.Equals("FAILED"))
        {
            Console.WriteLine($"An error has occured: {comment}");
            return true;
        }
        return false;
    }
}

public class SubmissionsQueryResult : QueryResult
{
    public List<CodeforcesSubmission> result;

    public bool CheckFailure()
    {
        if (status.Equals("FAILED"))
        {
            Console.WriteLine($"An error has occured: {comment}");
            return true;
        }
        return false;
    }
}

public class ContestQueryResult : QueryResult
{
    public List<CodeforcesContest> result;

    public bool CheckFailure()
    {
        if (status.Equals("FAILED"))
        {
            Console.WriteLine($"An error has occured: {comment}");
            return true;
        }
        return false;
    }
}
