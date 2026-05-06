using System.Runtime.Serialization;

namespace Kolokwium1.Exception;

public class NotFoundException : System.Exception
{
    protected NotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }

    public NotFoundException(string? message, System.Exception? innerException) : base(message, innerException)
    {
    }
}