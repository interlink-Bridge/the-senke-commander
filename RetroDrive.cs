using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
namespace Commander64 {
internal static class RetroDrive {
 class Item { public string Path, Label; public override string ToString(){return Label;} }
 static string GiB(long value){return value>=1073741824L?(value/1073741824.0).ToString("N1")+" GiB":value>=1048576?(value/1048576.0).ToString("N1")+" MiB":value>=1024?(value/1024.0).ToString("N1")+" KiB":value.ToString()+" B";}
 public static string Choose(IWin32Window owner,string current,Font font){
  using(var f=new Form{Text=Lang.T("DriveWindow"),Font=font,Size=new Size(780,450),MinimumSize=new Size(530,320),StartPosition=FormStartPosition.CenterParent,BackColor=Color.Navy,ForeColor=Color.Cyan,KeyPreview=true}){
   var list=new ListBox{Dock=DockStyle.Fill,BackColor=Color.Navy,ForeColor=Color.Cyan,IntegralHeight=false,HorizontalScrollbar=true};
   var path=new TextBox{Dock=DockStyle.Top,BackColor=Color.Navy,ForeColor=Color.White,Text=current??""};
   var info=new Label{Dock=DockStyle.Top,Height=27,Text=Lang.T("DriveInfo")};
   var hint=new Label{Dock=DockStyle.Bottom,Height=25,Text=Lang.T("DriveHint")};
   var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=38,BackColor=Color.Navy};
   var open=new Button{Text=Lang.T("DlgOpen"),Width=125,BackColor=Color.Cyan,ForeColor=Color.Black};
   var refresh=new Button{Text=Lang.T("DlgRefresh"),Width=125,BackColor=Color.Cyan,ForeColor=Color.Black};
   var cancel=new Button{Text=Lang.T("DlgCancel"),Width=125,BackColor=Color.Cyan,ForeColor=Color.Black,DialogResult=DialogResult.Cancel};
   bar.Controls.Add(open);bar.Controls.Add(refresh);bar.Controls.Add(cancel);f.Controls.Add(list);f.Controls.Add(bar);f.Controls.Add(hint);f.Controls.Add(path);f.Controls.Add(info);f.CancelButton=cancel;
   string result=null; bool closed=false; int generation=0;
   Action load=()=>{
    int ticket=++generation; list.Items.Clear(); info.Text=Lang.T("DriveLoading");
    var worker=new BackgroundWorker();worker.DoWork+=(s,e)=>{
     var items=new List<Item>(); foreach(var d in DriveInfo.GetDrives()){
      string label=d.Name; try{label+=" | "+Lang.DriveTypeName(d.DriveType); // Avoid probing remote shares during enumeration.
       if(d.DriveType==DriveType.Network)label+=" | "+Lang.T("DriveNetwork");
       else if(d.IsReady)label+=" | "+d.VolumeLabel+" | "+GiB(d.AvailableFreeSpace)+" / "+GiB(d.TotalSize);
       else label+=" | "+Lang.T("DriveNotReady");
      }catch(Exception){label+=" | "+Lang.T("DriveDetailsNA");}items.Add(new Item{Path=d.Name,Label=label});
     }
     foreach(var folder in new[]{Environment.SpecialFolder.MyDocuments,Environment.SpecialFolder.UserProfile,Environment.SpecialFolder.DesktopDirectory,Environment.SpecialFolder.CommonDesktopDirectory}){string p=Environment.GetFolderPath(folder);if(!string.IsNullOrEmpty(p))items.Add(new Item{Path=p,Label=Lang.FolderName(folder)+" | "+p});}e.Result=items;
    };worker.RunWorkerCompleted+=(s,e)=>{try{if(closed||ticket!=generation)return;if(e.Error!=null){info.Text=Lang.F("DriveError",e.Error.Message);return;}foreach(var item in (List<Item>)e.Result)list.Items.Add(item);info.Text=Lang.T("DriveInfo");}finally{worker.Dispose();}};worker.RunWorkerAsync();
   };
   Action accept=()=>{string p=path.Text.Trim();if(p.Length==0)return; // Only fully qualified ordinary DOS and UNC paths.
    bool local=p.Length>=3&&char.IsLetter(p[0])&&p[1]==':'&&p[2]=='\\';
    bool unc=p.StartsWith(@"\\")&&!p.StartsWith(@"\\?\")&&!p.StartsWith(@"\\.\")&&p.Substring(2).Split(new[]{'\\'},StringSplitOptions.RemoveEmptyEntries).Length>=2;
    if(!local&&!unc){RetroDialog.Info(f,Lang.T("PathTitle"),Lang.T("PathAbsoluteRequired"));return;}
    result=p;f.DialogResult=DialogResult.OK;f.Close();};
   list.SelectedIndexChanged+=(s,e)=>{var a=list.SelectedItem as Item;if(a!=null)path.Text=a.Path;};list.DoubleClick+=(s,e)=>accept();open.Click+=(s,e)=>accept();refresh.Click+=(s,e)=>load();f.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.F5){load();e.SuppressKeyPress=true;}else if(e.KeyCode==Keys.Enter&&(list.Focused||path.Focused)){accept();e.SuppressKeyPress=true;}};f.FormClosed+=(s,e)=>closed=true;f.Shown+=(s,e)=>{load();list.Focus();};return f.ShowDialog(owner)==DialogResult.OK?result:null;
  }
 }
}
}
