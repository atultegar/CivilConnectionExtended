using CivilConnection.Contracts.Models.Civil;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Data;
using Grasshopper.Kernel.Types;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class GetSampleLineParametersComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;

        /// <summary>
        /// Initializes a new instance of the GetSampleLineParametersComponent class.
        /// </summary>
        public GetSampleLineParametersComponent()
          : base(
                "Get SampleLine Parameters",
                "SampleLine Parameters",
                "Gets the sample line section parameters from a Civil 3D alignment.",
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
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddNumberParameter(
                "Station",
                "S",
                "Sample line stations.",
                GH_ParamAccess.tree);

            pManager.AddNumberParameter(
                "Length Left",
                "LL",
                "Sample line length to the left of the alignment.",
                GH_ParamAccess.tree);

            pManager.AddNumberParameter(
                "Length Right",
                "LR",
                "Sample line length to the right of the alignment.",
                GH_ParamAccess.tree);

            pManager.AddNumberParameter(
                "Elevation Min",
                "Min",
                "Minimum elevation of each sample line section.",
                GH_ParamAccess.tree);

            pManager.AddNumberParameter(
                "Elevation Max",
                "Max",
                "Maximum elevation of each sample line section.",
                GH_ParamAccess.tree);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;

            if (!DA.GetData(0, ref alignmentGoo))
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
                IList<SampleLineGroupData> groups =
                    _alignmentService.GetSampleLineParameters(
                        alignmentGoo.Value);

                var stations = new GH_Structure<GH_Number>();
                var lengthLeft = new GH_Structure<GH_Number>();
                var lengthRight = new GH_Structure<GH_Number>();
                var elevationMin = new GH_Structure<GH_Number>();
                var elevationMax = new GH_Structure<GH_Number>();

                for (int i = 0; i < groups.Count; i++)
                {
                    var group = groups[i];

                    var path = new GH_Path(i);

                    foreach (var section in group.Sections)
                    {
                        stations.Append(
                            new GH_Number(section.Station),
                            path);

                        lengthLeft.Append(
                            new GH_Number(section.LengthLeft),
                            path);

                        lengthRight.Append(
                            new GH_Number(section.LengthRight),
                            path);

                        elevationMin.Append(
                            new GH_Number(section.ElevationMin),
                            path);

                        elevationMax.Append(
                            new GH_Number(section.ElevationMax),
                            path);
                    }
                }

                DA.SetDataTree(0, stations);
                DA.SetDataTree(1, lengthLeft);
                DA.SetDataTree(2, lengthRight);
                DA.SetDataTree(3, elevationMin);
                DA.SetDataTree(4, elevationMax);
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
            get { return new Guid("1A07D62A-9A30-481F-97BE-C31311F5C5F1"); }
        }
    }
}