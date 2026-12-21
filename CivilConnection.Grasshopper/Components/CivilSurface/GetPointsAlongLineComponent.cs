using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.CivilSurface
{
    public class GetPointsAlongLineComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;
        /// <summary>
        /// Initializes a new instance of the GetPointsAlongLineComponent class.
        /// </summary>
        public GetPointsAlongLineComponent()
          : base(
                "Get Points Along Line",
                "Points along Line",
                "Get points on Civil 3D surface along line",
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
                "CivilSurface",
                "S",
                "Civil 3D surfacet.",
                GH_ParamAccess.item);

            pManager.AddLineParameter(
                "Line",
                "L",
                "Line to evaluate elevation points of the Civil 3D surface.",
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
                "Points along the line.",
                GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilSurfaceGoo civilSurfaceGoo = null;

            Line line = Line.Unset;

            if (!DA.GetData(0, ref civilSurfaceGoo))
                return;

            if (civilSurfaceGoo == null || !civilSurfaceGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D surface");
                return;
            }

            if (!DA.GetData(1, ref line))
                return;

            if (!line.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid line.");
                return;
            }

            var lineData = LineCoverter.ToLineData(line);

            try
            {
                var pointData = _civilSurfaceService.SampleElevations(civilSurfaceGoo.Value, lineData);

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
            get { return new Guid("4D38C027-E97C-4DCE-9ADF-EB9AAFB85CC6"); }
        }
    }
}