namespace LogHub.Processing;

/// <summary>
/// Находит в сборке все классы, реализующие T, и создаёт их через конструктор без параметров.
/// Минус: связь «имя в конфигурации → класс» неявная, опечатку видно только при запуске.
/// </summary>
public static class PluginCatalog
{
    public static IReadOnlyList<T> Discover<T>() where T : class
    {
        var result = new List<T>();

        var types = typeof(T).Assembly.GetTypes()
            .Where(t => t.IsClass
                        && !t.IsAbstract
                        && typeof(T).IsAssignableFrom(t)
                        && t.GetConstructor(Type.EmptyTypes) is not null)
            .OrderBy(t => t.FullName, StringComparer.Ordinal);

        foreach (var type in types)
        {
            if (Activator.CreateInstance(type) is T instance)
            {
                result.Add(instance);
            }
        }

        return result;
    }
}
