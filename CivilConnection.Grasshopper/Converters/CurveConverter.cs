using CivilConnection.Contracts.Models.Civil;
using CivilConnection.Contracts.Models.Geometry;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CivilConnection.Grasshopper.Converters
{
    internal static class CurveConverter
    {
        internal static Curve ToRhino(AlignmentEntityData data)
        {
            if (data == null)
                return null;

            switch (data)
            {
                case AlignmentLineData line:
                    return ToRhino(line);

                case AlignmentArcData arc:
                    return ToRhino(arc);

                case AlignmentSpiralData spiral:
                    return ToRhino(spiral);

                default:
                    throw new NotSupportedException(
                        $"Alignment entity type '{data.GetType().Name}' is not supported.");
            }
        }

        internal static Curve ToRhino(AlignmentLineData data)
        {
            if (data == null) 
                return null;

            var start = ToPoint3d(data.StartPoint);
            var end = ToPoint3d(data.EndPoint);

            return new LineCurve(start, end);
        }

        

        internal static Curve ToRhino(AlignmentArcData data)
        {
            if (data == null)
                return null;

            var start = ToPoint3d(data.StartPoint);

            var end = ToPoint3d(data.EndPoint);

            var center = ToPoint3d(data.Center);

            double radius = center.DistanceTo(start);

            if (radius <= Rhino.RhinoMath.ZeroTolerance)
                throw new ArgumentException("Alignment arc has an invalid radius.");

            var startVector = start - center;
            var endVector = end - center;

            double angle = Vector3d.VectorAngle(startVector, endVector);

            //if (data.Clockwise)
            //    angle = -angle;

            var plane = Plane.WorldXY;

            plane.Origin = center;

            // Determine the orienttation from the actual geometry
            Vector3d normal = Vector3d.CrossProduct(startVector, endVector);

            if (normal.IsTiny())
                throw new ArgumentException("Alignment arc has invalid start/end geometry.");

            if (normal.Z < 0)
                plane = new Plane(center, -Vector3d.ZAxis);

            var arc = new Arc(
                start,
                plane.XAxis,
                end);

            var midAngle = angle / 2.0;

            var rotationAxis = plane.ZAxis;

            var midVector = startVector;
            midVector.Rotate(midAngle, rotationAxis);

            var midPoint = center + midVector;

            return new ArcCurve(
                new Arc(start, midPoint, end)
                );
        }

        internal static Curve ToRhino(AlignmentSpiralData data)
        {
            if (data == null)
                return null;

            if (data.Points == null || data.Points.Count < 2)
                return null;

            var points = data.Points
                .Select(ToPoint3d)
                .ToList();

            return new PolylineCurve(points);
        }

        internal static Point3d ToPoint3d(PointData point)
        {
            if (point == null)
                throw new ArgumentNullException(nameof(point));

            return new Point3d(
                point.X,
                point.Y,
                point.Z);
        }

        public static IList<Curve> ToRhino(
            IEnumerable<AlignmentEntityData> data)
        {
            if (data == null)
                return new List<Curve>();

            return data
                .Select(ToRhino)
                .Where(x => x != null)
                .ToList();
        }

        
    }
}
