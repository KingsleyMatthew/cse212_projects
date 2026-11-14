public class FeatureCollection
{
    // The JSON has a "features" array, and each feature holds a "properties" object.
    // The property names match the JSON keys (the deserializer ignores upper/lower case).
    public Feature[] Features { get; set; }
}

public class Feature
{
    public FeatureProperties Properties { get; set; }
}

public class FeatureProperties
{
    public string Place { get; set; }

    // double? because some earthquakes have a null magnitude
    public double? Mag { get; set; }
}