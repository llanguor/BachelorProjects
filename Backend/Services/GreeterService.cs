using Grpc.Core;
using Backend;
using StackExchange.Redis;

namespace Backend.Services;

public class GreeterService : Greeter.GreeterBase
{
    private readonly ILogger<GreeterService> _logger;
    
    private readonly IDatabase _redisDb;

    public GreeterService(ILogger<GreeterService> logger, IConnectionMultiplexer redis)
    {
        _logger = logger;
        _redisDb = redis.GetDatabase();
    }

    public override async Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        // Сохраняем значение в Redis
        await _redisDb.StringSetAsync("some-key", "kek14");

        // Читаем значение из Redis
        string? value = await _redisDb.StringGetAsync("some-key");
        
        return new HelloReply
        {
            Message = "Result:" + value
        };
    }
}