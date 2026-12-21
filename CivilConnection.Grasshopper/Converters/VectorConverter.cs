using CivilConnection.Contracts.Models.Geometry;
using Rhino.Geometry;
using System;

namespace CivilConnection.Grasshopper.Converters
{
    internal static class VectorConverter
    {
        public static VectorData ToVectorData(Vector3d vector)
        {
            if (!vector.IsValid)
                throw new ArgumentNullException(nameof(vector));

            return new VectorData
            {
                X = vector.X,
                Y = vector.Y,
                Z = vector.Z                
            };

        }
    }
}
