using Testcontainers.Floci;
using Xunit;

namespace Testcontainers.Floci.Tests;

public sealed class AmazonMqConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new AmazonMqConfig();

        Assert.True(config.Enabled);
        Assert.False(config.Mock);
        Assert.Equal("rabbitmq:3-management", config.DefaultImage);
        Assert.Equal(5, config.DrainTimeoutSeconds);
        Assert.True(config.MetricsEnabled);
        Assert.Equal(60, config.MetricsIntervalSeconds);
        Assert.True(config.TlsEnabled);
        Assert.True(config.MaintenanceEnabled);
        Assert.False(config.MaintenanceImmediate);
    }

    [Fact]
    public void RequiresDockerAccessWhenNotMocked()
    {
        Assert.True(new AmazonMqConfig { Mock = false }.RequiresDockerAccess);
    }

    [Fact]
    public void DoesNotRequireDockerAccessWhenMocked()
    {
        Assert.False(new AmazonMqConfig { Mock = true }.RequiresDockerAccess);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new AmazonMqConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_AMAZONMQ_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_AMAZONMQ_MOCK"]);
        Assert.Equal("rabbitmq:3-management", env["FLOCI_SERVICES_AMAZONMQ_DEFAULT_IMAGE"]);
        Assert.Equal("5", env["FLOCI_SERVICES_AMAZONMQ_DRAIN_TIMEOUT_SECONDS"]);
        Assert.Equal("true", env["FLOCI_SERVICES_AMAZONMQ_METRICS_ENABLED"]);
        Assert.Equal("60", env["FLOCI_SERVICES_AMAZONMQ_METRICS_INTERVAL_SECONDS"]);
        Assert.Equal("true", env["FLOCI_SERVICES_AMAZONMQ_TLS_ENABLED"]);
        Assert.Equal("true", env["FLOCI_SERVICES_AMAZONMQ_MAINTENANCE_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_AMAZONMQ_MAINTENANCE_IMMEDIATE"]);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new AmazonMqConfig
        {
            Mock = true,
            DefaultImage = "rabbitmq:3.13-management",
            DrainTimeoutSeconds = 10,
            MetricsEnabled = false,
            MetricsIntervalSeconds = 30,
            TlsEnabled = false,
            MaintenanceEnabled = false,
            MaintenanceImmediate = true,
        }.BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_AMAZONMQ_ENABLED"]);
        Assert.Equal("true", env["FLOCI_SERVICES_AMAZONMQ_MOCK"]);
        Assert.Equal("rabbitmq:3.13-management", env["FLOCI_SERVICES_AMAZONMQ_DEFAULT_IMAGE"]);
        Assert.Equal("10", env["FLOCI_SERVICES_AMAZONMQ_DRAIN_TIMEOUT_SECONDS"]);
        Assert.Equal("false", env["FLOCI_SERVICES_AMAZONMQ_METRICS_ENABLED"]);
        Assert.Equal("30", env["FLOCI_SERVICES_AMAZONMQ_METRICS_INTERVAL_SECONDS"]);
        Assert.Equal("false", env["FLOCI_SERVICES_AMAZONMQ_TLS_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_AMAZONMQ_MAINTENANCE_ENABLED"]);
        Assert.Equal("true", env["FLOCI_SERVICES_AMAZONMQ_MAINTENANCE_IMMEDIATE"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new AmazonMqConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_AMAZONMQ_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_AMAZONMQ_MOCK", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_AMAZONMQ_DEFAULT_IMAGE", env.Keys);
    }
}
