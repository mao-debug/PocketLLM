using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
namespace Pocket {
public static class Tests {
    static void Assert(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
    public static void Run(bool online){
        string root=Path.Combine(Path.GetTempPath(),"Pocket test "+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try{
            Assert(Kit.List(root).Length==0,"empty library");
            string dir=Path.Combine(root,@"Models\My folder");Directory.CreateDirectory(dir);
            foreach(string name in new[]{"one.gguf","two.gguf","mmproj-test.gguf","part-00001-of-00002.gguf"})
                File.WriteAllBytes(Path.Combine(dir,name),new byte[name.StartsWith("two")?100:30]);
            var a=Kit.List(root);
            Assert(a.Length==2 && !Kit.Header(a[0].FullName),"filters and invalid header");
            Assert(Kit.Best(a,0,false)==null && Kit.Best(a,Kit.GB+50,false)==a[0],"low RAM and fallback");
            Assert(Kit.Best(a,2*Kit.GB,false)==a[1] && Kit.Best(a,2*Kit.GB,true)==a[0],"preference");
            Assert(Kit.Context(1,2*Kit.GB)==2048 && Kit.Context(1,5*Kit.GB)==4096,"adaptive context");
            bool rejected=false;try{Kit.Verify(a[0].FullName,"bad");}catch(IOException){rejected=true;}
            Assert(rejected,"digest mismatch");
            Assert(Session.FreePort()>0 && Kit.Ram()[1]>0,"hardware and network");
            string local=AppDomain.CurrentDomain.BaseDirectory;
            if(File.Exists(Kit.Server(local))) {
                string zip=Environment.GetEnvironmentVariable("POCKET_TEST_ZIP");
                if(!String.IsNullOrEmpty(zip)){Kit.Verify(zip,Kit.RuntimeHash);Assert(true,"runtime archive checksum");}
            }
            if(online){
                Kit.Setup(root,0,Console.WriteLine);
                Kit.Setup(root,0,Console.WriteLine);
                Assert(Kit.List(root).Length==3,"idempotent setup");
                if(Environment.GetEnvironmentVariable("POCKET_FULL")=="1"){
                    Kit.Setup(root,1,Console.WriteLine);
                    Kit.Setup(root,2,Console.WriteLine);
                    Assert(Kit.List(root).Length==5,"verified three model catalog");
                    foreach(var other in Kit.List(root).Where(x=>x.Length>600000000L)){
                        using(var trial=new Session()){
                            trial.Start(root,other,Kit.Threads,2048,()=>false);
                            Console.WriteLine(other.Name+" "+trial.Bench());
                        }
                    }
                }
                string moved=root+" moved";
                Directory.Move(root,moved);
                root=moved;
                FileInfo file=new FileInfo(Path.Combine(root,"Models",Kit.Model));
                Assert(Kit.Header(file.FullName),"real model header");
                string url;
                using(var s=new Session()){
                    s.Start(root,file,Kit.Threads,2048,()=>false);
                    url=s.Url;Console.WriteLine(s.Bench());
                    var result=s.Request("/v1/chat/completions","{\"messages\":[{\"role\":\"user\",\"content\":\"Say hello\"}],\"max_tokens\":16,\"temperature\":0}",120000);
                    dynamic chat=new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(result);
                    Assert(!String.IsNullOrWhiteSpace((string)chat["choices"][0]["message"]["content"]),"chat endpoint");
                }
                Assert(File.Exists(Path.Combine(root,"PocketLLM.exe")),"portable executable");
                using(var socket=new System.Net.Sockets.TcpClient()){
                    bool closed=false;try{socket.Connect("127.0.0.1",new Uri(url).Port);}catch(System.Net.Sockets.SocketException){closed=true;}
                    Assert(closed,"server stopped");
                }
            }
        }finally{Directory.Delete(root,true);}
    }
}
}
