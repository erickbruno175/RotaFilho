namespace RotaFilho.ApiExeptions
{
    public class ConflictException: AppException
    {
        public ConflictException(string message) : base(message, 409)
        {
        }
    }
}
