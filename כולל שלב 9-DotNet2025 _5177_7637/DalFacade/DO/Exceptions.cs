

namespace DO;

public class IdExistDalExeption : Exception
{
    public IdExistDalExeption(string? message) : base(message) { }
    public IdExistDalExeption(string? message, Exception? innerException) : base(message, innerException) { }
}

public class IdNotExistDalExeption : Exception
{
    public IdNotExistDalExeption(string? message) : base(message) { }
    public IdNotExistDalExeption(string? message, Exception? innerException) : base(message, innerException) { }

}
