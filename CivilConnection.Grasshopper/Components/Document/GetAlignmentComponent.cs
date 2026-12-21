using System;
using System.Collections.Generic;
using System.Linq;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;

namespace CivilConnection.Grasshopper.Components.Document
{
    public class GetAlignmentComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the GetAlignmentComponent class.
        /// </summary>
        public GetAlignmentComponent()
          : base("Get Alignments", 
                "Alignments",
                "Get all alignments from a Civil 3D document.",
                "CivilConnection",
                "Document")
        {
            _alignmentService = new AlignmentService();
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Document",
                "Doc",
                "Civil 3D document.",
                GH_ParamAccess.item);

            pManager.AddTextParameter(
                "Name",
                "N",
                "Alignment name. Leave empty to return all alignments.",
                GH_ParamAccess.item,
                "");

            pManager[1].Optional = true;
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Alignments",
                "A",
                "Civil 3D alignments.",
                GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilDocumentGoo documentGoo = null;
            string name = string.Empty;

            if (!DA.GetData(0, ref documentGoo))
                return;

            DA.GetData(1, ref name);

            if (documentGoo == null || !documentGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D document.");
                return;
            }

            try
            {
                var alignments = _alignmentService.GetAlignments(
                    documentGoo.Value, 
                    string.IsNullOrWhiteSpace(name) 
                        ? null 
                        : name);

                if (alignments == null || alignments.Count == 0)
                {
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        AddRuntimeMessage(GH_RuntimeMessageLevel.Warning, $"Alignment '{name}' was not found.");
                    }

                    DA.SetDataList(0, Enumerable.Empty<AlignmentGoo>());

                    return;
                }

                var output = alignments
                    .Select(x => new AlignmentGoo(x))
                    .ToList();

                DA.SetDataList(0, output);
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
            get { return new Guid("99C9E7E1-8836-41DD-8978-244706A22AB0"); }
        }
    }
}