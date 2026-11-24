using BillingSystem2_0.Tests;

namespace Ts.Finance.UnitTests;

/// <summary>
/// Base class for unit tests providing dependency mocking and test instance creation.
/// </summary>
/// <typeparam name="T">The type of the class being tested.</typeparam>
public abstract class UnitTestsBase<T>() : UnitTestsBase(typeof(T)) where T : class
{
  /// <summary>
  /// Gets the strongly typed test instance.
  /// </summary>
  protected T TestInstance => GetTestInstance<T>();
}
