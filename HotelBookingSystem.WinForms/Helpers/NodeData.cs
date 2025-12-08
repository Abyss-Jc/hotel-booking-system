namespace HotelBookingSystem.WinForms.Helpers;

public class NodeData //This class is used to store data in the TreeView nodes, such as the type of node and the associated object.
{
    public int Id { get; set; }
    public AdminNodeType Type { get; set; }
    public object? SourceObject { get; set; }
    public bool HasDummy { get; set; } = false;
}