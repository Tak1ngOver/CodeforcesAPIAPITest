namespace CodeforcesAPI.Domain;

public record CodeforcesUser
{
    public string handle;
    public string? firstName;
    public string? lastName;
    public string? country;
    public string? city;
    public string? rank;
    public int rating;
    public string? maxRank;
    public int maxRating;
    public string? avatar;
    public string? titlePhoto;
    public string? organization;
    public int friendOfCount;
    public long registrationTimeSeconds;
    public long lastOnlineTimeSeconds;
    public int contribution;
    public string? email;
    public string? vkId;
    public string? openId;
}