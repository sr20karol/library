
using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace library.Architecture.Tests;

public class CleanArchitectureGuardTests
{
    private static readonly Assembly[] DomainAssemblies =
    [
        Assembly.Load("library.Loans.Domain"),
        Assembly.Load("library.Catalog.Domain"),
        Assembly.Load("library.Readers.Domain")
    ];

    private static readonly Assembly InfrastructureAssembly =
    Assembly.Load("library.Loans.Infrastructure");

    [Fact]
    public void Domain_Should_Not_Depend_On_Outer_Layers_Or_EntityFramework()
    {
        foreach (var assembly in DomainAssemblies)
        {
            TestResult result = Types.InAssembly(assembly)
                .ShouldNot()
                .HaveDependencyOnAny(
                    "library.Loans.Application",
                    "library.Loans.Infrastructure",
                    "library.Loans.Presentation",
                    "library.Catalog.Application",
                    "library.Catalog.Presentation",
                    "library.Readers.Application",
                    "library.Readers.Presentation",
                    "Microsoft.EntityFrameworkCore")
                .GetResult();

            Assert.True(
                result.IsSuccessful,
                $"Naruszenie w {assembly.GetName().Name}: " +
                $"{string.Join(", ", result.FailingTypeNames ?? [])}");
        }
    }


    [Fact]
    public void Domain_Types_Should_Not_Have_Public_Property_Setters()
    {
        var typesWithPublicSetters = DomainAssemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                !typeof(Exception).IsAssignableFrom(type) &&
                !type.Namespace!.Contains(".Events"))
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Where(property => property.SetMethod?.IsPublic == true)
            .Select(property => $"{property.DeclaringType?.Name}.{property.Name}")
            .ToList();

        Assert.Empty(typesWithPublicSetters);
    }



    [Fact]
    public void Domain_Exceptions_Should_Inherit_From_DomainException_And_Be_Sealed()
    {
        foreach (var assembly in DomainAssemblies)
        {
            var exceptionTypes = assembly.GetTypes()
                .Where(type =>
                    type.Namespace?.EndsWith(".Domain.Exceptions") == true &&
                    !type.IsAbstract);

            foreach (var exceptionType in exceptionTypes)
            {
                Assert.True(
                    typeof(Exception).IsAssignableFrom(exceptionType),
                    $"{exceptionType.Name} must be an exception.");

                Assert.True(
                    exceptionType.BaseType?.Name == "DomainException",
                    $"{exceptionType.Name} must inherit from DomainException.");

                Assert.True(
                    exceptionType.IsSealed,
                    $"{exceptionType.Name} must be sealed.");
            }
        }
    }



    [Fact]
    public void Infrastructure_Repositories_DbContext_And_Acl_Should_Not_Be_Public()
    {
        TestResult result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .HaveNameEndingWith("Repository")
            .Or()
            .HaveNameEndingWith("DbContext")
            .Or()
            .ResideInNamespaceMatching(@"\.Infrastructure\.Acl")
            .Should()
            .NotBePublic()
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Infrastructure implementation details must not be public: " +
            $"{string.Join(", ", result.FailingTypeNames ?? [])}");
    }


    [Fact]
    public void Domain_And_Application_Should_Not_Expose_Foreign_Dtos()
    {
        Assembly[] assemblies =
        [
            .. DomainAssemblies,
        Assembly.Load("library.Loans.Application"),
        Assembly.Load("library.Catalog.Application"),
        Assembly.Load("library.Readers.Application")
        ];

        var leakedForeignDtos = assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.Name.EndsWith("_DTO", StringComparison.Ordinal))
            .Select(type => type.FullName)
            .ToList();

        Assert.Empty(leakedForeignDtos);
    }



}
