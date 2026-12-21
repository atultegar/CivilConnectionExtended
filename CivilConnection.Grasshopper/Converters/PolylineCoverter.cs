using CivilConnection.Contracts.Models.Geometry;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CivilConnection.Grasshopper.Converters
{
    internal static class PolylineCoverter
    {
        public static PolylineData ToPolylineData(Polyline polyline)
        {
            if (polyline == null)
                throw new ArgumentNullException(nameof(polyline));

            if (polyline.Count < 2)
                throw new ArgumentException("Polyline must contain at least two points.", nameof(polyline));

            var vertices = new List<double>();

            foreach (var point in polyline)
            {
                vertices.Add(point.X);
                vertices.Add(point.Y);
                vertices.Add(point.Z);
            }

            return new PolylineData
            {
                Vertices = vertices.ToArray(),
                IsClosed = true
            };
        }

        public static IList<PointData> ToBoundaryPointData(Polyline polyline)
        {
            if (polyline == null)
                throw new ArgumentNullException(nameof(polyline));

            if (polyline.Count < 2)
                throw new ArgumentException("Polyline must contain at least two points.", nameof(polyline));

            return polyline.Select(PointConverter.ToPointData).ToList();
        }
    }
}
