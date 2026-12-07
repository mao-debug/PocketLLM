using System;
using System.Windows.Forms;
namespace Pocket {
class App {
[STAThread] static int Main(string[] args){
 if(args.Length>0 && args[0]=="--test"){try{if(args.Length>1 && args[1]=="ui"){Application.EnableVisualStyles();using(var w=new Window()){w.Show();Application.DoEvents();w.Close();Console.WriteLine("PASS desktop window");}return 0;}Tests.Run(args.Length>1 && args[1]=="online");return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}}
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 Application.Run(new Window());return 0;
}
}

}