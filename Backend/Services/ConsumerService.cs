using System.Text.Json;
using Microsoft.AspNetCore.Identity.Data;
using StackExchange.Redis;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class ConsumerService : BackgroundService
{
    private readonly IDatabase _redisDb;
    private readonly ILogger<ConsumerService> _logger;
    private readonly TimeSpan _tokenTime;

    public ConsumerService(
        ILogger<ConsumerService> logger, 
        IConnectionMultiplexer redis,
        IConfiguration configuration)
    {
        _logger = logger;
        _redisDb = redis.GetDatabase();
        _tokenTime = TimeSpan.FromMinutes(configuration.GetValue<int>("TokenTime:Minutes"));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var popValue = await _redisDb.ListRightPopAsync("requests_queue");

            if (popValue.HasValue)
            {
                try
                {
                    var jsonString = popValue.ToString();
                    var data = JsonSerializer.Deserialize<TaskItem>(jsonString);

                    if (data != null)
                    {
                        //Set PROCESSING
                        await _redisDb.StringSetAsync($"status:{data.Token}", "PROCESSING", _tokenTime);

                        await HandleTaskAsync(data);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process task");
                }
            }
            else
            {
                //if queue is empty - wait
                await Task.Delay(500); 
            }
        }
    }

    private async Task HandleTaskAsync(TaskItem task)
    {
        string userKey = $"user:{task.Login}";

        try
        {
            switch (task.Action)
            {
                case "Register":
                    if (await _redisDb.KeyExistsAsync(userKey))
                    {
                        //Login already exists: set status to FAILED
                        await SetStatusAsync(task.Token, "FAILED");
                        _logger.LogWarning("User {Login} already exists", task.Login);
                    }
                    else
                    {
                        
                        //Login not exists: hash password, save and set status 
                        await _redisDb.HashSetAsync(userKey, new HashEntry[]
                        {
                            new("passwordHash", task.PasswordHash)
                        });

                        await SetStatusAsync(task.Token, "COMPLETED");
                        _logger.LogInformation("User {Login} registered successfully", task.Login);
                    }
                    break;

                case "Login":
                    
                    //Login not exists: set status to FAILED
                    if (!await _redisDb.KeyExistsAsync(userKey))
                    {
                        await SetStatusAsync(task.Token, "FAILED");
                        _logger.LogWarning("Login failed: user {Login} not found", task.Login);
                    }
                    else
                    {
                        //Login not exists: hash password and compare. Set status FAILED or COMPLETED
                        
                        var hashToCompare = await _redisDb.HashGetAsync(userKey, "passwordHash");

                        if (hashToCompare == task.PasswordHash)
                        {
                            await SetStatusAsync(task.Token, "COMPLETED");
                            _logger.LogInformation("User {Login} logged in successfully", task.Login);
                        }
                        else
                        {
                            await SetStatusAsync(task.Token, "FAILED");
                            _logger.LogWarning("Login failed: invalid password for user {Login}", task.Login);
                        }
                    }
                    break;

                default:
                    await SetStatusAsync(task.Token, "FAILED");
                    _logger.LogError("Unknown action: {Action}", task.Action);
                    break;
            }
        }
        catch (Exception ex)
        {
            await SetStatusAsync(task.Token, "FAILED");
            _logger.LogError(ex, "Error while handling task with token {Token}", task.Token);
        }
    }

    private async Task SetStatusAsync(string token, string status)
    {
        await _redisDb.StringSetAsync($"status:{token}", status, _tokenTime);
    }

    public class TaskItem
    {
        public string Action { get; set; } = default!;
        public string Login { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string Token { get; set; } = default!;
    }
}
