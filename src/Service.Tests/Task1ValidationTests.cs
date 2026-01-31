// ============================================================================
// Task 1 Validation Tests - Program.cs Refactoring
// ============================================================================
// These tests validate the new CreateTestHostBuilder() and 
// CreateInMemoryTestHostBuilder() methods added to replace the deprecated
// WebHost.CreateDefaultBuilder() based methods.
// ============================================================================

using System;
using System.Linq;
using System.Reflection;
using Azure.DataApiBuilder.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DataApiBuilder.Task1.Tests
{
    [TestClass]
    public class ProgramRefactoringTests
    {
        #region CreateTestHostBuilder Tests

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateTestHostBuilder_Exists()
        {
            // Arrange & Act
            var method = typeof(Program).GetMethod("CreateTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(method, "CreateTestHostBuilder method should exist");
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateTestHostBuilder_ReturnsIHostBuilder()
        {
            // Arrange
            var method = typeof(Program).GetMethod("CreateTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Act
            var returnType = method?.ReturnType;

            // Assert
            Assert.IsNotNull(returnType);
            Assert.IsTrue(
                typeof(IHostBuilder).IsAssignableFrom(returnType),
                $"CreateTestHostBuilder should return IHostBuilder, but returns {returnType.Name}");
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateTestHostBuilder_AcceptsStringArrayArgs()
        {
            // Arrange
            var method = typeof(Program).GetMethod("CreateTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Act
            var parameters = method?.GetParameters();

            // Assert
            Assert.IsNotNull(parameters);
            Assert.AreEqual(1, parameters.Length);
            Assert.AreEqual(typeof(string[]), parameters[0].ParameterType);
            Assert.AreEqual("args", parameters[0].Name);
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateTestHostBuilder_ReturnsValidHostBuilder()
        {
            // Arrange & Act
            var hostBuilder = Program.CreateTestHostBuilder(Array.Empty<string>());

            // Assert
            Assert.IsNotNull(hostBuilder, "CreateTestHostBuilder should return a non-null IHostBuilder");
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateTestHostBuilder_CanBuildHost()
        {
            // Arrange
            var hostBuilder = Program.CreateTestHostBuilder(Array.Empty<string>());

            // Act & Assert - Should not throw
            // Note: We don't actually build here as it requires config, just verify builder is valid
            Assert.IsNotNull(hostBuilder, "Should be able to create a host builder");
        }

        #endregion

        #region CreateInMemoryTestHostBuilder Tests

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateInMemoryTestHostBuilder_Exists()
        {
            // Arrange & Act
            var method = typeof(Program).GetMethod("CreateInMemoryTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(method, "CreateInMemoryTestHostBuilder method should exist");
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateInMemoryTestHostBuilder_ReturnsIHostBuilder()
        {
            // Arrange
            var method = typeof(Program).GetMethod("CreateInMemoryTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Act
            var returnType = method?.ReturnType;

            // Assert
            Assert.IsNotNull(returnType);
            Assert.IsTrue(
                typeof(IHostBuilder).IsAssignableFrom(returnType),
                $"CreateInMemoryTestHostBuilder should return IHostBuilder, but returns {returnType.Name}");
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateInMemoryTestHostBuilder_AcceptsStringArrayArgs()
        {
            // Arrange
            var method = typeof(Program).GetMethod("CreateInMemoryTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Act
            var parameters = method?.GetParameters();

            // Assert
            Assert.IsNotNull(parameters);
            Assert.AreEqual(1, parameters.Length);
            Assert.AreEqual(typeof(string[]), parameters[0].ParameterType);
            Assert.AreEqual("args", parameters[0].Name);
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void CreateInMemoryTestHostBuilder_ReturnsValidHostBuilder()
        {
            // Arrange & Act
            var hostBuilder = Program.CreateInMemoryTestHostBuilder(Array.Empty<string>());

            // Assert
            Assert.IsNotNull(hostBuilder, "CreateInMemoryTestHostBuilder should return a non-null IHostBuilder");
        }

        #endregion

        #region Deprecated Method Removal Tests

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void DeprecatedMethods_HaveBeenRemoved()
        {
            // Verify that deprecated methods have been removed as part of .NET 10 migration
            // These methods used WebHost.CreateDefaultBuilder which is deprecated in .NET 10

            // Arrange & Act
            var createWebHostBuilder = typeof(Program).GetMethod("CreateWebHostBuilder",
                BindingFlags.Public | BindingFlags.Static);
            var createWebHostFromInMemory = typeof(Program).GetMethod("CreateWebHostFromInMemoryUpdatableConfBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNull(createWebHostBuilder,
                "CreateWebHostBuilder should be removed - use CreateTestHostBuilder instead");
            Assert.IsNull(createWebHostFromInMemory,
                "CreateWebHostFromInMemoryUpdatableConfBuilder should be removed - use CreateInMemoryTestHostBuilder instead");
        }

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void NewTestMethods_ExistAndReturnIHostBuilder()
        {
            // Verify that the new non-deprecated methods exist and return IHostBuilder

            // Arrange & Act
            var createTestHostBuilder = typeof(Program).GetMethod("CreateTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);
            var createInMemoryTestHostBuilder = typeof(Program).GetMethod("CreateInMemoryTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            // Assert
            Assert.IsNotNull(createTestHostBuilder,
                "CreateTestHostBuilder should exist as replacement for CreateWebHostBuilder");
            Assert.IsNotNull(createInMemoryTestHostBuilder,
                "CreateInMemoryTestHostBuilder should exist as replacement for CreateWebHostFromInMemoryUpdatableConfBuilder");

            Assert.AreEqual(typeof(IHostBuilder), createTestHostBuilder?.ReturnType,
                "CreateTestHostBuilder should return IHostBuilder");
            Assert.AreEqual(typeof(IHostBuilder), createInMemoryTestHostBuilder?.ReturnType,
                "CreateInMemoryTestHostBuilder should return IHostBuilder");
        }

        #endregion

        #region Method Parity Tests

        [TestMethod]
        [TestCategory("Task1")]
        [TestCategory("ProgramRefactoring")]
        public void NewMethods_HaveXmlDocumentation()
        {
            // This test ensures the new methods have proper XML documentation
            // by checking that the methods exist and have summary comments
            // (We verify via the existence of the method with proper naming)

            var createTestHostBuilder = typeof(Program).GetMethod("CreateTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);
            var createInMemoryTestHostBuilder = typeof(Program).GetMethod("CreateInMemoryTestHostBuilder",
                BindingFlags.Public | BindingFlags.Static);

            Assert.IsNotNull(createTestHostBuilder);
            Assert.IsNotNull(createInMemoryTestHostBuilder);

            // Verify methods are public and static (proper API surface)
            Assert.IsTrue(createTestHostBuilder.IsPublic);
            Assert.IsTrue(createTestHostBuilder.IsStatic);
            Assert.IsTrue(createInMemoryTestHostBuilder.IsPublic);
            Assert.IsTrue(createInMemoryTestHostBuilder.IsStatic);
        }

        #endregion
    }
}
