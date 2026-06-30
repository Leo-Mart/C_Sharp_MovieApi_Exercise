namespace MovieApi.Core.Exceptions
{
    public class RuleException(string message, int errorCode) : Exception(message)
    {
  }
}