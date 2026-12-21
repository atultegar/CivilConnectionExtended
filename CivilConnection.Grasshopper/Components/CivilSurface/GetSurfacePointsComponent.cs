using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.CivilSurface
{
    public class GetSurfacePointsComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;
        /// <summary>
        /// Initializes a new instance of the GetSurfacePointComponent class.
        /// </summary>
        public GetSurfacePointsComponent()
          : base(
                "Get Surface Points", 
                "Surface Points",
                "Get Civil 3D surface points.",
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
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddPointParameter(
                "Points",
                "P",
                "Civil 3D surface points.",
                GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilSurfaceGoo civilSurfaceGoo = null;

            if (!DA.GetData(0, ref civilSurfaceGoo))
                return;

            if (civilSurfaceGoo == null || !civilSurfaceGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D surface");
                return;
            }

            try
            {
                var pointData = _civilSurfaceService.GetPoints(civilSurfaceGoo.Value);

                DA.SetDataList(0, pointData.Select(PointConverter.ToPoint3d).ToList());
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    $"Failed to get points: {ex.Message}");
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
            get { return new Guid("8F8578E0-4536-41FF-9C6D-2A7A163CB662"); }
        }
    }
}