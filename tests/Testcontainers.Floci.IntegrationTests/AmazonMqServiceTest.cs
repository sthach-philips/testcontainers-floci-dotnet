using System.Threading.Tasks;
using Amazon.MQ;
using Amazon.MQ.Model;
using Testcontainers.Floci;
using Xunit;

namespace Testcontainers.Floci.Tests;

public sealed class AmazonMqServiceTest : IAsyncLifetime
{
    // Mock mode keeps the test deterministic and avoids pulling the rabbitmq:3-management image:
    // the control plane (create/list/describe/delete brokers) is simulated in-memory.
    private readonly FlociContainer _floci = new FlociBuilder(TestImages.Floci)
        .WithAmazonMq(new AmazonMqConfig { Mock = true })
        .Build();

    private string? _brokerId;

    public Task InitializeAsync() => _floci.StartAsync();

    public async Task DisposeAsync()
    {
        if (_brokerId is not null)
        {
            try
            {
                using var client = CreateClient();
                await client.DeleteBrokerAsync(new DeleteBrokerRequest { BrokerId = _brokerId });
            }
            catch
            {
                // best-effort cleanup
            }
        }

        await _floci.DisposeAsync();
    }

    private AmazonMQClient CreateClient()
    {
        return new AmazonMQClient(
            _floci.AccessKey,
            _floci.SecretKey,
            new AmazonMQConfig
            {
                ServiceURL = _floci.GetEndpoint(),
                AuthenticationRegion = _floci.Region,
            });
    }

    [Fact]
    public async Task CreateAndDescribeBroker()
    {
        using var mq = CreateClient();

        var created = await mq.CreateBrokerAsync(new CreateBrokerRequest
        {
            BrokerName = "test-broker",
            EngineType = EngineType.RABBITMQ,
            DeploymentMode = DeploymentMode.SINGLE_INSTANCE,
            HostInstanceType = "mq.t3.micro",
            PubliclyAccessible = false,
            Users = new() { new User { Username = "admin", Password = "AdminPass123" } },
        });

        _brokerId = created.BrokerId;
        Assert.False(string.IsNullOrEmpty(_brokerId));

        var described = await mq.DescribeBrokerAsync(new DescribeBrokerRequest { BrokerId = _brokerId });

        Assert.Equal("test-broker", described.BrokerName);
        Assert.Equal(BrokerState.RUNNING, described.BrokerState);
    }

    [Fact]
    public async Task ListBrokersIncludesCreated()
    {
        using var mq = CreateClient();

        var created = await mq.CreateBrokerAsync(new CreateBrokerRequest
        {
            BrokerName = "list-test-broker",
            EngineType = EngineType.RABBITMQ,
            DeploymentMode = DeploymentMode.SINGLE_INSTANCE,
            HostInstanceType = "mq.t3.micro",
            PubliclyAccessible = false,
            Users = new() { new User { Username = "admin", Password = "AdminPass123" } },
        });

        _brokerId = created.BrokerId;

        var brokers = await mq.ListBrokersAsync(new ListBrokersRequest());

        Assert.Contains(brokers.BrokerSummaries, b => b.BrokerName == "list-test-broker");
    }
}
