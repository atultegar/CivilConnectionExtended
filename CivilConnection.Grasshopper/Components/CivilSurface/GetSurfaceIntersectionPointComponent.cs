using System;
using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Utility;
using Rhino.FileIO;
using Rhino.Geometry;

namespace CivilConnection.Grasshopper.Components.CivilSurface
{
    public class GetSurfaceIntersectionPointComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;

        /// <summary>
        /// Initializes a new instance of the GetSurfaceIntersectionPointComponent class.
        /// </summary>
        public GetSurfaceIntersectionPointComponent()
          : base(
                "Get Surface Intersection Point", 
                "Surface Intersection",
                "Gets the intersection point between a line defined by a point and direction vector and a Civil 3D surface.", 
                "CivilConnection", 
                "Surface")
        {
            _civilSurfaceService = new CivilSurfaceService();
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Surface",
                "S",
                "Civil 3D surface.",
                GH_ParamAccess.item);

            pManager.AddPointParameter(
                "Point",
                "P",
                "Start point of the line.",
                GH_ParamAccess.item);

            pManager.AddVectorParameter(
                "Direction",
                "D",
                "Direction vector of the line.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddPointParameter(
                "Point", 
                "P", 
                "Intersection point between the line and the surface.", 
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilSurfaceGoo civilSurfaceGoo = null;

            Point3d point = Point3d.Unset;
            Vector3d direction = Vector3d.Unset;

            if (!DA.GetData(0, ref civilSurfaceGoo))
                return;

            if (civilSurfaceGoo == null || !civilSurfaceGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Surface is invalid.");
            }

            if (!DA.GetData(1, ref point))
                return;

            if (!point.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Point is invalid.");
                return;
            }

            if (!DA.GetData(2, ref direction))
                return;

            if (!direction.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Direction vector is invalid or zero.");
                return;
            }

            try
            {
                var origin = PointConverter.ToPointData(point);
                var vector = VectorConverter.ToVectorData(direction);

                var pointData = _civilSurfaceService.GetIntersectionPoint(civilSurfaceGoo.Value, origin, vector);

                if (pointData == null)
                {
                    AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "No intersection with the surface was found.");

                    return;
                }

                var intersectionPoint = PointConverter.ToPoint3d(pointData);

                DA.SetData(0, intersectionPoint);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, $"No intersection with vector and surface found: {ex.Message}");
            }
        }

        /// <summary>
        /// Provides an Icon for the component.
        /// </summary>
        protected override System.Drawing.Bitmap Icon => Properties.Resources.Surface;

        /// <summary>
        /// Gets the unique ID for this component. Do not change this ID after release.
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("2DB109C3-A5B6-4837-9A4B-90C1C2A7AE27"); }
        }
    }
}