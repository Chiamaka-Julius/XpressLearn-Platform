namespace XpressLearn.Web.Infrastructure.Storage;

public interface IFileStorageService
{
    Task<string?> SaveAsync(IFormFile? file, CancellationToken cancellationToken = default);
}
