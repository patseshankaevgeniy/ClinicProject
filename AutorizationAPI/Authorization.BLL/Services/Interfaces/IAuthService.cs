using Authorization.BLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authorization.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultModel> SignInAsync(SignInModel signInModel, CancellationToken cancellationToken = default);
        Task<AuthResultModel> SignUpAsync(SignUpModel signUpModel, CancellationToken cancellationToken = default);
    }
}
