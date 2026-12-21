using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class GetProfileViewsComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;

        /// <summary>
        /// Initializes a new instance of the GetProfileViewsComponent class.
        /// </summary>
        public GetProfileViewsComponent()
          : base(
                "Get Profile Views",
                "Profile Views",
                "Gets the profile views associated with a Civil 3D alignment.",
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
            pManager.AddGenericParameter(
                "Profile Views",
                "PV",
                "Profile views associated with the alignment.",
                GH_ParamAccess.list);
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
                    "Invalid Civil 3D alignment.");

                return;
            }

            try
            {
                var profileViews = _alignmentService
                    .GetProfileViews(alignmentGoo.Value)
                    .Select(x => new ProfileViewGoo(x))
                    .ToList();

                DA.SetDataList(0, profileViews);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    $"Failed to get profile views: {ex.Message}");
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
            get { return new Guid("D6E48DFA-0614-4240-A595-813E0AFFDB03"); }
        }
    }
}