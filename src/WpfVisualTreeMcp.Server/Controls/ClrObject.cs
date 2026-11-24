using System.Text.Json;
using WpfVisualTreeMcp.Shared.Models;

namespace WpfVisualTreeMcp.Server.Controls;

/// <summary>A path-backed reference to a CLR object owned by a visual element. Indexed paths follow the current collection order.</summary>
public sealed class ClrObject(WpfElement root, string path)
{
    public string Path => path;

    public ClrObject Property(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Any(character => !char.IsLetterOrDigit(character) && character != '_'))
            throw new ArgumentException("A CLR property name is required.", nameof(name));
        return new ClrObject(root, string.IsNullOrEmpty(path) ? name : path + "." + name);
    }

    public ClrObject Item(int index)
    {
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
        return new ClrObject(root, path + "[" + index + "]");
    }

    public async Task<T> ReadObjectAsync<T>(string fields, Func<JsonElement, T> convert)
    {
        var value = (await root.ReadObjectAsync(path, fields)).Value;
        if (value.ValueKind == JsonValueKind.Undefined) throw new InvalidOperationException("Inspector returned no CLR object projection.");
        return convert(value);
    }

    public async Task<ClrObjectCollection<T>> ReadCollectionAsync<T>(string fields, Func<ClrObject, JsonElement, T> convert)
    {
        var envelope = await root.ReadCollectionAsync(path, fields);
        var isCollection = envelope.Kind == ClrReadKind.Collection;
        if (!isCollection) return new ClrObjectCollection<T>(false, false, []);
        var complete = envelope.Truncated == false && envelope.DeadlineReached == false;
        var items = (envelope.Items ?? throw new InvalidOperationException("Missing collection items."))
            .Select((item, index) => convert(Item(index), item.Clone())).ToArray();
        return new ClrObjectCollection<T>(true, complete, items);
    }
}

public sealed record ClrObjectCollection<T>(bool IsCollection, bool IsComplete, T[] Items);
