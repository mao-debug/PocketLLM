using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Threading;
using System.Web.Script.Serialization;

namespace Pocket {
public static class Kit {
    public static readonly string[] Sizes={"0.5","1.5","3"};
    public static readonly int[] Space={550,1200,2200};
    public static readonly string[] Hashes={ModelHash,"6a1a2eb6d15622bf3c96857206351ba97e1af16c30d7a74ee38970e434e9407e","626b4a6678b86442240e33df819e00132d3ba7dddfe1cdc4fbb18e0a9615c62d"};
    public const long GB=1073741824;
    public const string Model="qwen2.5-0.5b-instruct-q4_k_m.gguf";
    public const string RuntimeUrl="https://github.com/ggml-org/llama.cpp/releases/download/b13051/llama-b13051-bin-win-cpu-x64.zip";
    public const string ModelUrl="https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF/resolve/main/"+Model;
    public const string RuntimeHash="fbe67495ef89fa46be8b5134f5bb1ff87fbd55035d9bc3a618bdcb343e9150ac";
    public const string ModelHash="74a4da8c9fdbcd15bd1f6d01d621410d31c6fc00986f5eb687824e7b93d7a9db";
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx([In,Out] long[] data);
    public static long[] Ram(){
        long[] m=new long[8];m[0]=64;
        if(!GlobalMemoryStatusEx(m))throw new IOException("Cannot read available RAM.");
        return new[]{m[1],m[2]};
    }
    public static string Size(long n){return (n/(double)GB).ToString("0.00")+" GiB";}
    public static int Threads=Math.Max(1,Math.Min(8,Environment.ProcessorCount/2));
    public static long Need(long bytes){return bytes+GB+bytes/5;}
    public static int Context(long bytes,long free){return free-Need(bytes)>=2*GB?4096:2048;}
    public static FileInfo[] List(string root){
        string dir=Path.Combine(root,"Models");
        if(!Directory.Exists(dir))return new FileInfo[0];
        return new DirectoryInfo(dir).GetFiles("*.gguf",SearchOption.AllDirectories)
          .Where(x=>!System.Text.RegularExpressions.Regex.IsMatch(x.Name,@"(?i)^(mmproj|imatrix)|-\d{5}-of-\d{5}\.gguf$"))
          .OrderBy(x=>x.Length).ThenBy(x=>x.Name).ToArray();
    }
    public static FileInfo Best(FileInfo[] files,long free,bool fast){
        var fit=files.Where(x=>Need(x.Length)<=free).OrderBy(x=>x.Length);
        return fast?fit.FirstOrDefault():fit.LastOrDefault();
    }
    public static bool Header(string path){
        using(var s=new BinaryReader(File.OpenRead(path)))return s.BaseStream.Length>=24 && s.ReadUInt32()==0x46554747;
    }
    public static void Verify(string path,string hash){
        using(var sha=SHA256.Create())using(var s=File.OpenRead(path))
          if(!BitConverter.ToString(sha.ComputeHash(s)).Replace("-","").Equals(hash,StringComparison.OrdinalIgnoreCase))
            throw new IOException("SHA-256 mismatch. Download discarded. Try again from a trusted connection.");
    }
    public static string Server(string root){return Path.Combine(root,@"Portable\llama-server.exe");}
    static void Fetch(string url,string path,string hash,Action<string> say){
        say("Downloading "+Path.GetFileName(path)+" ...");
        using(var w=new WebClient()){w.Headers["User-Agent"]="PocketLLM/0.5";using(var input=w.OpenRead(url))using(var output=File.Create(path)){
                byte[] chunk=new byte[131072];int count;long next=0;
                while((count=input.Read(chunk,0,chunk.Length))>0){
                    output.Write(chunk,0,count);
                    if(output.Length>=next){say("Downloading "+Path.GetFileName(path)+"   /   "+(output.Length/1048576)+" MiB received");next=output.Length+33554432;}
                }
            }}
        say("Checking SHA-256 ..."); Verify(path,hash);
    }
    public static void Setup(string root,int index,Action<string> say){
        if(!Path.IsPathRooted(root) || root.StartsWith(@"\\"))throw new IOException("Choose a local folder or removable drive.");
        string dest=Path.Combine(root,"PocketLLM.exe");
        string self=System.Reflection.Assembly.GetExecutingAssembly().Location;
        if(File.Exists(dest) && !String.Equals(Path.GetFullPath(dest),self,StringComparison.OrdinalIgnoreCase)){
            using(var sha=SHA256.Create())using(var file=File.OpenRead(self))
                Verify(dest,BitConverter.ToString(sha.ComputeHash(file)).Replace("-",""));
        }
        bool starter=index>=0;
        int slot=Math.Max(index,0);
        string name=Model.Replace("0.5",Sizes[slot]);
        string source=ModelUrl.Replace("0.5",Sizes[slot]);
        Directory.CreateDirectory(root);
        string models=Path.Combine(root,"Models"), portable=Path.Combine(root,"Portable");
        Directory.CreateDirectory(models);
        var drive=new DriveInfo(Path.GetPathRoot(root));
        string target=Path.Combine(models,name);
        bool engine=!File.Exists(Server(root)), weights=starter&&!File.Exists(target);
        if(drive.AvailableFreeSpace<(engine?150L:0)*1048576+(weights?(long)Space[slot]:0)*1048576)
            throw new IOException("Not enough space on the destination drive.");
        if(engine && Directory.Exists(portable) && Directory.GetFiles(portable).Any(x=>!x.EndsWith("README.md",StringComparison.OrdinalIgnoreCase)))
            throw new IOException("Incomplete Portable folder. Choose a fresh folder to avoid mixing builds.");
        string stage=Path.Combine(root,".setup-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try {
            if(engine){
                string zip=Path.Combine(stage,"runtime.zip"), unpack=Path.Combine(stage,"runtime");
                Fetch(RuntimeUrl,zip,RuntimeHash,say);
                ZipFile.ExtractToDirectory(zip,unpack);
                string folder=Path.GetDirectoryName(Directory.GetFiles(unpack,"llama-server.exe",SearchOption.AllDirectories).Single());
                Directory.CreateDirectory(portable);
                foreach(string file in Directory.GetFiles(folder).OrderBy(p=>p.EndsWith("llama-server.exe")))
                    File.Move(file,Path.Combine(portable,Path.GetFileName(file)));
            }
            if(weights){
                string temp=Path.Combine(stage,name);
                Fetch(source,temp,Hashes[slot],say); File.Move(temp,target);
            } else if(starter) Verify(target,Hashes[slot]);
            if(!File.Exists(dest))File.Copy(self,dest);
            say("Ready. Open PocketLLM.exe on the target drive.");
        } finally { Directory.Delete(stage,true); }
    }
}
public sealed class Session : IDisposable {
    Process proc;
    public string Url;
    public bool Running { get {return proc!=null&&!proc.HasExited;} }
    public string Error="";
    public long Peak {get{return proc.PeakWorkingSet64;}}
    public static int FreePort(){
        var l=new TcpListener(IPAddress.Loopback,0);
        try{l.Start();return ((IPEndPoint)l.LocalEndpoint).Port;}finally{l.Stop();}
    }
    public void Start(string root,FileInfo file,int threads,int ctx,Func<bool> cancel){
        if(!File.Exists(Kit.Server(root)))throw new IOException("Run Set up drive first. Runtime missing.");
        if(!Kit.Header(file.FullName))throw new IOException("Invalid GGUF header. Check the model download.");
        int port=FreePort();Url="http://127.0.0.1:"+port;
        var info=new ProcessStartInfo(Kit.Server(root),"-m \""+file.FullName+"\" --host 127.0.0.1 --port "+port+" --offline --cors-origins "+Url+" -c "+ctx+" -t "+threads+" -np 1");
        info.WorkingDirectory=Path.GetDirectoryName(info.FileName);
        info.UseShellExecute=false;info.CreateNoWindow=true;info.RedirectStandardError=true;
        proc=new Process{StartInfo=info};
        proc.ErrorDataReceived+=(s,e)=>{if(e.Data!=null && e.Data.IndexOf("error",StringComparison.OrdinalIgnoreCase)>=0)Error=e.Data;};
        proc.Start();proc.BeginErrorReadLine();
        var timer=Stopwatch.StartNew();
        while(timer.Elapsed.TotalMinutes<5){
            if(cancel())throw new OperationCanceledException();
            if(!Running)throw new IOException("Server exited. Check available memory, model and runtime. "+Error);
            try {Request("/health",null,1000);if(Running)return;}catch(WebException){}
            Thread.Sleep(300);
        }
        throw new TimeoutException("Model took over five minutes to start.");
    }
    public string Request(string path,string body,int timeout){
        var req=(HttpWebRequest)WebRequest.Create(Url+path);
        req.Proxy=null;req.Timeout=timeout;req.ReadWriteTimeout=timeout;req.AllowAutoRedirect=false;
        if(body!=null){
            req.Method="POST";req.ContentType="application/json";
            using(var w=new StreamWriter(req.GetRequestStream()))w.Write(body);
        }
        using(var response=req.GetResponse())using(var r=new StreamReader(response.GetResponseStream()))return r.ReadToEnd();
    }
    public string Bench(){
        string body="{\"prompt\":\"Continue counting from one to twenty: one, two, three,\",\"n_predict\":16,\"temperature\":0,\"ignore_eos\":true,\"cache_prompt\":false}";
        var data=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(Request("/completion",body,180000));
        var t=(Dictionary<string,object>)data["timings"];
        if(Convert.ToInt32(t["predicted_n"])<1)throw new IOException("No tokens returned.");
        return String.Format("{0:0.0} tok/s generation  |  {1:0.0} tok/s prompt  |  peak {2}",Convert.ToDouble(t["predicted_per_second"]),Convert.ToDouble(t["prompt_per_second"]),Kit.Size(Peak));
    }
    public void Dispose(){if(proc!=null){try{if(!proc.HasExited){proc.Kill();proc.WaitForExit(5000);}}catch(InvalidOperationException){}proc.Dispose();proc=null;}}
}
}
