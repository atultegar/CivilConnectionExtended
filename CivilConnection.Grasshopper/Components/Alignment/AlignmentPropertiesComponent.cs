using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using static Grasshopper.Kernel.Special.GH_Panel;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class AlignmentPropertiesComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the AlignmentPropertiesComponent class.
        /// </summary>
        public AlignmentPropertiesComponent()
          : base(
                "Alignment Properties", 
                "Alignment Props",
                "Description",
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
            pManager.AddTextParameter("Name", "N", "Aligment name.", GH_ParamAccess.item);
            pManager.AddTextParameter("Start", "S", "Aligment start station.", GH_ParamAccess.item);
            pManager.AddTextParameter("End", "E", "Aligment end station.", GH_ParamAccess.item);
            pManager.AddTextParameter("Length", "L", "Aligment length.", GH_ParamAccess.item);
            pManager.AddTextParameter("PI Stations", "PI", "Stations of alignment PI points.", GH_ParamAccess.list);
            pManager.AddTextParameter("Geometry Stations", "GS", "Stations defining alignment geometry.", GH_ParamAccess.list);
            pManager.AddTextParameter("Equation Stations", "ES", "Alignment equation stations", GH_ParamAccess.list);
            pManager.AddTextParameter("Superelevation Stations", "STS", "Alignment superelevation stations", GH_ParamAccess.list);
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
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D alignment");
                return;
            }

            try
            {
                var alignment = alignmentGoo.Value;

                DA.SetData(0, alignment.Name);
                DA.SetData(1, alignment.StartingStation);
                DA.SetData(2, alignment.EndingStation);
                DA.SetData(3, alignment.Length);
                DA.SetDataList(4, _alignmentService.GetPIStations(alignment));
                DA.SetDataList(5, _alignmentService.GetGeometryStations(alignment));
                DA.SetDataList(6, _alignmentService.GetEquationStations(alignment));
                DA.SetDataList(7, _alignmentService.GetSuperTransStations(alignment));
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
            get { return new Guid("F6F00054-DB1F-4BD7-882C-EFA3943AE36A"); }
        }
    }
}