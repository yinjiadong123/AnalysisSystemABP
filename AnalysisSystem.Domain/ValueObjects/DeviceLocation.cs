using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Values;

namespace AnalysisSystem.Domain.ValueObjects
{
    public class DeviceLocation : ValueObject
    {
        public float Longitude { get; }
        public float Latitude { get; }
        public float? Altitude { get; }

        public DeviceLocation()
        { }
        public DeviceLocation(float longitude, float latitude, float? altitude = null)
        {
            Longitude = longitude;
            Latitude = latitude;
            Altitude = altitude;
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Longitude;
            yield return Latitude;
            if (Altitude.HasValue)
                yield return Altitude.Value;
        }
    }
}
