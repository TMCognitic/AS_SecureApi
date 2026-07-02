namespace Tools.Security.AspNet;

public record HeaderInfo(string Name, Func<string, bool>? Validator = null);
