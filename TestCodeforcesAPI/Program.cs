using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net;
public class CodeforcesUser
{
    public string handle;
    public string? firstName;
    public string? lastName;
    public string? country;
    public string? rank;
    public int rating;
    public string? maxRank;
    public int maxRating;
    public string avatar;

    public override string ToString()
    {
        return $"Handle: {handle}; name: {firstName} {lastName}; country: {country}; rank: {rank}; rating: {rating}";
    }
}

public class CodeforcesSubmission
{
    public ulong id;
    public ulong? contestId;
    public CodeforcesProblem problem;
    public CodeforcesVerdict verdict;

}

public class CodeforcesProblem
{
    public ulong? contestId;
    public string? problemsetName;
    public string? index;
    public string? name;
    public int? rating;
    public List<string>? tags;

    public override bool Equals(object obj)
    {
        return this.Equals(obj as CodeforcesProblem);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(contestId, index, name, rating);
    }
    private bool Equals(CodeforcesProblem that)
    {
        if (that == null)
        {
            return false;
        }
        return this.contestId == that.contestId && this.index.Equals(that.index) && this.name.Equals(that.name) && this.rating == that.rating;
    }
}

public class CodeforcesProblemStatistics
{
    public ulong? contestId;
    public string index;
    public int solvedCount;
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


class Program
{
    static HttpClient client = new HttpClient();

    static async Task Main(string[] args)
    {
        var options = new JsonSerializerOptions
        {
            IncludeFields = true,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        var getProblemsRequest = await client.GetAsync("https://codeforces.com/api/problemset.problems?lang=en");
        if (getProblemsRequest.StatusCode != HttpStatusCode.OK) {
            Console.WriteLine($"Произошла ошибка {getProblemsRequest.StatusCode.ToString()} при загрузке задач. Видимо, Codeforces или его API не работают. Попробуйте снова через некоторое время.");
            return;
        }
        var problemsResponse = await getProblemsRequest.Content.ReadFromJsonAsync<ProblemsQueryResult>(options);
        if (problemsResponse == null || problemsResponse.CheckFailure()) return;

        List<CodeforcesProblem> problems = problemsResponse.result.problems;

        Console.WriteLine("Введите пользователя, про которого хотите инфу: ");
        string? userHandle = null;
        while(userHandle == null || userHandle.Equals(String.Empty)) userHandle = Console.ReadLine();
        
        var getUserDataRequest = await client.GetAsync($"https://codeforces.com/api/user.info?handles={userHandle}&lang=en");
        if(getUserDataRequest.StatusCode == HttpStatusCode.BadRequest)
        {
            var errorOnUserDataFetching = await getUserDataRequest.Content.ReadFromJsonAsync<QueryResult>(options);
            Console.WriteLine($"Сервер вернул ошибку со следующим сообщением: {errorOnUserDataFetching.comment}.");
            return;
        }
        else if(getUserDataRequest.StatusCode != HttpStatusCode.OK)
        {
            Console.WriteLine($"Произошла ошибка {getUserDataRequest.StatusCode.ToString()} при загрузке данных пользователя. Видимо, Codeforces или его API не работают. Попробуйте снова через некоторое время.");
            return;
        }
       
        var userDataResponse = await getUserDataRequest.Content.ReadFromJsonAsync<UserDataQueryResult>(options);
        if (userDataResponse == null || userDataResponse.CheckFailure()) return;
        

        CodeforcesUser user = userDataResponse.result[0];
        
        var getUserSubmissions = await client.GetAsync($"https://codeforces.com/api/user.status?handle={userHandle}&lang=en");
        if (getUserSubmissions.StatusCode != HttpStatusCode.OK)
        {
            Console.WriteLine($"Произошла ошибка {getUserSubmissions.StatusCode.ToString()} при загрузке данных пользователя. Видимо, Codeforces или его API не работают. Попробуйте снова через некоторое время.");
            return;
        }
        var userSubmissionsResponse = await getUserSubmissions.Content.ReadFromJsonAsync<SubmissionsQueryResult>(options);
        if (userSubmissionsResponse == null || userSubmissionsResponse.CheckFailure()) return;

        List<CodeforcesSubmission> submissions = userSubmissionsResponse.result;

        Console.WriteLine("Введите рейтинг, на который вы хотите получить задачу");
        int wantedRating = -1;
        bool isRatingCorrect = false;
        while(!isRatingCorrect) isRatingCorrect = int.TryParse(Console.ReadLine(), out wantedRating);
        HashSet<CodeforcesProblem> solvedProblems = new();
        foreach(var s in submissions)
        {
            if (s.verdict == CodeforcesVerdict.OK) solvedProblems.Add(s.problem);
        }

        var unsolvedProblems = problems.Where(p => !(solvedProblems.Contains(p))) ;

        var problemsWithRating = unsolvedProblems.Where(p => p.rating != null && p.rating == wantedRating);

        Random rng = new();
        var finalList = problemsWithRating.OrderBy(p => rng.Next()).ToList();
        if (finalList.Count == 0) {
            Console.WriteLine("Нет задач на этот рейтинг, или вы уже решили каждую из них.");
            return;
        }
        foreach (var p in finalList) {
            Console.WriteLine($"Вам выпала такая задача: {p.contestId}{p.index} «{p.name}». Ссылка: https://codeforces.com/problemset/problem/{p.contestId}/{p.index}");
            break;
        }
    }
}