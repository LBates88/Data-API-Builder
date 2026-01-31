// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using Azure.DataApiBuilder.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Azure.DataApiBuilder.Service.Tests.TestInfrastructure
{
    /// <summary>
    /// Custom WebApplicationFactory for Data API Builder integration tests.
    /// This factory provides a standardized way to create test servers using the
    /// modern, non-deprecated WebApplicationFactory pattern instead of the
    /// deprecated TestServer(IWebHostBuilder) pattern.
    /// 
    /// Usage:
    /// <code>
    /// var factory = new DataApiBuilderWebApplicationFactory();
    /// var client = factory.CreateClient();
    /// var response = await client.GetAsync("/api/endpoint");
    /// </code>
    /// 
    /// Or with customization:
    /// <code>
    /// var factory = new DataApiBuilderWebApplicationFactory()
    ///     .WithConfigFile("custom-config.json")
    ///     .WithServiceOverride(services => services.AddSingleton&lt;IMyService, MockService&gt;());
    /// var client = factory.CreateClient();
    /// </code>
    /// </summary>
    public class DataApiBuilderWebApplicationFactory : WebApplicationFactory<Program>
    {
        private string? _configFilePath;
        private Action<IServiceCollection>? _serviceOverrides;
        private Action<IWebHostBuilder>? _webHostOverrides;
        private string[]? _commandLineArgs;
        private bool _useInMemoryConfig;

        /// <summary>
        /// Creates a new instance of the DataApiBuilderWebApplicationFactory.
        /// </summary>
        public DataApiBuilderWebApplicationFactory()
        {
        }

        /// <summary>
        /// Gets the TestServer instance. Use this when you need direct access to 
        /// server.Services for dependency injection or other server-level operations.
        /// </summary>
        public TestServer TestServer => Server;

        /// <summary>
        /// Configures the factory to use a specific configuration file.
        /// </summary>
        /// <param name="configFilePath">Path to the DAB configuration file.</param>
        /// <returns>This factory instance for method chaining.</returns>
        public DataApiBuilderWebApplicationFactory WithConfigFile(string configFilePath)
        {
            _configFilePath = configFilePath;
            return this;
        }

        /// <summary>
        /// Configures the factory with command line arguments.
        /// </summary>
        /// <param name="args">Command line arguments to pass to the host.</param>
        /// <returns>This factory instance for method chaining.</returns>
        public DataApiBuilderWebApplicationFactory WithCommandLineArgs(params string[] args)
        {
            _commandLineArgs = args;
            return this;
        }

        /// <summary>
        /// Configures the factory with service overrides for dependency injection.
        /// Use this to replace services with mocks or test doubles.
        /// </summary>
        /// <param name="configureServices">Action to configure services.</param>
        /// <returns>This factory instance for method chaining.</returns>
        public DataApiBuilderWebApplicationFactory WithServiceOverride(Action<IServiceCollection> configureServices)
        {
            _serviceOverrides = configureServices;
            return this;
        }

        /// <summary>
        /// Configures the factory with web host overrides.
        /// Use this for advanced web host configuration.
        /// </summary>
        /// <param name="configureWebHost">Action to configure the web host builder.</param>
        /// <returns>This factory instance for method chaining.</returns>
        public DataApiBuilderWebApplicationFactory WithWebHostOverride(Action<IWebHostBuilder> configureWebHost)
        {
            _webHostOverrides = configureWebHost;
            return this;
        }

        /// <summary>
        /// Configures the factory for in-memory updateable configuration mode.
        /// This is the equivalent of the deprecated CreateWebHostFromInMemoryUpdatableConfBuilder.
        /// </summary>
        /// <returns>This factory instance for method chaining.</returns>
        public DataApiBuilderWebApplicationFactory WithInMemoryConfig()
        {
            _useInMemoryConfig = true;
            return this;
        }

        /// <summary>
        /// Configures the web host for testing.
        /// This method is called by the WebApplicationFactory infrastructure.
        /// </summary>
        /// <param name="builder">The web host builder to configure.</param>
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Set up environment for testing
            builder.UseEnvironment("Testing");

            // Configure app settings
            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Remove default configuration sources if needed
                config.Sources.Clear();

                // Add test-specific configuration
                config.AddInMemoryCollection(new[]
                {
                    new KeyValuePair<string, string?>("ASPNETCORE_ENVIRONMENT", "Testing")
                });

                // Add config file if specified
                if (!string.IsNullOrEmpty(_configFilePath) && File.Exists(_configFilePath))
                {
                    config.AddJsonFile(_configFilePath, optional: true);
                }

                // Add environment variables
                config.AddEnvironmentVariables();

                // Add command line args if specified
                if (_commandLineArgs?.Length > 0)
                {
                    config.AddCommandLine(_commandLineArgs);
                }
            });

            // Apply service overrides
            if (_serviceOverrides != null)
            {
                builder.ConfigureServices(_serviceOverrides);
            }

            // Apply web host overrides
            _webHostOverrides?.Invoke(builder);
        }

        /// <summary>
        /// Creates a host builder for testing.
        /// This override uses the new non-deprecated CreateTestHostBuilder method.
        /// </summary>
        /// <returns>An IHostBuilder configured for testing.</returns>
        protected override IHostBuilder? CreateHostBuilder()
        {
            // Use the appropriate non-deprecated method from Program.cs
            if (_useInMemoryConfig)
            {
                return Program.CreateInMemoryTestHostBuilder(_commandLineArgs ?? Array.Empty<string>());
            }
            return Program.CreateTestHostBuilder(_commandLineArgs ?? Array.Empty<string>());
        }
    }

    /// <summary>
    /// Extension methods to help create TestServer instances from IHostBuilder
    /// without using the deprecated TestServer(IWebHostBuilder) constructor.
    /// </summary>
    public static class TestHostExtensions
    {
        /// <summary>
        /// Creates an HttpClient from an IHost that has been configured with UseTestServer().
        /// </summary>
        /// <param name="host">The host configured with UseTestServer().</param>
        /// <returns>An HttpClient that can make requests to the test server.</returns>
        public static System.Net.Http.HttpClient CreateTestClient(this IHost host)
        {
            var server = host.GetTestServer();
            return server.CreateClient();
        }

        /// <summary>
        /// Gets the TestServer from an IHost.
        /// Requires that the host was configured with UseTestServer().
        /// </summary>
        /// <param name="host">The host configured with UseTestServer().</param>
        /// <returns>The TestServer instance.</returns>
        public static TestServer GetTestServerFromHost(this IHost host)
        {
            return host.GetTestServer();
        }

        /// <summary>
        /// Creates a configured IHost for testing using the new non-deprecated pattern.
        /// This is a helper method that wraps the common pattern of creating a test host.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <param name="configureHost">Optional action to configure the host builder.</param>
        /// <returns>A started IHost configured for testing.</returns>
        public static async System.Threading.Tasks.Task<IHost> CreateTestHostAsync(
            string[] args,
            Action<IHostBuilder>? configureHost = null)
        {
            var hostBuilder = new HostBuilder()
                .ConfigureWebHost(webBuilder =>
                {
                    webBuilder.UseTestServer();
                    webBuilder.UseStartup<Startup>();
                });

            configureHost?.Invoke(hostBuilder);

            var host = hostBuilder.Build();
            await host.StartAsync();
            return host;
        }

        /// <summary>
        /// Creates an IHostBuilder configured for testing with the application's services.
        /// This method provides a bridge between the old TestServer(IWebHostBuilder) pattern
        /// and the new IHostBuilder pattern.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        /// <returns>An IHostBuilder configured with TestServer.</returns>
        public static IHostBuilder CreateTestServerHostBuilder(string[] args)
        {
            return new HostBuilder()
                .ConfigureWebHost(webBuilder =>
                {
                    webBuilder.UseTestServer();
                    
                    // Copy configuration from Program.CreateTestHostBuilder
                    Startup.MinimumLogLevel = Microsoft.Extensions.Logging.LogLevel.Error;
                    Startup.IsLogLevelOverriddenByCli = false;
                    
                    webBuilder.UseStartup<Startup>();
                });
        }
    }
}
