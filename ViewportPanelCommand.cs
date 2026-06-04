using System.Threading.Tasks;
using Rhino;
using Rhino.Commands;
using Rhino.Geometry;
using Rhino.Input;
using Rhino.Input.Custom;

namespace ViewportPanelPlugin
{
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
                int iterations = count.CurrentValue;
                for (int i = 0; i < iterations; i++)
                {
                    var panel = Rhino.UI.Panels.GetPanel<MyViewportPanel>();
                    RhinoApp.InvokeOnUiThread(() =>
                    {
                        panel.ViewportControl.Refresh();
                    });
                    System.Threading.Thread.Sleep(100);
                    RhinoApp.WriteLine($"{i}/{iterations}");
                }
                RhinoApp.WriteLine($"Completed {iterations} iterations");
                RhinoDoc.ActiveDoc.Modified = false;
                RhinoApp.Exit(false);
            });
            
            return Result.Success;
        }
    }
}
