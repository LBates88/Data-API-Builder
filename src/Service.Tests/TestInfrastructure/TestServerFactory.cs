// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Net.Http;
using System.Threading.Tasks;
using Azure.DataApiBuilder.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Azure.DataApiBuilder.Service.Tests.TestInfrastructure
{
    /// <summary>
    /// Factory class that provides a migration path from the deprecated
    /// TestServer(IWebHostBuilder) pattern to the new IHostBuilder pattern.
    /// 
    /// This class provides drop-in replacement methods that:
    /// 1. Accept the same configuration as the deprecated pattern
    /// 2. Return TestServer instances that work identically
    /// 3. Use the non-deprecated IHostBuilder internally
    /// 
    /// Migration Guide:
    /// ----------------
    /// OLD (deprecated):
    ///     using TestServer server = new(Program.CreateWebHostBuilder(args));
    ///     var client = server.CreateClient();
    /// 
    /// NEW (using this factory):
    ///     using var host = await TestServerFactory.CreateTestServerAsync(args);
    ///     var server = host.GetTestServer();
    ///     var client = server.CreateClient();
    /// 
    /// Or even simpler:
    ///     using var host = await TestServerFactory.CreateTestServerAsync(args);
    ///     var client = host.CreateTestClient();
    /// </summary>
    public static class TestServerFactory
    {
        /// <summary>
        /// Creates a test host with TestServer configured.
        /// This is the primary replacement for: new TestServer(Program.CreateWebHostBuilder(args))
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <returns>A started IHost with TestServer configured.</returns>
        public static async Task<IHost> CreateTestServerAsync(string[] args)
        {
            var hostBuilder = CreateTestHostBuilder(args);
            var host = hostBuilder.Build();
            await host.StartAsync();
            return host;
        }

        /// <summary>
        /// Creates a test host for in-memory configuration scenarios.
        /// This is the replacement for: new TestServer(Program.CreateWebHostFromInMemoryUpdatableConfBuilder(args))
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <returns>A started IHost with TestServer configured for in-memory scenarios.</returns>
        public static async Task<IHost> CreateInMemoryTestServerAsync(string[] args)
        {
            var hostBuilder = CreateInMemoryHostBuilder(args);
            var host = hostBuilder.Build();
            await host.StartAsync();
            return host;
        }

        /// <summary>
        /// Creates a test host with custom service configuration.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <param name="configureServices">Action to configure additional services.</param>
        /// <returns>A started IHost with TestServer and custom services configured.</returns>
        public static async Task<IHost> CreateTestServerAsync(
            string[] args,
            Action<IServiceCollection> configureServices)
        {
            var hostBuilder = CreateTestHostBuilder(args)
                .ConfigureServices(configureServices);
            
            var host = hostBuilder.Build();
            await host.StartAsync();
            return host;
        }

        /// <summary>
        /// Creates a test host with custom web host configuration.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <param name="configureWebHost">Action to configure the web host.</param>
        /// <returns>A started IHost with custom configuration.</returns>
        public static async Task<IHost> CreateTestServerAsync(
            string[] args,
            Action<IWebHostBuilder> configureWebHost)
        {
            var hostBuilder = new HostBuilder()
                .ConfigureWebHost(webBuilder =>
                {
                    webBuilder.UseTestServer();
                    ConfigureDefaultWebHost(webBuilder, args);
                    configureWebHost(webBuilder);
                });

            var host = hostBuilder.Build();
            await host.StartAsync();
            return host;
        }

        /// <summary>
        /// Creates an IHostBuilder configured with TestServer.
        /// Use this when you need to further customize the host before building.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <returns>An IHostBuilder ready for customization and building.</returns>
        public static IHostBuilder CreateTestHostBuilder(string[] args)
        {
            return new HostBuilder()
                .ConfigureWebHost(webBuilder =>
                {
                    webBuilder.UseTestServer();
                    ConfigureDefaultWebHost(webBuilder, args);
                });
        }

        /// <summary>
        /// Creates an IHostBuilder for in-memory configuration scenarios.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <returns>An IHostBuilder configured for in-memory testing.</returns>
        public static IHostBuilder CreateInMemoryHostBuilder(string[] args)
        {
            return new HostBuilder()
                .ConfigureWebHost(webBuilder =>
                {
                    webBuilder.UseTestServer();
                    ConfigureInMemoryWebHost(webBuilder, args);
                });
        }

        /// <summary>
        /// Configures the web host with default settings matching CreateWebHostBuilder.
        /// </summary>
        private static void ConfigureDefaultWebHost(IWebHostBuilder webBuilder, string[] args)
        {
            // Set minimum log level to reduce test output noise
            Startup.MinimumLogLevel = LogLevel.Error;
            Startup.IsLogLevelOverriddenByCli = false;

            webBuilder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddEnvironmentVariables(prefix: "DAB_");
                if (args.Length > 0)
                {
                    config.AddCommandLine(args);
                }
            });

            webBuilder.UseStartup<Startup>();
        }

        /// <summary>
        /// Configures the web host for in-memory scenarios.
        /// </summary>
        private static void ConfigureInMemoryWebHost(IWebHostBuilder webBuilder, string[] args)
        {
            Startup.MinimumLogLevel = LogLevel.Error;
            Startup.IsLogLevelOverriddenByCli = false;
            
            webBuilder.UseStartup<Startup>();
        }

        /// <summary>
        /// Creates an HttpClient from a host.
        /// Convenience method to avoid multiple method calls.
        /// </summary>
        /// <param name="host">The host with TestServer.</param>
        /// <returns>An HttpClient for the test server.</returns>
        public static HttpClient CreateClient(IHost host)
        {
            return host.GetTestServer().CreateClient();
        }
    }
}
