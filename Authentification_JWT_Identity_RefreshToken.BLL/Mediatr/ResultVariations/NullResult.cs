using FluentResults;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.ResultVariations
{
    public class NullResult<T> : Result<T>
    {
        public NullResult()
            : base()
        {
        }
    }
}
