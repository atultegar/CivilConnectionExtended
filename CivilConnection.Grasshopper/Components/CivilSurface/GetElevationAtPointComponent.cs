using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;

namespace CivilConnection.Grasshopper.Components.CivilSurface
{
    public class GetElevationAtPointComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;
        /// <summary>
        /// Initializes a new instance of the GetElevationAtPointComponent class.
        /// </summary>
        public GetElevationAtPointComponent()
          : base(
                "Get Surface Elevation At Point", 
                "Elevation at Point",
                "Gets the elevation of Civil 3D surface at a given point.",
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
                "Point at which to evaluate the surface elevation.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddNumberParameter(
                "Elevation",
                "E",
                "Elevation of the Civil 3D surface at the specified point.",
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

            if (!DA.GetData(0, ref civilSurfaceGoo))
                return;

            if (civilSurfaceGoo == null || !civilSurfaceGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D surface");
                return;
            }

            if (!DA.GetData(1, ref point))
                return;

            if (!point.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid point.");
                return;
            }

            try
            {
                double elevation = _civilSurfaceService.FindElevationAtXY(civilSurfaceGoo.Value, point.X, point.Y);

                DA.SetData(0, Math.Round(elevation, 5));
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    $"Failed to get surface elevation: {ex.Message}");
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
            get { return new Guid("D69E7705-423E-419B-B8F8-9063A206355C"); }
        }
    }
}