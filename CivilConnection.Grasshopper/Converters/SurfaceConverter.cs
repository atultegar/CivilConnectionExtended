using CivilConnection.Contracts.Models.Geometry;
using Rhino;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CivilConnection.Grasshopper.Converters
{
    internal static class SurfaceConverter
    {
        public static Brep ToBrep(
            PointData pointA,
            PointData pointB,
            PointData pointC)
        {
            if (pointA == null || 
                pointB == null ||
                pointC == null)
            {
                return null;
            }

            var a = PointConverter.ToPoint3d(pointA);
            var b = PointConverter.ToPoint3d(pointB);
            var c = PointConverter.ToPoint3d(pointC);

            if (a.DistanceTo(b) <= RhinoMath.ZeroTolerance ||
                b.DistanceTo(c) <= RhinoMath.ZeroTolerance ||
                c.DistanceTo(a) <= RhinoMath.ZeroTolerance)
            {
                return null;
            }

            var triangle = new Polyline(
                new[]
                {
                    a,
                    b,
                    c,
                    a
                });

            var curve = new PolylineCurve(triangle);

            return Brep.CreatePlanarBreps(curve, RhinoMath.ZeroTolerance)?[0];
        }

        public static Brep ToBrep(TriangleData data)
        {
            if (data == null)
                return null;

            return ToBrep(data.A, data.B, data.C);
        }

        public static Mesh ToRhinoMesh(SurfaceMeshData data)
        {
            if (data == null)
                return null;

            var mesh = new Mesh();

            if (data.Points == null || data.Points.Count == 0)
                return mesh;

            var vertexMap = new Dictionary<int, int>();

            foreach (var vertex in data.Points.OrderBy(x => x.Key))
            {
                var point = PointConverter.ToPoint3d(vertex.Value);

                int meshIndex = mesh.Vertices.Add(point);

                vertexMap[vertex.Key] = meshIndex;
            }

            if (data.Faces != null)
            {
                foreach (var face in data.Faces)
                {
                    if (face == null || face.Length < 3)
                        continue;

                    if (!vertexMap.TryGetValue(face[0], out int a) ||
                        !vertexMap.TryGetValue(face[1], out int b) ||
                        !vertexMap.TryGetValue(face[2], out int c))
                    {
                        throw new InvalidOperationException(
                            "Surface mesh face references a vertex that does not exist.");                    
                    }

                    if (face.Length == 3)
                    {
                        mesh.Faces.AddFace(a, b, c);
                    }
                    else if (face.Length == 4)
                    {
                        if (!vertexMap.TryGetValue(face[3], out int d))
                        {
                            throw new InvalidOperationException(
                                "Surface mesh face references a vertext that downnot exist.");
                        }

                        mesh.Faces.AddFace(a, b, c, d);
                    }
                }
            }

            mesh.Normals.ComputeNormals();
            mesh.Compact();

            return mesh;
        }
    }
}
