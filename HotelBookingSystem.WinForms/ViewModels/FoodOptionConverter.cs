using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels
{
   
    /// <summary>
    /// TypeConverter for FoodOptionDto to provide a list of food options in a ComboBox.
    /// </summary>
    public class FoodOptionConverter : StringConverter
    {
        public static List<FoodOptionDto> FoodOptions { get; set; } = new();

        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context)
            => true;

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context)
            => true;

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context)
        {
            var names = FoodOptions.ConvertAll(fo => fo.OptionName);
            return new StandardValuesCollection(names);
        }
    }
}

