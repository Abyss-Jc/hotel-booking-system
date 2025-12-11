using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels;

/// <summary>
/// ViewModel simple para seleccionar un Asset desde un PropertyGrid.
/// La propiedad visible será AssetName (con lista desplegable) y se podrá obtener el AssetId seleccionado.
/// </summary>
public class SelectAssetViewModel : INotifyPropertyChanged
{
    private int _assetId;
    private string _assetName = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    [Browsable(false)]
    public int AssetId
    {
        get => _assetId;
        set => SetField(ref _assetId, value);
    }

    [Category("Selection")]
    [DisplayName("Asset")]
    [Description("Seleccione un asset de la lista.")]
    [TypeConverter(typeof(AssetConverter))]
    public string AssetName
    {
        get => _assetName;
        set => SetField(ref _assetName, value);
    }

    public SelectAssetViewModel() { }

    public SelectAssetViewModel(AssetDto? asset)
    {
        if (asset != null)
        {
            _assetId = asset.AssetId;
            _assetName = asset.AssetName;
        }
    }

    
    public AssetDto? GetSelectedAsset()
    {
        if (!string.IsNullOrWhiteSpace(AssetName))
        {
            return AssetConverter.Assets.FirstOrDefault(a => a.AssetName == AssetName);
        }

        return null;
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}


