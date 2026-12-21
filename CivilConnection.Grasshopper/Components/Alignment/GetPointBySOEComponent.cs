using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class GetPointBySOEComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the GetPointBySOE class.
        /// </summary>
        public GetPointBySOEComponent()
          : base(
                "Get Point by SOE", 
                "Point by SOE",
                "Gets a point on or relative to a Civil 3D alignment using station, offset, and elevation.",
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

            pManager.AddNumberParameter(
                "Station",
                "S",
                "Station along the alignment.",
                GH_ParamAccess.item);

            pManager.AddNumberParameter(
                "Offset",
                "O",
                "Offset from the alignment. Positive and negative values represent opposite side of the alignment.",
                GH_ParamAccess.item);

            pManager.AddNumberParameter(
                "Elevation",
                "E",
                "Elevation of the resulting point.",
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
                "Point at the specified station, offset, and elevation.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;

            double station = 0.0;
            double offset = 0.0;
            double elevation = 0.0;

            if (!DA.GetData(0, ref alignmentGoo))
                return;

            if (alignmentGoo == null || !alignmentGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D alignment");
                return;
            }

            if (!DA.GetData(1, ref station))
                return;

            if (!DA.GetData(2, ref offset))
                return;

            if(!DA.GetData(3, ref elevation))
                return;

            try
            {
                var pointData = _alignmentService.PointByStationOffset(alignmentGoo.Value, station, offset);

                if (pointData == null)
                {
                    AddRuntimeMessage(
                        GH_RuntimeMessageLevel.Error,
                        "Could not determine a point at the specified station and offset.");

                    return;
                }

                pointData.Z = elevation;

                var point = CurveConverter.ToPoint3d(pointData);

                DA.SetData(0, point);                                
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    $"Failed to get point by station, offset, and elevation: {ex.Message}");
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
            get { return new Guid("5B03F583-AB1D-4243-9D03-36EBC105837F"); }
        }
    }
}