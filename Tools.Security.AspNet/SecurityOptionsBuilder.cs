using System.Text.RegularExpressions;

namespace Tools.Security.AspNet;

public class SecurityOptionsBuilder
{
    #region Cors Configuration
    public bool EnableCors { get; set; } = false;

    private readonly List<HeaderInfo> _headers = new List<HeaderInfo>();
    private readonly List<string> _origins = new List<string>();

    internal string[] Origins
    {
        get
        {
            return _origins.ToArray();
        }
    }

    internal HeaderInfo[] Headers
    {
        get
        {
            return _headers.ToArray();
        }
    }

    public Methods AllowedMethods { get; set; } = Methods.Get | Methods.Post | Methods.Put | Methods.Patch | Methods.Delete;
    
    public void AddOrigins(params Uri[] origins)
    {        
        string[] tempOrigins = origins.Where(uri => uri is { Scheme: "http" or "https" }).Select(uri => uri.OriginalString).ToArray();
        _origins.AddRange(tempOrigins);
    } 
    
    public void AddHeaders(params HeaderInfo[] headers)
    {
        Regex regex = new Regex(SharedConsts.HeaderRegexPattern);

        if (headers.Any(h => !regex.IsMatch(h.Name)))
            throw new ArgumentException($"Invalid headers : {string.Join(", ", headers.Where(h => !regex.IsMatch(h.Name)))}");

        _headers.AddRange(headers);
    }
    #endregion

    #region Rate Limit
    public bool RaterLimitEnable { get; set; } = false;
    public RateLimitingOptions RateLimiting { get; set; } = new();
    #endregion
}
