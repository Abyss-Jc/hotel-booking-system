using System.Collections.Generic;
using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels
{
    public class AssetConverter : StringConverter
    {
       
        public static List<AssetDto> Assets { get; set; } = new();

        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context)
            => true;

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context)
            => true;

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context)
        {
            var names = Assets.ConvertAll(a => a.AssetName);
            return new StandardValuesCollection(names);
        }
    }
}