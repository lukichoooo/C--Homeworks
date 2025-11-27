using Core.Interfaces;

namespace Core.Exceptions.UserExceptions
{
    public class UserAlreadyExistsException : Exception, ICustomException
    {
        public UserAlreadyExistsException() { }

        public UserAlreadyExistsException(string msg) : base(msg) { }

        public UserAlreadyExistsException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }

    public class UserNotFoundException : Exception, ICustomException
    {
        public UserNotFoundException() { }

        public UserNotFoundException(string msg) : base(msg) { }

        public UserNotFoundException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }


    public class UserWrongCredentialsException : Exception, ICustomException
    {
        public UserWrongCredentialsException() { }

        public UserWrongCredentialsException(string msg) : base(msg) { }

        public UserWrongCredentialsException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }



    public class UserIsBlockedException : Exception, ICustomException
    {
        public UserIsBlockedException() { }

        public UserIsBlockedException(string msg) : base(msg) { }

        public UserIsBlockedException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }

}
