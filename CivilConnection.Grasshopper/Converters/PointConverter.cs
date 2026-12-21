using CivilConnection.Contracts.Models.Geometry;
using Rhino.Geometry;
using System;

namespace CivilConnection.Grasshopper.Converters
{
    internal static class PointConverter
    {
        public static Point3d ToPoint3d(PointData point)
        {
            if (point == null)
                throw new ArgumentNullException(nameof(point));

            return new Point3d(
                point.X,
                point.Y,
                point.Z);
        }

        public static PointData ToPointData(Point3d point)
        {
            if (!point.IsValid)
                throw new ArgumentNullException(nameof(point));

            return new PointData
            {
                X = point.X,
                Y = point.Y,
                Z = point.Z
            };
        }
    }
}
