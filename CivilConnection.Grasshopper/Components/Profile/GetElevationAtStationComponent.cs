using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;

namespace CivilConnection.Grasshopper.Components.Profile
{
    public class GetElevationAtStationComponent : GH_Component
    {
        private readonly ProfileService _profileService;
        /// <summary>
        /// Initializes a new instance of the GetElevationAtStationComponent class.
        /// </summary>
        public GetElevationAtStationComponent()
          : base("GetElevationAtStationComponent", 
                "Elevation At Station",
                "Gets profile elevation at station on a Civil 3D profile.",
                "CivilConnection",
                "Profile")
        {
            _profileService = new ProfileService();
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Profile",
                "P",
                "Civil 3D profile.",
                GH_ParamAccess.item);

            pManager.AddNumberParameter(
                "Station",
                "S",
                "Profile station",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddNumberParameter(
                "Elevation at Station", 
                "E", 
                "Elevation at station", 
                GH_ParamAccess.item
                );
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            ProfileGoo profileGoo = null;
            double station = 0.0;

            if (!DA.GetData(0, ref profileGoo))
                return;

            DA.GetData(1, ref station);

            if (profileGoo == null || !profileGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D profile");
                return;
            }

            try
            {
                var profile = profileGoo.Value;

                var elevation = _profileService.GetElevationAtStation(profile, station);

                DA.SetData(0, profile);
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
            get { return new Guid("57C9B630-EE96-4C89-834F-F70BD68FA9E8"); }
        }
    }
}