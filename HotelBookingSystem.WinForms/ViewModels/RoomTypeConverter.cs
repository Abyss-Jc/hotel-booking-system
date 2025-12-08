using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels
{
    public class RoomTypeConverter : StringConverter
    {
        public static List<RoomTypeDto> RoomTypes { get; set; } = new();

        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context)
            => true;

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context)
            => true;

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context)
        {
            var names = RoomTypes.ConvertAll(rt => rt.TypeName);
            return new StandardValuesCollection(names);
        }

        public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        {
            // value será el string elegido en el combo; devolvemos tal cual
            return base.ConvertFrom(context, culture, value);
        }
    }
}

