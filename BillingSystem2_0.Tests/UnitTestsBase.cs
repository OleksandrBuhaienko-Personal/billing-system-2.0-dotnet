using System.Data;
using System.Reflection;

namespace BillingSystem2_0.Tests;

/// <summary>
/// Base class for unit tests providing dependency mocking and test instance creation.
/// </summary>
public abstract class UnitTestsBase
{
  private ConstructorInfo[]? _constructors;
  
  /// <summary>
  /// Gets the constructors of the test type.
  /// </summary>
  private ConstructorInfo[] Constructors => _constructors ??= _testType.GetConstructors();

  private Type[]? _allDependencyTypes;
  
  /// <summary>
  /// Gets all the dependency types used in the constructors of the test type.
  /// </summary>
  private Type[] AllDependencyTypes => _allDependencyTypes ??=
      Constructors
          .SelectMany(c => c.GetParameters())
          .Distinct()
          .Select(p => p.ParameterType)
          .ToArray();

  private readonly Dictionary<Type, object?> _dependencies = new();
  private object? _testInstance;
  private readonly Type _testType;

  /// <summary>
  /// Gets the test instance for the specified type.
  /// </summary>
  /// <typeparam name="T">Type of the test instance.</typeparam>
  /// <returns>Test instance.</returns>
  protected T GetTestInstance<T>() where T : class
  {
    return ((_testInstance ?? CreateTestInstance()) as T)!;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="UnitTestsBase"/> class.
  /// </summary>
  /// <param name="testType">Type of the test class.</param>
  protected UnitTestsBase(Type testType)
  {
    _testInstance = null;
    _testType = testType;
  }

  /// <summary>
  /// Gets the mock object of the specified dependency type.
  /// </summary>
  /// <typeparam name="TDependency">Type of the dependency.</typeparam>
  /// <returns>Mock of the dependency.</returns>
  /// <exception cref="InvalidConstraintException">
  /// Thrown when the dependency type is not found in the constructors.
  /// </exception>
  protected Mock<TDependency> Dependency<TDependency>() where TDependency : class
  {
    if (!AllDependencyTypes.Contains(typeof(TDependency)))
    {
      throw new InvalidConstraintException(
        $"{nameof(UnitTestsBase)}: Can't find dependency by type {typeof(TDependency).Name}" +
        $" in any constructors of type {_testType.Name}");
    }

    var dependencyType = typeof(TDependency);
    Mock<TDependency> dependency;
    if (_dependencies.ContainsKey(dependencyType))
    {
      dependency = (Mock<TDependency>)_dependencies[dependencyType]!;
    }
    else
    {
      dependency = (Mock<TDependency>)AddDependency(dependencyType);
    }

    return dependency;
  }

  /// <summary>
  /// Specifies the mock or instance of the dependency.
  /// </summary>
  /// <typeparam name="TDependency">Type of the dependency.</typeparam>
  /// <param name="dependency">Instance of the dependency.</param>
  /// <exception cref="InvalidConstraintException">
  /// Thrown when the dependency type is not found in the constructors.
  /// </exception>
  protected void Dependency<TDependency>(TDependency dependency)
  {
    if (!AllDependencyTypes.Contains(typeof(TDependency)))
    {
      throw new InvalidConstraintException(
        $"{nameof(UnitTestsBase)}: Can't specify dependency by type {typeof(TDependency).Name}" +
        $" because can't find it in any constructors of type {_testType.Name}");
    }

    AddDependency(typeof(TDependency), dependency);
  }

  /// <summary>
  /// Creates an instance of the test class with the specified dependency types.
  /// </summary>
  /// <param name="types">Optional types to create the test instance.</param>
  /// <returns>Test instance.</returns>
  /// <exception cref="TypeInitializationException">
  /// Thrown when the constructor with specified input parameters is not found.
  /// </exception>
  protected virtual object CreateTestInstance(params Type[]? types)
  {
    var type = _testType;
    var inputTypes = _dependencies.Keys.ToArray();
    inputTypes = inputTypes.Union(types ?? Type.EmptyTypes).ToArray();
    var constructor = GetConstructor(type, inputTypes);
    if (constructor == null)
    {
      throw new TypeInitializationException(type.FullName, new InvalidConstraintException(
          $"Can't find constructor of type {type.Name} with specified input parameters:" +
          $" {string.Join(",", inputTypes.Select(t => t.Name))}"));
    }

    var dependencyTypes = constructor.GetParameters().Select(p => p.ParameterType).ToArray();
    foreach (var dependencyType in dependencyTypes)
    {
      if (!_dependencies.ContainsKey(dependencyType))
      {
        AddDependency(dependencyType);
      }
    }

    var ctorParams = dependencyTypes.Select(d => GetMockObject(d, _dependencies[d]!)).ToArray();
    _testInstance = constructor.Invoke(ctorParams);

    return _testInstance;
  }

  private object AddDependency(Type dependencyType, object? dependency = null)
  {
    var dependencyMock = dependency ?? GetMock(dependencyType);
    _dependencies[dependencyType] = dependencyMock;

    return _dependencies[dependencyType]!;
  }

  private ConstructorInfo GetConstructor(Type type, Type[] paramTypes)
  {
    var constructor = Constructors.Length == 1
        ? Constructors[0]
        : Constructors
          .OrderBy(c => c.GetParameters().Length)
          .FirstOrDefault(c => HasAppropriateCtor(c, paramTypes));
    if (constructor == null)
    {
      throw new EntryPointNotFoundException($"Can't find constructor of {type.Name}");
    }

    return constructor;
  }

  private static bool HasAppropriateCtor(ConstructorInfo constructor, Type[] paramTypes)
  {
    var ctorParams = constructor.GetParameters().Select(p => p.ParameterType).ToArray();
    bool isAppropriateCtor = paramTypes.All(ctorParams.Contains);

    return isAppropriateCtor;
  }

  private readonly Dictionary<Type, ConstructorInfo> _mocks = new();
  private readonly Dictionary<Type, PropertyInfo> _mockObjects = new();

  private object GetMock(Type type)
  {
    if (!_mocks.ContainsKey(type))
    {
      var concreteMock = typeof(Mock<>).MakeGenericType(type);
      var ctor = concreteMock.GetConstructor(Type.EmptyTypes);
      _mocks[type] = ctor!;

      var objectProp = concreteMock
          .GetProperties()
          .FirstOrDefault(p => p.Name == nameof(Mock<object>.Object));
      _mockObjects.Add(type, objectProp!);
    }

    var mock = _mocks[type].Invoke(null);

    return mock;
  }

  private object? GetMockObject(Type type, object mock)
  {
    var obj = _mockObjects.TryGetValue(type, out var prop)
        ? prop.GetValue(mock)
        : mock;

    return obj;
  }
}
