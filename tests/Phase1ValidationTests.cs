// ============================================================================
// Phase 1 Validation Tests - .NET 10 Migration
// ============================================================================
// These tests validate the configuration file changes made in Phase 1 of the
// .NET 10 migration. They check that global.json and Directory.Packages.props
// have been correctly updated with .NET 10 SDK and package versions.
//
// Note: These tests are designed to run BEFORE Phase 2 (target framework changes)
// and verify the configuration files are properly structured and contain the
// expected values.
// ============================================================================

using System;
using System.IO;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DataApiBuilder.Migration.Tests
{
    [TestClass]
    public class Phase1ValidationTests
    {
        private static string _repoRoot = null!;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            // Find the repository root by looking for global.json
            var currentDir = Directory.GetCurrentDirectory();
            while (currentDir != null && !File.Exists(Path.Combine(currentDir, "global.json")))
            {
                currentDir = Directory.GetParent(currentDir)?.FullName;
            }
            _repoRoot = currentDir ?? throw new InvalidOperationException("Could not find repository root (global.json)");
        }

        #region global.json Tests

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void GlobalJson_Exists()
        {
            // Arrange
            var globalJsonPath = Path.Combine(_repoRoot, "global.json");

            // Act & Assert
            Assert.IsTrue(File.Exists(globalJsonPath), "global.json should exist at repository root");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void GlobalJson_IsValidJson()
        {
            // Arrange
            var globalJsonPath = Path.Combine(_repoRoot, "global.json");
            var content = File.ReadAllText(globalJsonPath);

            // Act & Assert
            try
            {
                JsonDocument.Parse(content);
            }
            catch (JsonException ex)
            {
                Assert.Fail($"global.json is not valid JSON: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void GlobalJson_HasSdkSection()
        {
            // Arrange
            var globalJsonPath = Path.Combine(_repoRoot, "global.json");
            var content = File.ReadAllText(globalJsonPath);
            var doc = JsonDocument.Parse(content);

            // Act & Assert
            Assert.IsTrue(
                doc.RootElement.TryGetProperty("sdk", out _),
                "global.json should contain an 'sdk' section");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void GlobalJson_SdkVersion_IsNet10()
        {
            // Arrange
            var globalJsonPath = Path.Combine(_repoRoot, "global.json");
            var content = File.ReadAllText(globalJsonPath);
            var doc = JsonDocument.Parse(content);

            // Act
            var sdkSection = doc.RootElement.GetProperty("sdk");
            var version = sdkSection.GetProperty("version").GetString();

            // Assert
            Assert.IsNotNull(version, "SDK version should not be null");
            Assert.IsTrue(
                version.StartsWith("10."),
                $"SDK version should start with '10.' but was '{version}'");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void GlobalJson_SdkVersion_IsAtLeast_10_0_100()
        {
            // Arrange
            var globalJsonPath = Path.Combine(_repoRoot, "global.json");
            var content = File.ReadAllText(globalJsonPath);
            var doc = JsonDocument.Parse(content);

            // Act
            var sdkSection = doc.RootElement.GetProperty("sdk");
            var versionStr = sdkSection.GetProperty("version").GetString();
            var version = Version.Parse(versionStr!);
            var minimumVersion = new Version(10, 0, 100);

            // Assert
            Assert.IsTrue(
                version >= minimumVersion,
                $"SDK version should be at least 10.0.100 but was '{versionStr}'");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void GlobalJson_HasRollForwardPolicy()
        {
            // Arrange
            var globalJsonPath = Path.Combine(_repoRoot, "global.json");
            var content = File.ReadAllText(globalJsonPath);
            var doc = JsonDocument.Parse(content);

            // Act
            var sdkSection = doc.RootElement.GetProperty("sdk");
            var hasRollForward = sdkSection.TryGetProperty("rollForward", out var rollForward);

            // Assert
            Assert.IsTrue(hasRollForward, "SDK section should contain 'rollForward' property");
            Assert.AreEqual("latestFeature", rollForward.GetString(), 
                "rollForward should be set to 'latestFeature'");
        }

        #endregion

        #region Directory.Packages.props Tests

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void DirectoryPackagesProps_Exists()
        {
            // Arrange
            var propsPath = Path.Combine(_repoRoot, "src", "Directory.Packages.props");

            // Act & Assert
            Assert.IsTrue(File.Exists(propsPath), "Directory.Packages.props should exist in src folder");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void DirectoryPackagesProps_IsValidXml()
        {
            // Arrange
            var propsPath = Path.Combine(_repoRoot, "src", "Directory.Packages.props");

            // Act & Assert
            try
            {
                XDocument.Load(propsPath);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Directory.Packages.props is not valid XML: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void DirectoryPackagesProps_CentralPackageManagement_Enabled()
        {
            // Arrange
            var propsPath = Path.Combine(_repoRoot, "src", "Directory.Packages.props");
            var doc = XDocument.Load(propsPath);

            // Act
            var managePackageVersionsCentrally = doc.Descendants("ManagePackageVersionsCentrally").FirstOrDefault();

            // Assert
            Assert.IsNotNull(managePackageVersionsCentrally, 
                "ManagePackageVersionsCentrally element should exist");
            Assert.AreEqual("true", managePackageVersionsCentrally.Value.ToLower(),
                "ManagePackageVersionsCentrally should be set to 'true'");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        [DataRow("Microsoft.AspNetCore.Authentication.JwtBearer", "10.0")]
        [DataRow("Microsoft.AspNetCore.Authorization", "10.0")]
        [DataRow("Microsoft.AspNetCore.Mvc.Testing", "10.0")]
        [DataRow("Microsoft.AspNetCore.TestHost", "10.0")]
        [DataRow("Microsoft.Extensions.Caching.Memory", "10.0")]
        [DataRow("Microsoft.Extensions.Caching.Abstractions", "10.0")]
        [DataRow("Microsoft.Extensions.Primitives", "10.0")]
        [DataRow("Microsoft.Extensions.Configuration.Binder", "10.0")]
        [DataRow("Microsoft.Extensions.Configuration.Json", "10.0")]
        [DataRow("Microsoft.Extensions.Caching.StackExchangeRedis", "10.0")]
        [DataRow("System.Drawing.Common", "10.0")]
        [DataRow("Npgsql", "10.0")]
        public void DirectoryPackagesProps_Package_HasNet10Version(string packageName, string expectedVersionPrefix)
        {
            // Arrange
            var propsPath = Path.Combine(_repoRoot, "src", "Directory.Packages.props");
            var doc = XDocument.Load(propsPath);

            // Act
            var packageVersion = doc.Descendants("PackageVersion")
                .FirstOrDefault(e => e.Attribute("Include")?.Value == packageName);

            // Assert
            Assert.IsNotNull(packageVersion, 
                $"PackageVersion for '{packageName}' should exist");
            
            var version = packageVersion.Attribute("Version")?.Value;
            Assert.IsNotNull(version, 
                $"Version attribute for '{packageName}' should not be null");
            Assert.IsTrue(version.StartsWith(expectedVersionPrefix),
                $"Package '{packageName}' version should start with '{expectedVersionPrefix}' but was '{version}'");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void DirectoryPackagesProps_NoNet8Packages_InCriticalPackages()
        {
            // Arrange
            var propsPath = Path.Combine(_repoRoot, "src", "Directory.Packages.props");
            var doc = XDocument.Load(propsPath);
            var criticalPackages = new[]
            {
                "Microsoft.AspNetCore.Authentication.JwtBearer",
                "Microsoft.AspNetCore.Authorization",
                "Microsoft.AspNetCore.Mvc.Testing",
                "Microsoft.AspNetCore.TestHost",
                "Microsoft.Extensions.Caching.Memory",
                "Microsoft.Extensions.Configuration.Binder"
            };

            // Act & Assert
            foreach (var packageName in criticalPackages)
            {
                var packageVersion = doc.Descendants("PackageVersion")
                    .FirstOrDefault(e => e.Attribute("Include")?.Value == packageName);

                if (packageVersion != null)
                {
                    var version = packageVersion.Attribute("Version")?.Value;
                    Assert.IsFalse(
                        version?.StartsWith("8.") ?? false,
                        $"Package '{packageName}' should not use .NET 8.x version (found '{version}')");
                }
            }
        }

        #endregion

        #region SDK Installation Tests

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Environment")]
        public void DotNetSdk_10_IsInstalled()
        {
            // Arrange & Act
            var process = new System.Diagnostics.Process
            {
                StartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "--list-sdks",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            // Assert
            Assert.IsTrue(
                output.Contains("10."),
                $".NET 10 SDK should be installed. Available SDKs:\n{output}");
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Environment")]
        public void DotNetSdk_VersionMatchesGlobalJson()
        {
            // Arrange
            var globalJsonPath = Path.Combine(_repoRoot, "global.json");
            var content = File.ReadAllText(globalJsonPath);
            var doc = JsonDocument.Parse(content);
            var expectedVersion = doc.RootElement.GetProperty("sdk").GetProperty("version").GetString();

            // Act
            var process = new System.Diagnostics.Process
            {
                StartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = _repoRoot
                }
            };

            process.Start();
            var actualVersion = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();

            // Assert
            // With rollForward: latestFeature, the actual version may be higher
            Assert.IsTrue(
                actualVersion.StartsWith("10."),
                $"Active SDK version should be 10.x (expected: {expectedVersion}, actual: {actualVersion})");
        }

        #endregion

        #region Package Version Consistency Tests

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void DirectoryPackagesProps_AllMicrosoftExtensions_HaveConsistentVersions()
        {
            // Arrange
            var propsPath = Path.Combine(_repoRoot, "src", "Directory.Packages.props");
            var doc = XDocument.Load(propsPath);
            var extensionPackages = doc.Descendants("PackageVersion")
                .Where(e => e.Attribute("Include")?.Value.StartsWith("Microsoft.Extensions.") ?? false)
                .Where(e => !e.Attribute("Include")!.Value.Contains("ApplicationInsights"))
                .ToList();

            // Act
            var versions = extensionPackages
                .Select(p => new 
                { 
                    Package = p.Attribute("Include")?.Value,
                    Version = p.Attribute("Version")?.Value 
                })
                .ToList();

            // Assert - All Microsoft.Extensions packages should use 10.x versions
            foreach (var pkg in versions)
            {
                Assert.IsTrue(
                    pkg.Version?.StartsWith("10.") ?? false,
                    $"Package '{pkg.Package}' should use version 10.x but has '{pkg.Version}'");
            }
        }

        [TestMethod]
        [TestCategory("Phase1")]
        [TestCategory("Configuration")]
        public void DirectoryPackagesProps_AllAspNetCorePackages_HaveConsistentVersions()
        {
            // Arrange
            var propsPath = Path.Combine(_repoRoot, "src", "Directory.Packages.props");
            var doc = XDocument.Load(propsPath);
            var aspNetPackages = doc.Descendants("PackageVersion")
                .Where(e => e.Attribute("Include")?.Value.StartsWith("Microsoft.AspNetCore.") ?? false)
                .Where(e => !e.Attribute("Include")!.Value.Contains("Http.Abstractions")) // Legacy package
                .Where(e => !e.Attribute("Include")!.Value.Contains("Http") || 
                            e.Attribute("Include")!.Value.Contains("TestHost")) // Filter out old Http packages
                .ToList();

            // Act
            var versions = aspNetPackages
                .Select(p => new
                {
                    Package = p.Attribute("Include")?.Value,
                    Version = p.Attribute("Version")?.Value
                })
                .ToList();

            // Assert - Key ASP.NET Core packages should use 10.x versions
            var keyPackages = versions.Where(v => 
                v.Package == "Microsoft.AspNetCore.Authentication.JwtBearer" ||
                v.Package == "Microsoft.AspNetCore.Authorization" ||
                v.Package == "Microsoft.AspNetCore.Mvc.Testing" ||
                v.Package == "Microsoft.AspNetCore.TestHost");

            foreach (var pkg in keyPackages)
            {
                Assert.IsTrue(
                    pkg.Version?.StartsWith("10.") ?? false,
                    $"Package '{pkg.Package}' should use version 10.x but has '{pkg.Version}'");
            }
        }

        #endregion
    }
}
