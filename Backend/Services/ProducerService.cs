using Grpc.Core;
using Backend;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Backend.Services;

public class ProducerService : Backend.ProducerService.ProducerServiceBase
{
    private readonly ILogger<ProducerService> _logger;
    private readonly IDatabase _redisDb;
    private readonly TimeSpan _tokenTime;

    public ProducerService(
        ILogger<ProducerService> logger, 
        IConnectionMultiplexer redis,
        IConfiguration configuration)
    {
        _logger = logger;
        _redisDb = redis.GetDatabase();
        _tokenTime = TimeSpan.FromMinutes(configuration.GetValue<int>("TokenTime:Minutes"));
    }

    public override async Task<AuthResponse> Register(AuthRequest request, ServerCallContext context)
    {
        
        if (request.Password.Length < 3 || request.Login.Length < 3)
        {
            return new AuthResponse
            {
                Token = null,
                Message = $"Login and Password must be at least 3 characters"
            };
        }
        
        string passwordHash = Convert.ToBase64String(
            SHA256.HashData(Encoding.UTF8.GetBytes(request.Password))
        );

        string token = Guid.NewGuid().ToString();

        var queueItem = new
        {
            Action = "Register",
            Login = request.Login,
            PasswordHash = passwordHash,
            Token = token
        };

        string json = JsonSerializer.Serialize(queueItem);

        await _redisDb.ListLeftPushAsync("requests_queue", json);

        // Установим статус запроса как "QUEUED"
        await _redisDb.StringSetAsync($"status:{token}", "QUEUED", _tokenTime);

        return new AuthResponse
        {
            Token = token,
            Message = $"Registration request has been enqueued"
        };
    }

    public override async Task<AuthResponse> Login(AuthRequest request, ServerCallContext context)
    {
        string passwordHash = Convert.ToBase64String(
            SHA256.HashData(Encoding.UTF8.GetBytes(request.Password))
        );

        string token = Guid.NewGuid().ToString();

        var queueItem = new
        {
            Action = "Login",
            Login = request.Login,
            PasswordHash = passwordHash,
            Token = token
        };

        string json = JsonSerializer.Serialize(queueItem);

        await _redisDb.ListLeftPushAsync("requests_queue", json);
        
        await _redisDb.StringSetAsync($"status:{token}", "QUEUED", _tokenTime);

        return new AuthResponse
        {
            Token = token,
            Message = $"Auth request has been enqueued"
        };
    }

    public override async Task<StatusResponse> GetStatus(TokenRequest request, ServerCallContext context)
    {
        await _redisDb.KeyExpireAsync($"status:{request.Token}", _tokenTime);
        string status = await _redisDb.StringGetAsync($"status:{request.Token}");
        
        
        return new StatusResponse
        {
            Status = status switch
            {
                "QUEUED" => StatusCode.Queued,
                "PROCESSING" => StatusCode.Processing,
                "COMPLETED" => StatusCode.Completed,
                "FAILED" => StatusCode.Failed,
                _ => StatusCode.Unknown
            }
        };
    }
}
