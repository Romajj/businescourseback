using System.Text.Json;

namespace businessKyrsBack.Database.Entities;

public class BaseEntity : ICloneable
{
    private string _id = Guid.NewGuid().ToString();

    public string Id
    {
        get => _id;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _id = Guid.NewGuid().ToString();
                return;
            }

            _id = value;
        }
    }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public object Clone()
    {
        string json = JsonSerializer.Serialize(this);

        var clone = JsonSerializer.Deserialize(json, GetType())!;
        if (clone is BaseEntity cloneNew)
            cloneNew.Id = "";

        return clone;
    }
}
