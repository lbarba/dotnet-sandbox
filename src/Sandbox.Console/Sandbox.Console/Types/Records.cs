namespace Sandbox.Console.Types;

public record Request(string httpMethod, string path)
{
    public string HttpMethod { get; } = httpMethod;

    public string Path { get; } = path;
}

public record RequestWithQuery(string httpMethod, string path, string query) : Request(httpMethod, path)
{
    public string Query { get; } = query;
}
