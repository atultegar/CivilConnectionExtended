using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class AbsoluteStationComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the AbsoluteStationComponent class.
        /// </summary>
        public AbsoluteStationComponent()
          : base(
                "Absolute Station", 
                "Absolute Station",
                "Converts an alignment station to its absolute station value.",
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
                "Station",
                "S",
                "Alignment station.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddNumberParameter(
                "Absolute Station",
                "AS",
                "Absolute station value.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;
            double station = 0;

            if (!DA.GetData(0, ref alignmentGoo))
                return;

            if (!DA.GetData(1, ref station))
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
                double absoluteStation =
                    _alignmentService.AbsoluteStation(
                        alignmentGoo.Value,
                        station);

                DA.SetData(0, absoluteStation);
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
            get { return new Guid("66988175-0437-4AAE-B19B-03C8BC106305"); }
        }
    }
}