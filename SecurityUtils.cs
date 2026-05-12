using System.Web;

public class SecurityUtils
{
    public string SanitizeInput(string input)
    {
        // Prevents XSS by encoding HTML tags
        return HttpUtility.HtmlEncode(input);
    }
}