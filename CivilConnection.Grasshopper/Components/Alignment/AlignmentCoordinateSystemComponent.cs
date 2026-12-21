using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;
using System;
using System.Collections.Generic;

namespace CivilConnection.Grasshopper.Components.Alignment
{
    public class AlignmentCoordinateSystemComponent : GH_Component
    {
        private readonly AlignmentService _alignmentService;
        /// <summary>
        /// Initializes a new instance of the AlignmentCoordinateSystemComponent class.
        /// </summary>
        public AlignmentCoordinateSystemComponent()
          : base(
                "Alignment Coordinate System", 
                "Alignment CS",
                "Gets a coordinate system at a station on a Civil 3D alignment.",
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

            pManager.AddNumberParameter(
                "Station",
                "S",
                "Station along the alignment.",
                GH_ParamAccess.item);

            pManager.AddNumberParameter(
                "Offset",
                "O",
                "Offset from the alignment.",
                GH_ParamAccess.item,
                0.0);

            pManager.AddNumberParameter(
                "Elevation",
                "Z",
                "Elevation offset.",
                GH_ParamAccess.item,
                0.0);

            pManager[2].Optional = true;
            pManager[3].Optional = true;
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddPlaneParameter(
                "Plane",
                "P",
                "Coordinate system at the specified alignment station.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            AlignmentGoo alignmentGoo = null;
            double station = 0;
            double offset = 0;
            double elevation = 0;

            if (!DA.GetData(0, ref alignmentGoo))
                return;

            if (!DA.GetData(1, ref station))
                return;

            DA.GetData(2, ref offset);
            DA.GetData(3, ref elevation);

            if (alignmentGoo == null || !alignmentGoo.IsValid)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    "Invalid alignment.");
                return;
            }

            try
            {
                var planeData =
                    _alignmentService.GetCoordinateSystemByStation(
                        alignmentGoo.Value,
                        station,
                        offset,
                        elevation);

                if (planeData == null)
                {
                    AddRuntimeMessage(
                        GH_RuntimeMessageLevel.Error,
                        "Could not create a coordinate system at the specified station.");

                    return;
                }

                Plane plane = PlaneConverter.ToRhino(planeData);

                DA.SetData(0, plane);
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
            get { return new Guid("3A0ACB89-ADFF-4C58-8FFF-5F49046A7445"); }
        }
    }
}