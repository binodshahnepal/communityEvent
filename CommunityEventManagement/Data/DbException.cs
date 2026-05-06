namespace CommunityEventManagement.Data;

public class CommunityEventDataException : Exception
{
    public CommunityEventDataException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
