namespace GourmetItinerary.Domain;

public class Activity
{
    public string Type { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public EnrichmentData EnrichmentData { get; set; }
}