using System;
using System.Linq;
using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class GetAlignmentGeometryComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the GetAlignmentGeometryComponent class.
        /// </summary>
        public GetAlignmentGeometryComponent()
          : base("Get Alignment Geometry",
                "Alignment Geometry",
                "Gets the geometry of Civil 3D alignment.",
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
                "Tessellation",
                "T",
                "Tessallation interval used to approximate spiral geometry.",
                GH_ParamAccess.item,
                1.0);

            pManager[1].Optional = true;
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddCurveParameter(
                "Geometry",
                "G",
                "Alignment geometry.",
                GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;
            double tessellation = 1.0;

            if (!DA.GetData(0, ref alignmentGoo))
                return;

            DA.GetData(1, ref tessellation);

            if (alignmentGoo == null || !alignmentGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D alignment.");
                return;
            }

            if (tessellation <= 0)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Tessellation must be greater than zero.");
                return;
            }

            try
            {
                var alignment = alignmentGoo.Value;

                var geometryData = _alignmentService.GetCurves(alignment, tessellation);

                var curves = geometryData
                    .Select(x => CurveConverter.ToRhino(x))
                    .Where(x => x != null)
                    .ToList();

                DA.SetDataList(0, curves);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, ex.Message);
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
            get { return new Guid("4A3FC24C-C79F-4400-9C4D-98848B42FD0C"); }
        }
    }
}