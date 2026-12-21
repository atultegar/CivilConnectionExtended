using CivilConnection.Contracts.Models.Geometry;
using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;

namespace CivilConnection.Grasshopper.Components.CivilSurface
{
    public class GetCroppedSurfaceComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;

        /// <summary>
        /// Initializes a new instance of the GetCroppedSurfaceComponent class.
        /// </summary>
        public GetCroppedSurfaceComponent()
          : base(
                "Get Cropped Surface", 
                "Cropped Surface",
                "Gets a Civil 3D surface cropped to a boundary.",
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

            pManager.AddCurveParameter(
                "Polyline",
                "P",
                "Closed polyline",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddMeshParameter(
                "Mesh",
                "M",
                "Cropped Civil 3D surface as a Rhino mesh.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilSurfaceGoo civilSurfaceGoo = null;
            Curve boundary = null;

            if (!DA.GetData(0, ref civilSurfaceGoo))
                return;

            if (civilSurfaceGoo == null || !civilSurfaceGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Surface is invalid.");
                return;
            }

            if (!DA.GetData(1, ref boundary))
                return;

            if (!boundary.TryGetPolyline(out Polyline polyline))
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Boundary must be a polyline.");
                return;
            }

            if (polyline == null || !polyline.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Boundary is invalid.");
                return;
            }

            if (!polyline.IsClosed)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Boundary is not closed.");
                return;
            }            

            try
            {
                var polylineData = PolylineCoverter.ToBoundaryPointData(polyline);

                var meshData = _civilSurfaceService.GetCroppedMeshData(civilSurfaceGoo.Value, polylineData);

                if (meshData == null)
                {
                    AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Could not read cropped surface mesh data.");

                    return;
                }

                var mesh = SurfaceConverter.ToRhinoMesh(meshData);

                if (mesh == null)
                {
                    AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Could not convert surface mesh data to a Rhino mesh.");

                    return;
                }

                DA.SetData(0, mesh);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, ex.Message);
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
            get { return new Guid("C26A616B-6844-4D13-800E-7FA44AF5A07A"); }
        }
    }
}