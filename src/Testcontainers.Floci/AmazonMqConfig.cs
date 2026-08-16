using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Testcontainers.Floci;

/// <summary>
/// Configuration for Floci's Amazon MQ (RabbitMQ) emulation.
/// </summary>
/// <remarks>
/// AmazonMQ supports two modes: real mode (the default) spawns RabbitMQ broker containers via the
/// Docker socket; mock mode simulates brokers in-memory without starting any container. Real mode
/// requires the Docker socket (mounted automatically).
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithAmazonMq(new AmazonMqConfig { Mock = true })
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record AmazonMqConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets a value indicating whether brokers are simulated in-memory without starting real
    /// Docker containers. Defaults to <see langword="false" />.
    /// </summary>
    public bool Mock { get; init; }

    /// <summary>
    /// Gets the default Docker image used for RabbitMQ broker instances. Defaults to
    /// <c>rabbitmq:3-management</c>.
    /// </summary>
    public string DefaultImage { get; init; } = "rabbitmq:3-management";

    /// <summary>
    /// Gets the number of seconds HAProxy waits to drain connections before stopping a node during
    /// rolling restart or upgrade operations. Defaults to <c>5</c>.
    /// </summary>
    public int DrainTimeoutSeconds { get; init; } = 5;

    /// <summary>
    /// Gets a value indicating whether CloudWatch metrics collection is enabled for running cluster
    /// brokers. Defaults to <see langword="true" />.
    /// </summary>
    public bool MetricsEnabled { get; init; } = true;

    /// <summary>
    /// Gets the polling interval (seconds) for scraping RabbitMQ management API metrics. Defaults
    /// to <c>60</c>.
    /// </summary>
    public int MetricsIntervalSeconds { get; init; } = 60;

    /// <summary>
    /// Gets a value indicating whether AMQPS (port 5671) is enabled with auto-generated TLS
    /// certificates for cluster brokers. Defaults to <see langword="true" />.
    /// </summary>
    public bool TlsEnabled { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the maintenance-window scheduler is enabled for rolling
    /// upgrades. Defaults to <see langword="true" />.
    /// </summary>
    public bool MaintenanceEnabled { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether engine upgrades should be applied immediately (skipping the
    /// maintenance window wait). Useful for tests and local development. Defaults to
    /// <see langword="false" />.
    /// </summary>
    public bool MaintenanceImmediate { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "AMAZONMQ";

    /// <inheritdoc />
    /// <remarks>
    /// Mock mode simulates brokers in-memory, so no Docker socket is needed. Real mode spawns
    /// RabbitMQ containers and requires socket access.
    /// </remarks>
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "DRAIN_TIMEOUT_SECONDS"] = DrainTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "METRICS_ENABLED"] = MetricsEnabled ? "true" : "false";
        env[prefix + "METRICS_INTERVAL_SECONDS"] = MetricsIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "TLS_ENABLED"] = TlsEnabled ? "true" : "false";
        env[prefix + "MAINTENANCE_ENABLED"] = MaintenanceEnabled ? "true" : "false";
        env[prefix + "MAINTENANCE_IMMEDIATE"] = MaintenanceImmediate ? "true" : "false";
    }
}
