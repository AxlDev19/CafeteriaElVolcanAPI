namespace CafeteriaElVolcan.Api.Exceptions;
public class DatosInvalidosException : Exception
{
    public DatosInvalidosException(string message) : base(message) { }
}