using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;
using System.Management;
namespace Pocket {
class Window : Form {
    string root=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).FullName;
    Label hardware,detail,status,path,adapter;
    ListBox list;
    ComboBox mode,catalog;
    Button launch,bench,stop,setup,refresh,browse;
    FileInfo[] models=new FileInfo[0];
    Session current;
    volatile bool cancel;
    bool busy;
    readonly Color ink=Color.FromArgb(22,44,59),teal=Color.FromArgb(0,106,96);
    T Add<T>(T item,int x,int y,int width,int h) where T:Control {
        item.SetBounds(x,y,width,h);Controls.Add(item);return item;
    }
    Label TextAt(string text,int x,int y,int w,int h,float pt,bool bold=false){
        return Add(new Label{Text=text,AutoEllipsis=true,UseMnemonic=false,Font=new Font("Segoe UI",pt,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=ink},x,y,w,h);
    }
    Button ActionButton(string title,int x,int y,int width,EventHandler run,bool primary=false){
        var b=Add(new Button{Text=title,FlatStyle=FlatStyle.Flat,ForeColor=primary?Color.White:ink,BackColor=primary?teal:Color.White},x,y,width,38);
        b.FlatAppearance.BorderColor=primary?teal:Color.Silver;b.Click+=run;return b;
    }
    public Window(){
        Text="PocketLLM  /  Windows preview";StartPosition=FormStartPosition.CenterScreen;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(244,248,249);
        ClientSize=new Size(760,580);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        TextAt("PocketLLM",26,17,420,43,22,true);
        TextAt("WINDOWS    /    CPU    /    0.5.0",505,30,235,26,10,true).ForeColor=teal;
        hardware=TextAt("",28,72,706,26,11,true);
        adapter=TextAt("Checking display hardware...",28,100,706,23,9);
        path=TextAt("",28,132,274,45,9);
        catalog=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},312,134,229,30);
        catalog.Items.AddRange(new object[]{"Qwen 0.5B   /   491 MB","Qwen 1.5B   /   1.12 GB","Qwen 3B   /   2.1 GB","Runtime only"});
        catalog.SelectedIndex=0;
        setup=ActionButton("Set up drive...",552,128,178,Setup);
        TextAt("Local models",28,186,180,32,13,true);
        mode=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},260,184,333,36);
        mode.Items.AddRange(new object[]{"Prefer larger model within RAM budget","Prefer smallest model for speed"});mode.SelectedIndex=0;
        mode.SelectedIndexChanged+=(s,e)=>Reload();
        refresh=ActionButton("Refresh",608,178,122,(s,e)=>Reload());
        list=Add(new ListBox{IntegralHeight=false,HorizontalScrollbar=true,BorderStyle=BorderStyle.FixedSingle,ItemHeight=26},28,226,702,117);
        list.SelectedIndexChanged+=(s,e)=>Describe();
        detail=TextAt("",28,354,702,52,10);
        launch=ActionButton("Open chat",28,415,155,Launch,true);
        bench=ActionButton("Benchmark",195,415,153,Benchmark);
        stop=ActionButton("Stop",360,415,105,(s,e)=>Stop());
        browse=ActionButton("Open Models folder",492,415,238,(s,e)=>{try{var p=Directory.CreateDirectory(Path.Combine(root,"Models"));Process.Start("explorer.exe","\""+p.FullName+"\"");}catch(Exception ex){Say(ex.Message);}});
        status=TextAt("Ready. Select a download above and choose Set up drive. Chat runs locally.",28,474,702,86,10,true);status.ForeColor=teal;
        FormClosing+=(s,e)=>{if(busy){cancel=true;e.Cancel=true;Say("Waiting for the current operation to finish. Close again when done.");}else Stop();};
        Shown+=async(s,e)=>{Reload();string gpu=await Task.Run(()=>GraphicsName());if(!IsDisposed)adapter.Text=gpu;};
    }
    static string GraphicsName(){
        try{using(var q=new ManagementObjectSearcher("SELECT Name FROM Win32_VideoController"))
            return "Graphics detected (CPU build): "+String.Join(", ",q.Get().Cast<ManagementObject>().Select(x=>x["Name"].ToString()).ToArray());}
        catch{return "Graphics information unavailable. Using CPU inference.";}
    }
    void Say(string message){if(InvokeRequired){BeginInvoke(new Action<string>(Say),message);return;}status.Text=message;}
    void Buttons(){
        bool active=current!=null && current.Running;
        launch.Enabled=!busy && list.SelectedIndex>=0;
        bench.Enabled=!busy && active;stop.Enabled=active || (busy && current!=null);
        catalog.Enabled=mode.Enabled=list.Enabled=setup.Enabled=refresh.Enabled=!busy && !active;
        browse.Enabled=!busy;launch.Text=active?"Reopen chat":"Open chat";
    }
    void Reload(){
        try{
            long[] m=Kit.Ram();
            hardware.Text=Kit.Size(m[1])+" available of "+Kit.Size(m[0])+" RAM   /   "+Environment.ProcessorCount+" logical CPUs   /   "+Kit.Threads+" threads";
            path.Text=root;
            models=Kit.List(root);list.Items.Clear();
            foreach(var file in models)list.Items.Add((Kit.Need(file.Length)<=m[1]?"Fits estimate":"Low RAM")+"   |   "+Kit.Size(file.Length)+"   |   "+file.FullName.Substring(root.TrimEnd('\\').Length+1));
            var best=Kit.Best(models,m[1],mode.SelectedIndex==1);
            if(models.Length>0)list.SelectedIndex=best==null?0:Array.IndexOf(models,best);
            Describe();
        }catch(Exception e){Say(e.Message);}
        Buttons();
    }
    void Describe(){
        int i=list.SelectedIndex;
        if(i<0)detail.Text="No models yet. Choose Set up drive to download a starter model or copy a GGUF into Models.";
        else{
            long bytes=models[i].Length,free=Kit.Ram()[1];
            detail.Text="Estimated RAM budget: "+Kit.Size(Kit.Need(bytes))+"   /   Context: "+Kit.Context(bytes,free)+" tokens\r\n"+
                (free<Kit.Need(bytes)?"Close other apps or select a smaller model.":"Estimate only. Benchmark after launch to measure actual speed.");
        }
        Buttons();
    }
    async void Setup(object sender,EventArgs e){
        using(var picker=new FolderBrowserDialog{Description="Select an existing PocketLLM folder, or a destination for a new PocketLLM folder.",SelectedPath=root}){
            if(picker.ShowDialog()!=DialogResult.OK)return;
            string dest=picker.SelectedPath;
            if(!File.Exists(Path.Combine(dest,"PocketLLM.exe")) && !Directory.Exists(Path.Combine(dest,"Models")) && !new DirectoryInfo(dest).Name.Equals("PocketLLM",StringComparison.OrdinalIgnoreCase))dest=Path.Combine(dest,"PocketLLM");
            int index=catalog.SelectedIndex==3?-1:catalog.SelectedIndex;
            if(MessageBox.Show("Destination: "+dest+"\r\n\r\n"+catalog.Text+"\r\nAdd missing CPU runtime (~26 MB) from GitHub and selected model from Hugging Face. Existing models are preserved. Only use trusted folders and runtimes.\r\n\r\nContinue?","Set up PocketLLM",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
            busy=true;Buttons();
            try{await Task.Run(()=>Kit.Setup(dest,index,Say));root=dest;Say("Setup complete. Launch here or from "+dest);}
            catch(Exception ex){Say("Setup failed: "+ex.Message);}
            finally{busy=false;Reload();}
        }
    }
    async void Launch(object sender,EventArgs e){
        if(current!=null && current.Running){try{Process.Start(current.Url);}catch{Say(current.Url);}return;}
        if(current!=null){current.Dispose();current=null;}
        var file=models[list.SelectedIndex];long free=Kit.Ram()[1];
        if(Kit.Need(file.Length)>free){
            var smaller=Kit.Best(models,free,false);
            if(smaller==null){
                if(Kit.Need(file.Length)>Kit.Ram()[0]){Say("Estimate exceeds installed memory. Select a smaller model.");return;}
                if(MessageBox.Show("Low available RAM. This may cause severe slowdowns. Close other apps first. Try this model anyway?","Memory warning",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            }else{
            if(MessageBox.Show("Available RAM is low. Switch to "+smaller.Name+"?","Use fallback",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            file=smaller;list.SelectedIndex=Array.IndexOf(models,file);
            }
        }
        busy=true;cancel=false;current=new Session();Buttons();Say("Loading "+file.Name+" ...");
        var clock=Stopwatch.StartNew();
        try{
            await Task.Run(()=>current.Start(root,file,Kit.Threads,Kit.Context(file.Length,free),()=>cancel));
            if(cancel)throw new OperationCanceledException();
            Say("Ready in "+clock.Elapsed.TotalSeconds.ToString("0.0")+" s   |   "+current.Url+"   |   Stop before ejecting.");
            try{Process.Start(current.Url);}catch{Say("Open "+current.Url+" in a browser.");}
        }catch(Exception ex){current.Dispose();current=null;Say(cancel?"Stopped.":ex.Message);}
        finally{busy=false;Buttons();}
    }
    async void Benchmark(object sender,EventArgs e){
        busy=true;Buttons();Say("Measuring 16 generated tokens. Please wait before sending another message.");
        try{string result=await Task.Run(()=>current.Bench());Say(result);}
        catch(Exception ex){Say("Benchmark stopped: "+ex.Message);}
        finally{busy=false;if(cancel)Stop();Buttons();}
    }
    void Stop(){
        cancel=true;
        if(busy){Say("Stopping after the current request...");return;}
        if(current!=null){current.Dispose();current=null;}
        Say("Stopped. You can now close PocketLLM.");Buttons();
    }
}
}