// ============================================================================
// Task 2 Validation Tests - Test Infrastructure
// ============================================================================
// These tests validate the new test infrastructure classes created in Task 2:
// - DataApiBuilderWebApplicationFactory
// - TestServerFactory
// - TestHostExtensions
// ============================================================================

using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Azure.DataApiBuilder.Service.Tests.TestInfrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DataApiBuilder.Task2.Tests
{
    [TestClass]
    public class TestInfrastructureTests
    {
        #region DataApiBuilderWebApplicationFactory Tests

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void DataApiBuilderWebApplicationFactory_Exists()
        {
            // Arrange & Act
            var type = typeof(DataApiBuilderWebApplicationFactory);

            // Assert
            Assert.IsNotNull(type, "DataApiBuilderWebApplicationFactory should exist");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void DataApiBuilderWebApplicationFactory_InheritsFromWebApplicationFactory()
        {
            // Arrange & Act
            var type = typeof(DataApiBuilderWebApplicationFactory);
            var baseType = type.BaseType;

            // Assert
            Assert.IsNotNull(baseType);
            Assert.IsTrue(
                baseType.IsGenericType && 
                baseType.GetGenericTypeDefinition() == typeof(WebApplicationFactory<>),
                "DataApiBuilderWebApplicationFactory should inherit from WebApplicationFactory<Program>");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void DataApiBuilderWebApplicationFactory_HasFluentConfigMethods()
        {
            // Arrange
            var type = typeof(DataApiBuilderWebApplicationFactory);

            // Act
            var withConfigFile = type.GetMethod("WithConfigFile");
            var withCommandLineArgs = type.GetMethod("WithCommandLineArgs");
            var withServiceOverride = type.GetMethod("WithServiceOverride");
            var withWebHostOverride = type.GetMethod("WithWebHostOverride");

            // Assert
            Assert.IsNotNull(withConfigFile, "Should have WithConfigFile method");
            Assert.IsNotNull(withCommandLineArgs, "Should have WithCommandLineArgs method");
            Assert.IsNotNull(withServiceOverride, "Should have WithServiceOverride method");
            Assert.IsNotNull(withWebHostOverride, "Should have WithWebHostOverride method");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void DataApiBuilderWebApplicationFactory_FluentMethodsReturnSelf()
        {
            // Arrange
            var type = typeof(DataApiBuilderWebApplicationFactory);

            // Act & Assert - All fluent methods should return the factory type for chaining
            var withConfigFile = type.GetMethod("WithConfigFile");
            Assert.AreEqual(type, withConfigFile?.ReturnType, 
                "WithConfigFile should return DataApiBuilderWebApplicationFactory for chaining");

            var withCommandLineArgs = type.GetMethod("WithCommandLineArgs");
            Assert.AreEqual(type, withCommandLineArgs?.ReturnType,
                "WithCommandLineArgs should return DataApiBuilderWebApplicationFactory for chaining");

            var withServiceOverride = type.GetMethod("WithServiceOverride");
            Assert.AreEqual(type, withServiceOverride?.ReturnType,
                "WithServiceOverride should return DataApiBuilderWebApplicationFactory for chaining");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void DataApiBuilderWebApplicationFactory_CanBeInstantiated()
        {
            // Act & Assert - should not throw
            var factory = new DataApiBuilderWebApplicationFactory();
            Assert.IsNotNull(factory);
        }

        #endregion

        #region TestServerFactory Tests

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestServerFactory_Exists()
        {
            // Arrange & Act
            var type = typeof(TestServerFactory);

            // Assert
            Assert.IsNotNull(type, "TestServerFactory should exist");
            Assert.IsTrue(type.IsClass, "TestServerFactory should be a class");
            Assert.IsTrue(type.IsAbstract && type.IsSealed, "TestServerFactory should be static");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestServerFactory_HasCreateTestServerAsyncMethod()
        {
            // Arrange
            var type = typeof(TestServerFactory);

            // Act
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(m => m.Name == "CreateTestServerAsync")
                .ToList();

            // Assert
            Assert.IsTrue(methods.Count > 0, "TestServerFactory should have CreateTestServerAsync method");
            Assert.IsTrue(methods.All(m => m.ReturnType == typeof(Task<IHost>)),
                "CreateTestServerAsync should return Task<IHost>");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestServerFactory_HasCreateInMemoryTestServerAsyncMethod()
        {
            // Arrange
            var type = typeof(TestServerFactory);

            // Act
            var method = type.GetMethod("CreateInMemoryTestServerAsync", 
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(string[]) },
                null);

            // Assert
            Assert.IsNotNull(method, "TestServerFactory should have CreateInMemoryTestServerAsync method");
            Assert.AreEqual(typeof(Task<IHost>), method.ReturnType,
                "CreateInMemoryTestServerAsync should return Task<IHost>");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestServerFactory_HasCreateTestHostBuilderMethod()
        {
            // Arrange
            var type = typeof(TestServerFactory);

            // Act
            var method = type.GetMethod("CreateTestHostBuilder", BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(method, "TestServerFactory should have CreateTestHostBuilder method");
            Assert.AreEqual(typeof(IHostBuilder), method.ReturnType,
                "CreateTestHostBuilder should return IHostBuilder");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestServerFactory_HasCreateClientMethod()
        {
            // Arrange
            var type = typeof(TestServerFactory);

            // Act
            var method = type.GetMethod("CreateClient", BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(method, "TestServerFactory should have CreateClient method");
            Assert.AreEqual(typeof(System.Net.Http.HttpClient), method.ReturnType,
                "CreateClient should return HttpClient");
        }

        #endregion

        #region TestHostExtensions Tests

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestHostExtensions_Exists()
        {
            // Arrange & Act
            var type = typeof(TestHostExtensions);

            // Assert
            Assert.IsNotNull(type, "TestHostExtensions should exist");
            Assert.IsTrue(type.IsClass, "TestHostExtensions should be a class");
            Assert.IsTrue(type.IsAbstract && type.IsSealed, "TestHostExtensions should be static");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestHostExtensions_HasCreateTestClientMethod()
        {
            // Arrange
            var type = typeof(TestHostExtensions);

            // Act
            var method = type.GetMethod("CreateTestClient", BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(method, "TestHostExtensions should have CreateTestClient extension method");
            
            // Verify it's an extension method (first parameter has 'this' modifier)
            var parameters = method.GetParameters();
            Assert.IsTrue(parameters.Length > 0, "Should have at least one parameter");
            Assert.AreEqual(typeof(IHost), parameters[0].ParameterType,
                "First parameter should be IHost (the 'this' parameter)");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestHostExtensions_HasGetTestServerFromHostMethod()
        {
            // Arrange
            var type = typeof(TestHostExtensions);

            // Act
            var method = type.GetMethod("GetTestServerFromHost", BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(method, "TestHostExtensions should have GetTestServerFromHost extension method");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestHostExtensions_HasCreateTestHostAsyncMethod()
        {
            // Arrange
            var type = typeof(TestHostExtensions);

            // Act
            var method = type.GetMethod("CreateTestHostAsync", BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(method, "TestHostExtensions should have CreateTestHostAsync method");
            Assert.AreEqual(typeof(Task<IHost>), method.ReturnType,
                "CreateTestHostAsync should return Task<IHost>");
        }

        #endregion

        #region Integration Tests

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestServerFactory_CreateTestHostBuilder_ReturnsValidBuilder()
        {
            // Arrange & Act
            var builder = TestServerFactory.CreateTestHostBuilder(Array.Empty<string>());

            // Assert
            Assert.IsNotNull(builder, "CreateTestHostBuilder should return a valid IHostBuilder");
        }

        [TestMethod]
        [TestCategory("Task2")]
        [TestCategory("TestInfrastructure")]
        public void TestServerFactory_CreateInMemoryHostBuilder_ReturnsValidBuilder()
        {
            // Arrange & Act
            var builder = TestServerFactory.CreateInMemoryHostBuilder(Array.Empty<string>());

            // Assert
            Assert.IsNotNull(builder, "CreateInMemoryHostBuilder should return a valid IHostBuilder");
        }

        #endregion
    }
}
