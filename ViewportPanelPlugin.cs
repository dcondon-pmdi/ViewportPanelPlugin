using System;
using System.Runtime.InteropServices;
using Eto.Forms;
using Rhino;
using Rhino.Display;
using Rhino.Geometry;
using Rhino.PlugIns;
using Rhino.UI;
using Rhino.UI.Controls;

namespace ViewportPanelPlugin
{
    [Guid("5D290748-D453-456E-99F7-49DC558E8C0C")]    
    public class MyViewportPanel : Panel
    {
        public RhinoViewport Viewport => ViewportControl?.Viewport;
        public ViewportControl ViewportControl { get; }

        public MyViewportPanel()
        {
            string viewportName = "My Viewport";

            // Note that when we instantiate a ViewportControl, Rhino automatically (for some reason)
            // creates a view by the name we passed. i.e. a view at the same level of
            // Perspective, Top, Front, Right. We don't actually want it. So at the end of the function
            // we search for that newly-created view and close it.
            ViewportControl viewportControl = new(viewportName);
            ViewportControl = viewportControl;

            viewportControl.Viewport.ChangeToPerspectiveProjection(false, 100.0);
            viewportControl.Viewport.ConstructionAxesVisible = false;
            viewportControl.Viewport.ConstructionGridVisible = false;
            // Move camera above the XY plane
            viewportControl.Viewport.SetCameraLocation(Point3d.Origin + 40.0 * Vector3d.ZAxis, true);
            // Make the sure the camera is pointed downward
            viewportControl.Viewport.SetCameraDirection(-Vector3d.ZAxis, false);
            // And have it look down at the origin
            viewportControl.Viewport.SetCameraTarget(Point3d.Origin, false);
            viewportControl.Viewport.Name = viewportName;

            //viewportControl.BindDataContext(l => l.Enabled, (AvoidanceViewModel vm) => vm.Enabled);

            // Close the newly-created view
            var view = RhinoDoc.ActiveDoc.Views.Find(viewportName, true);
            view.Close();

            Content = viewportControl;
        }
    }


    ///<summary>
    /// <para>Every RhinoCommon .rhp assembly must have one and only one PlugIn-derived
    /// class. DO NOT create instances of this class yourself. It is the
    /// responsibility of Rhino to create an instance of this class.</para>
    /// <para>To complete plug-in information, please also see all PlugInDescription
    /// attributes in AssemblyInfo.cs (you might need to click "Project" ->
    /// "Show All Files" to see it in the "Solution Explorer" window).</para>
    ///</summary>
    public class ViewportPanelPlugin : Rhino.PlugIns.PlugIn
    {
        public ViewportPanelPlugin()
        {
            Instance = this;
        }

        ///<summary>Gets the only instance of the ViewportPanelPlugin plug-in.</summary>
        public static ViewportPanelPlugin Instance { get; private set; }

        // You can override methods here to change the plug-in behavior on
        // loading and shut down, add options pages to the Rhino _Option command
        // and maintain plug-in wide options in a document.
        protected override LoadReturnCode OnLoad(ref string errorMessage)
        {
            Panels.RegisterPanel(Instance,
                typeof(MyViewportPanel),
                "Refreshing this can cause an AccessViolationException",
                null,
                PanelType.PerDoc
            );

            return LoadReturnCode.Success;
        }
    }
}