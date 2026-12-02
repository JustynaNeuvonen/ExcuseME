namespace ExcuseMe.Server.Services;

public interface ICurrentUserService
{
    int? GetCurrentUserId();
}

public class DevCurrentUserService : ICurrentUserService
{
    private readonly int _testUserId;

    public DevCurrentUserService(IConfiguration configuration)
    {
        _testUserId = configuration.GetValue<int?>("TestUser:UserId") ?? 1;
    }

    public int? GetCurrentUserId() => _testUserId;
}