namespace Models;

public record LmOutputText(
    string type,
    string text
);

public record LmOutput(
    string id,
    string type,
    string role,
    string status,
    List<LmOutputText> content
);

public record LmResponse(
    string id,
    string @object,
    long created_at,
    string status,
    string model,
    List<LmOutput> output
);
