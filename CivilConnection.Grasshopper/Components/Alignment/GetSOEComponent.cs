using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class GetSOEComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the GetSOEComponent class.
        /// </summary>
        public GetSOEComponent()
          : base(
                "Get Station Offset Elevation", 
                "SOE",
                "Get station, offset, elevation of a point relative to a Civil 3D alignment",
                "CivilConnection", 
                "Alignment")
        {
            _alignmentService = new AlignmentService();
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Alignment",
                "A",
                "Civil 3D alignment",
                GH_ParamAccess.item);

            pManager.AddPointParameter(
                "Point",
                "P",
                "Point to evaluate relative to the alignment.",
                GH_ParamAccess.item);            
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddNumberParameter(
                "Station",
                "S",
                "Station of the point along the alignment.",
                GH_ParamAccess.item);

            pManager.AddNumberParameter(
                "Offset",
                "O",
                "Offset of the point along the alignment.",
                GH_ParamAccess.item);

            pManager.AddNumberParameter(
                "Elevation",
                "E",
                "Elevation of the input point.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;

            Point3d point = Point3d.Unset;

            if (!DA.GetData(0, ref alignmentGoo))
                return;

            if (alignmentGoo == null || !alignmentGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D alignment.");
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
                var soe = _alignmentService.GetStationOffset(alignmentGoo.Value, point.X, point.Y);

                DA.SetData(0, soe.Station);
                DA.SetData(1, soe.Offset);
                DA.SetData(2, point.Z);                
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error, 
                    $"Failed to get station, offset, and elevation: {ex.Message}");
            }
        }

        /// <summary>
        /// Provides an Icon for the component.
        /// </summary>
        protected override System.Drawing.Bitmap Icon => Properties.Resources.Alignment;

        /// <summary>
        /// Gets the unique ID for this component. Do not change this ID after release.
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("287CB51A-88B5-4724-B7CB-F9FFC8E8DB9B"); }
        }
    }
}