namespace Spielhub.Exceptions
{
    public class BadRequestException : GlobalException
    {
        public BadRequestException(string message) : base(message, 400) {}
    }
    public class UnauthorizedException : GlobalException
    {
        public UnauthorizedException(string message) : base(message, 401) {}
    }
    public class ConflictException : GlobalException
    {
        public ConflictException(string message) : base(message, 409) { }
    }
    public class NotFoundException : GlobalException
    {
        public NotFoundException(string message) : base(message, 404) { }
    }
}

