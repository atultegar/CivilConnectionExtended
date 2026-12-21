using CivilConnection.Contracts.Models.Geometry;
using Rhino.Geometry;
using System;

namespace CivilConnection.Grasshopper.Converters
{
    internal static class LineCoverter
    {
        public static LineData ToLineData(Line line)
        {
            if (line == null)
                throw new ArgumentNullException(nameof(line));

            return new LineData
            {
                StartPoint = new PointData
                {
                    X = line.FromX,
                    Y = line.FromY,
                    Z = line.FromZ
                },

                EndPoint = new PointData
                {
                    X = line.ToX,
                    Y = line.ToY,
                    Z = line.ToZ
                }
            };
        }
    }
}
