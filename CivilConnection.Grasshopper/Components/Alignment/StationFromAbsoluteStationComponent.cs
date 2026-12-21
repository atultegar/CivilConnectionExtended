using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;
using System.Collections.Generic;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class StationFromAbsoluteStationComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the StationFromAbsoluteStationComponent class.
        /// </summary>
        public StationFromAbsoluteStationComponent()
          : base(
                "Station From Absolute Station", 
                "Station From Absolute",
                "Converst an absolute station value to the alignment station using station equations.",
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
                "Civil 3D alignment.",
                GH_ParamAccess.item);

            pManager.AddNumberParameter(
                "Absolute Station",
                "AS",
                "Absolute station value.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddTextParameter(
                "Station",
                "S",
                "Station string with station equations applied.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;
            double absoluteStation = 0;

            if (!DA.GetData(0, ref alignmentGoo))
                return;

            if (!DA.GetData(1, ref absoluteStation))
                return;

            if (alignmentGoo == null || !alignmentGoo.IsValid)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    "Invalid alignment.");

                return;
            }

            try
            {
                string station =
                    _alignmentService.StationFromAbsoluteStation(
                        alignmentGoo.Value,
                        absoluteStation);

                DA.SetData(0, station);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    ex.Message);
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
            get { return new Guid("97EC46DC-49BD-4566-BF3F-D788358423C0"); }
        }
    }
}