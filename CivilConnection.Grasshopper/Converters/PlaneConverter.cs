using CivilConnection.Contracts.Models.Geometry;
using Rhino.Geometry;
using System;

namespace CivilConnection.Grasshopper.Converters
{
    internal static class PlaneConverter
    {
        public static Plane ToRhino(PlaneData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            var origin = new Point3d(
                data.Origin.X,
                data.Origin.Y,
                data.Origin.Z);

            var xAxis = new Vector3d(
                data.XAxis.X,
                data.XAxis.Y,
                data.XAxis.Z);

            var yAxis = new Vector3d(
                data.YAxis.X,
                data.YAxis.Y,
                data.YAxis.Z);

            return new Plane(
                origin,
                xAxis,
                yAxis);
        }
    }
}
