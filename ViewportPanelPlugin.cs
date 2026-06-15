using System;
using Eto.Forms;
using Rhino;
using Rhino.Commands;
using Rhino.Input;
using Rhino.Input.Custom;
using Rhino.PlugIns;
using Rhino.UI;
using Rhino.UI.Controls;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Command = Rhino.Commands.Command;

namespace ViewportPanelPlugin
{
    [Guid("5D290748-D453-456E-99F7-49DC558E8C0C")]    
    public class MyViewportPanel : Panel
    {
        public ViewportControl ViewportControl { get; }

        public MyViewportPanel()
        {
            ViewportControl viewportControl = new ViewportControl();
            ViewportControl = viewportControl;
            Content = viewportControl;
        }
    }

     public class ViewportPanelCommand : Command
    {
        public ViewportPanelCommand()
        {
            // Rhino only creates one instance of each command class defined in a
            // plug-in, so it is safe to store a refence in a static property.
            Instance = this;
        }

        ///<summary>The only instance of this command.</summary>
        public static ViewportPanelCommand Instance { get; private set; }

        ///<returns>The command name as it appears on the Rhino command line.</returns>
        public override string EnglishName => "RefreshCommand";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            var count = new OptionInteger(1, 1, 10000);
            var gOpt = new GetOption();
            gOpt.AcceptEnterWhenDone(true);
            gOpt.AddOptionInteger("Count", ref count);
            gOpt.AcceptNothing(true);
            while (true)
            {
                var result = gOpt.Get();
                if (gOpt.CommandResult() == Result.Cancel)
                {
                    RhinoApp.WriteLine("Cancelled");
                    return Result.Cancel;
                }

                if (result == GetResult.Option)
                {
                    continue;
                }
                break;
            }

            Rhino.UI.Panels.OpenPanel(typeof(MyViewportPanel).GUID);

            Task.Run(() =>
            {
                try
                {
                    int iterations = count.CurrentValue;
                    for (int i = 1; i <= iterations; i++)
                    {
                        RhinoApp.InvokeOnUiThread(RefreshPanel);
                        System.Threading.Thread.Sleep(100);
                        RhinoApp.WriteLine($"{i}/{iterations}");
                    }

                    RhinoApp.WriteLine($"Completed {iterations} iterations");
                    RhinoApp.InvokeOnUiThread(() =>
                    {
                        RhinoDoc.ActiveDoc.Modified = false;
                        RhinoApp.Exit(false);
                    });
                }
                catch (Exception e)
                {
                    // Just swallow the exception
                    // (assumes it's not AccessViolationException, b/c those are 
                    // uncatchable).
                }
            });
            
            return Result.Success;
        }
        public static void RefreshPanel()
        {
            var panel = Panels.GetPanel<MyViewportPanel>(RhinoDoc.ActiveDoc);
            var viewport = panel?.ViewportControl;
            if (viewport is null || viewport.IsDisposed || !viewport.Loaded)
            {
                RhinoApp.WriteLine("Skipped Refresh call...");
                return;
            }

            panel.ViewportControl.Invalidate();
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
