using Core.Interfaces;

namespace Core.Exceptions.LoanExceptions
{
    public class LoanNotFoundException : Exception, ICustomException
    {
        public LoanNotFoundException() { }

        public LoanNotFoundException(string msg) : base(msg) { }

        public LoanNotFoundException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }
}
