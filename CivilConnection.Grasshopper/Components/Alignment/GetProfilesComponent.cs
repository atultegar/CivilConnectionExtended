using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class GetProfilesComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the GetProfilesComponent class.
        /// </summary>
        public GetProfilesComponent()
          : base(
                "Get Profiles",
                "Profiles",
                "Gets the profile(s) associated with a Civil 3D alignment.",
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

            pManager.AddTextParameter(
                "Name",
                "N",
                "Profile name. Leave empty to return all profiles.",
                GH_ParamAccess.item,
                "");
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Profiles",
                "P",
                "Profiles associated with the alignment.",
                GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;
            string name = string.Empty;

            if (!DA.GetData(0, ref alignmentGoo))
                return;

            DA.GetData(1, ref name);

            if (alignmentGoo == null || !alignmentGoo.IsValid)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    "Invalid Civil 3D alignment.");

                return;
            }

            try
            {
                var profiles = _alignmentService
                    .GetProfiles(alignmentGoo.Value)
                    .Select(x => new ProfileGoo(x))
                    .ToList();

                if (!string.IsNullOrWhiteSpace(name))
                    profiles = profiles.Where(x => string.Equals(x.Value.DisplayName, name, StringComparison.OrdinalIgnoreCase)).ToList();


                DA.SetDataList(0, profiles);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    $"Failed to get profiles: {ex.Message}");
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
            get { return new Guid("6246BCD2-892B-45EF-A729-5282D2383862"); }
        }
    }
}