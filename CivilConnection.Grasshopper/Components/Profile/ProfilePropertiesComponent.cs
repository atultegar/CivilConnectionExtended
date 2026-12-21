using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;

namespace CivilConnection.Grasshopper.Components.Profile
{
    
    public class ProfilePropertiesComponent : GH_Component
    {
        private readonly ProfileService _profileService;

        /// <summary>
        /// Initializes a new instance of the ProfilePropertiesComponent class.
        /// </summary>
        public ProfilePropertiesComponent()
          : base("Profile Properties",
                "Profile Props",
                "Gets properties and PVI information from a Civil 3D profile.",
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
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddTextParameter("Name", "N", "Profile name.", GH_ParamAccess.item);
            pManager.AddNumberParameter("Start", "S", "Profile start station.", GH_ParamAccess.item);
            pManager.AddNumberParameter("End", "E", "Profile end station.", GH_ParamAccess.item);
            pManager.AddNumberParameter("Length", "L", "Profile length.", GH_ParamAccess.item);
            pManager.AddNumberParameter("Maximum Elevation", "MAX", "Maximum elevation of profile", GH_ParamAccess.item);
            pManager.AddNumberParameter("Minimum Elevation", "MIN", "Minimum elevation of profile", GH_ParamAccess.item);
            pManager.AddNumberParameter("PVI Stations", "PVI", "Profile PVI stations", GH_ParamAccess.list);
            pManager.AddNumberParameter("PVI Elevations", "PVE", "Profile PVI elvations", GH_ParamAccess.list);
            pManager.AddNumberParameter("WeedGradeFactor", "WGF", "Profile weed grade factor", GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            ProfileGoo profileGoo = null;

            if (!DA.GetData(0, ref profileGoo))
                return;

            if (profileGoo == null || !profileGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D profile");
                return;
            }

            try
            {
                var profile = profileGoo.Value;

                DA.SetData(0, profile.DisplayName);
                DA.SetData(1, profile.StartingStation);
                DA.SetData(2, profile.EndingStation);
                DA.SetData(3, profile.Length);
                DA.SetData(4, profile.ElevationMax);
                DA.SetData(5, profile.ElevationMin);
                DA.SetDataList(6, _profileService.GetEntityStations(profile));
                DA.SetDataList(7, _profileService.GetEntityElevations(profile));
                DA.SetData(8, profile.WeedGradeFactor);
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
            get { return new Guid("5AB0A190-1806-4796-A0C9-2CDD76BBD899"); }
        }
    }
}