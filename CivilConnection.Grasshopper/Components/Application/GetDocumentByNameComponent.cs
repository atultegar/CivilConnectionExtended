using CivilConnection.Grasshopper.Types;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.Application
{
    public class GetDocumentByNameComponent : GH_Component
    {
        /// <summary>
        /// Initializes a new instance of the GetDocumentByNameComponent class.
        /// </summary>
        public GetDocumentByNameComponent()
          : base(
                "Get Document", 
                "GetDoc",
                "Get a Civil 3D document by name.",
                "CivilConnection", 
                "Application")
        {
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Application",
                "App",
                "Civil 3D application.",
                GH_ParamAccess.item);

            pManager.AddTextParameter(
                "Name",
                "N",
                "Name of the Civil 3D document.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Document",
                "Doc",
                "Civil 3D document.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilApplicationGoo applicationGoo = null;
            string name = string.Empty;

            if (!DA.GetData(0, ref applicationGoo))
                return;

            if (!DA.GetData(1, ref name))
                return;

            if (applicationGoo == null || !applicationGoo.IsValid)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    "Invalid Civil 3D application.");
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Warning,
                    "Document name cannot be empty.");
                return;
            }

            try
            {
                var document = applicationGoo.Value.GetDocumentByName(name);

                if (document == null)
                {
                    AddRuntimeMessage(
                        GH_RuntimeMessageLevel.Warning,
                        $"Civil 3D document '{name}' was not found.");
                    return;
                }

                DA.SetData(
                    0,
                    new CivilDocumentGoo(document));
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
        protected override System.Drawing.Bitmap Icon => Properties.Resources.Document;

        /// <summary>
        /// Gets the unique ID for this component. Do not change this ID after release.
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("B0AA472A-A5AD-4C68-80CD-9B13815EC99D"); }
        }
    }
}