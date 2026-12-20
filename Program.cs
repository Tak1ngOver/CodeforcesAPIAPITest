using CodeforcesAPI.Database;
using CodeforcesAPI.RequestHandler;
using CodeforcesAPI.DTO;
using CodeforcesAPI.Domain;

long lastDatabaseUpdate = 0; // So that you couldn't just spam DB updates.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors(builder => builder.AllowAnyOrigin());


app.MapGet("/GetRandomProblem", async (string Handle, int[] Rating, string[]? Tags, long? EarliestTimestampSeconds) => {
    //Возвращает случайную задачу 
    var problemsTask = RequestHandler.GetProblems(Rating);
    var submissionsTask = RequestHandler.GetUserSubmissions(Handle);

    var submissions = await submissionsTask;
    if(submissions == null)
    {
        return Results.InternalServerError("Одна из двух херовин: либо кф лежит, либо ты херню ввёл. Попробуй снова.");
    }

    var problems = await problemsTask;

    problems = await RequestHandler.FilterProblemsByTime(problems, EarliestTimestampSeconds);

    var goodSubmissions = submissions.Where(p => p.verdict == CodeforcesVerdict.OK);
    HashSet<CodeforcesProblem> solvedProblems = new();
    foreach(var submission in goodSubmissions) solvedProblems.Add(submission.problem);

    var unsolvedProblems = problems.Where(p => !solvedProblems.Contains(p));
    if(unsolvedProblems.Count() == 0) return Results.NoContent();
    if(Tags != null && Tags.Count() > 0)
    {
        unsolvedProblems = unsolvedProblems.Where(p => p.Tags != null && Tags.All(p.Tags.Contains));
    }
    if(unsolvedProblems.Count() == 0)
    {
        return Results.NoContent();
    }
    var answerProblems = unsolvedProblems.ToList();
    int randomProblemIndex = Random.Shared.Next(unsolvedProblems.Count());
    var responseProblem = answerProblems[randomProblemIndex];
    return Results.Ok(new CodeforcesProblemDTO(responseProblem));
});

app.MapGet("/UpdateDatabase", async () =>
{
    DateTime currentTime = DateTime.UtcNow;
    long currentUnixTime = ((DateTimeOffset)currentTime).ToUnixTimeSeconds();
    if(currentUnixTime - lastDatabaseUpdate < 86400)
    {
        return Results.NotFound();
    }
    using (InternalCodeforcesProblemsContext context = new())
    {
        var problems = await RequestHandler.GetProblemsFromApi();
        var existingProblems = context.CodeforcesProblem.Where(p => true).ToList();
        
        var newProblems = problems.Where(p => !existingProblems.Contains(p)).ToList();

        Console.WriteLine($"Added {newProblems.Count} new problems to the DB!");

        await context.CodeforcesProblem.AddRangeAsync(newProblems);

        var contests = await RequestHandler.GetContestData();
        var existingContests = context.CodeforcesContests.Where(p => true).ToList();

        var newContests = contests.Where(p => !existingContests.Contains(p) && p.StartTimeSeconds < currentUnixTime).ToList();

        Console.WriteLine($"Added {newContests.Count} new contests to the DB!");

        await context.CodeforcesContests.AddRangeAsync(newContests);
        await context.SaveChangesAsync();
    }
    lastDatabaseUpdate = currentUnixTime;
    return Results.Ok();
});

app.Run();