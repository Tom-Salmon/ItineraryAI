namespace GourmetItinerary.Domain;

public class Day
{
    public int DayNumber { get; set; }
    public string Theme { get; set; }
    public List<Activity> Activities { get; set; }
}