namespace HotelBookingSystem.WinForms.ViewModels;

using System.ComponentModel;
using System.Runtime.CompilerServices;

public class CreateFloorViewModel : INotifyPropertyChanged
{
    private string _description = string.Empty;
   

    public event PropertyChangedEventHandler? PropertyChanged;

    [Category("General")]
    [DisplayName("Description")]
    [Description("Short description for the floor (editable).")]
    public string Description
    {
        get => _description;
        set => SetField(ref _description, value);
    }
    
    

    public CreateFloorViewModel() { }
    
    
    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}