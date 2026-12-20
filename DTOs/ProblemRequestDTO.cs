namespace CodeforcesAPI.DTO;

public record ProblemRequestDTO(
    string Handle,
    int Rating,
    List<string>? Tags
);