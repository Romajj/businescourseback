namespace businessKyrsBack.Extensions;

public static class ListExtensions
{
    public static T AddOrNot<T>(this List<T> translations, Func<T, bool> select)
        where T : new()
    {
        var courseTranslation = translations.FirstOrDefault(select);

        if (courseTranslation is not null)
            return courseTranslation;

        courseTranslation = new T();
        translations.Add(courseTranslation);

        return courseTranslation;
    }

    public static async Task<List<T>> Select<T, TRequest>(
        this List<TRequest> translations,
        List<T> items,
        Func<T, TRequest, bool> select,
        Func<T, TRequest, Task<T?>> map,
        T defaultValue
    )
        where T : ICloneable
    {
        var newModules = new List<T>();

        foreach (var requestModule in translations)
        {
            var module = items.FirstOrDefault(
                x => select(x, requestModule),
                (T)defaultValue.Clone()
            );

            var response = await map(module, requestModule);
            if (response is not null)
                newModules.Add(response);
        }

        return newModules;
    }
}
