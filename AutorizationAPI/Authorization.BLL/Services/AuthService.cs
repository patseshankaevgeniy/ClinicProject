using Authorization.BLL.Models;
using Authorization.BLL.Services.Interfaces;

namespace Authorization.BLL.Services;

internal class AuthService : IAuthService
{
    public Task<AuthResultModel> SignInAsync(SignInModel signInModel, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<AuthResultModel> SignUpAsync(SignUpModel signUpModel, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
