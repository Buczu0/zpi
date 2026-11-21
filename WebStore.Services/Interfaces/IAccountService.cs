using WebStore.ViewModels.VM;

namespace WebStore.Services.Interfaces;

public interface IAccountService
{
    Task<LoginResultVm?> LoginAsync(LoginUserVm model);
}
