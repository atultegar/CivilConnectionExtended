using System;
using System.Linq;
using CivilConnection.Contracts.Models;
using CivilConnection.Grasshopper.Application;
using CivilConnection.Grasshopper.Types;
using Grasshopper.Kernel;

namespace CivilConnection.Grasshopper.Components.Application
{
    public class CivilApplicationComponent : GH_Component
    {
        /// <summary>
        /// Initializes a new instance of the CivilApplicationComponent class.
        /// </summary>
        public CivilApplicationComponent()
          : base(
                "CivilApplication", 
                "CivilApp",
                "Connect to a running Civil 3D application.",
                "CivilConnection", 
                "Application")
        {
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddTextParameter(
                "Version",
                "V",
                "Civil 3D version. Leave empty to automatically select a running instance.",
                GH_ParamAccess.item,
                "");

            pManager[0].Optional = true;
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Application",
                "App",
                "Connected Civil 3D application.",
                GH_ParamAccess.item);

            pManager.AddGenericParameter(
                "Documents",
                "Docs",
                "Civil 3D documents.",
                GH_ParamAccess.list);

            pManager.AddGenericParameter(
                "Active Document",
                "Active",
                "Active Civil 3D document.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            string version = "";

            if (!DA.GetData(0, ref version))
                return;

            try
            {
                var application = new CivilApplication(version);

                // Application
                DA.SetData(0, new CivilApplicationGoo(application));

                // Documents
                var documents = application.Documents
                    .Select(x => new CivilDocumentGoo(x))
                    .ToList();

                DA.SetDataList(1, documents);

                // Active Document
                if (application.ActiveDocument != null)
                {
                    DA.SetData(2, new CivilDocumentGoo(application.ActiveDocument));
                }
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, ex.Message);
            }
        }

        /// <summary>
        /// Provides an Icon for the component.
        /// </summary>
        protected override System.Drawing.Bitmap Icon => Properties.Resources.Application;

        /// <summary>
        /// Gets the unique ID for this component. Do not change this ID after release.
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("ABD069C4-66E5-473A-BFA9-1B8687A01B18"); }
        }
    }
}