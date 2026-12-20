using CodeforcesAPI.Database;
using CodeforcesAPI.Domain;
using CodeforcesAPI.RequestReciever;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeforcesAPI.RequestHandler;

public class RequestHandler
{
    private static readonly HttpClient client = new();

    private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
    {
        IncludeFields = true,
        Converters =
            {
                new JsonStringEnumConverter()
            },
        PropertyNameCaseInsensitive = true
    };

    public static async Task<CodeforcesUser?> GetUserData(string? userHandle)
    {
        if(userHandle == null)
        {
            return null;
        }

        var getUserDataRequest = await client.GetAsync($"https://codeforces.com/api/user.info?handles={userHandle}&lang=en");
        if (getUserDataRequest.StatusCode != HttpStatusCode.OK)
        {
            var errorOnUserDataFetching = await getUserDataRequest.Content.ReadFromJsonAsync<QueryResult>(jsonOptions);
            return null;
        }

        var userDataResponse = await getUserDataRequest.Content.ReadFromJsonAsync<UserDataQueryResult>(jsonOptions);
        if (userDataResponse == null || userDataResponse.CheckFailure()) return null;
        return userDataResponse.result[0];
    }
    
    public static async Task<List<CodeforcesSubmission>?> GetUserSubmissions(string? userHandle)
    {
        if (userHandle == null)
        {
            return null;
        } 
        var getUserSubmissions = await client.GetAsync($"https://codeforces.com/api/user.status?handle={userHandle}&lang=en");
        if (getUserSubmissions.StatusCode != HttpStatusCode.OK)
        {
            return null;
        }
        var userSubmissionsResponse = await getUserSubmissions.Content.ReadFromJsonAsync<SubmissionsQueryResult>(jsonOptions);
        if (userSubmissionsResponse == null || userSubmissionsResponse.CheckFailure()) return null;

       return userSubmissionsResponse.result;
    }
    
    public static async Task<System.Net.Http.HttpResponseMessage?> GetRawUserSubmissions(string? userHandle)
    {
        if (userHandle == null)
        {
            return null;
        } 
        var getUserSubmissions = await client.GetAsync($"https://codeforces.com/api/user.status?handle={userHandle}&lang=en");
        if (getUserSubmissions.StatusCode != HttpStatusCode.OK)
        {
            return null;
        }
        return getUserSubmissions;
    }



    public static async Task<List<CodeforcesProblem>> GetProblemsFromApi()
    {
        var getProblemsRequest = await client.GetAsync("https://codeforces.com/api/problemset.problems?lang=en");
        if (getProblemsRequest.StatusCode != HttpStatusCode.OK)
        {
            return [];
        }
        var problemsResponse = await getProblemsRequest.Content.ReadFromJsonAsync<ProblemsQueryResult>(jsonOptions);
        if (problemsResponse == null || problemsResponse.CheckFailure()) return [];

       return problemsResponse.result.problems;
    }

    public static async Task<List<CodeforcesProblem>> GetProblems(int[]? rating)
    {
        using (InternalCodeforcesProblemsContext context = new())
        {
            if(!await context.CodeforcesProblem.AnyAsync())
            {
                return [];
            }
            if(rating.Count() == 0)
            {
                return await context.CodeforcesProblem.ToListAsync();
            }
            return await context.CodeforcesProblem.Where(p => rating.Any(r => r == p.Rating)).ToListAsync();
        }
    }

    public static async Task<List<CodeforcesProblem>> FilterProblemsByTime(List<CodeforcesProblem> problems, long? EarliestTimestampSeconds)
    {
        if(EarliestTimestampSeconds == null || EarliestTimestampSeconds < 1262304000) return problems;
        using (InternalCodeforcesProblemsContext context = new())
        {
            var goodContests = context.CodeforcesContests.Where(p => p.StartTimeSeconds >= EarliestTimestampSeconds);
            //Console.WriteLine($"Found {goodContests.Count()} contests.");

            HashSet<ulong> goodContestsId = new();
            foreach (var c in goodContests)
            {
                //Console.WriteLine($"Contest id: {c.Id}, starttime: {c.StartTimeSeconds}, difference (must be positive, otherwise AAAAAAAHHHHHHH): {c.StartTimeSeconds - EarliestTimestampSeconds}");
                goodContestsId.Add((ulong)c.Id);    
            }

            return problems.Where(p => goodContestsId.Contains(p.ContestId)).ToList();
        }
    }

    public static async Task<List<CodeforcesContest>?> GetContestData()
    {
        var getContestData = await client.GetAsync($"https://codeforces.com/api/contest.list");
        if (getContestData.StatusCode != HttpStatusCode.OK)
        {
            return null;
        }
        var contestResponse = await getContestData.Content.ReadFromJsonAsync<ContestQueryResult>(jsonOptions);
        if (contestResponse == null || contestResponse.CheckFailure()) return null;

       return contestResponse.result;
    }
}