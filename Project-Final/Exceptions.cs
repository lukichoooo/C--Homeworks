namespace MyProject.Exceptions;

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException() { }

    public InsufficientFundsException(string message) : base(message) { }

    public InsufficientFundsException(string message, Exception inner) : base(message, inner) { }
}

public class BadCredentialsException : Exception
{
    public BadCredentialsException() { }

    public BadCredentialsException(string message) : base(message) { }

    public BadCredentialsException(string message, Exception inner) : base(message, inner) { }
}

public class BankException : Exception
{
    public BankException() { }

    public BankException(string message) : base(message) { }

    public BankException(string message, Exception inner) : base(message, inner) { }
}

