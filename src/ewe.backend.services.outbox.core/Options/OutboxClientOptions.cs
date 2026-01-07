namespace ewe.backend.services.outbox.core.Options;

public class OutboxClientOptions
{
    public SerializationOptions Serialization { get; set; }

    public OutboxClientOptions()
    {
        Serialization = new SerializationOptions();
    }
}

public class SerializationOptions
{
    public bool UseSchemaRegistry { get; set; }
    public string SchemaUrl { get; set; } = default!;
}