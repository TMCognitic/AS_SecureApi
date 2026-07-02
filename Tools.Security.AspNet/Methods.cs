namespace Tools.Security.AspNet;

[Flags]
public enum Methods
{
    Put = 1,
    Post = 2,
    Patch = 4,
    Get = 8,
    Delete = 16
}
