using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace Commander64 {
 internal sealed class PathHistory {
  readonly List<string> paths=new List<string>(); int index=-1; bool replay;
  public void Record(string path){if(replay||String.IsNullOrEmpty(path)||(index>=0&&String.Equals(paths[index],path,StringComparison.OrdinalIgnoreCase)))return; if(index+1<paths.Count)paths.RemoveRange(index+1,paths.Count-index-1);paths.Add(path);if(paths.Count>100)paths.RemoveAt(0);index=paths.Count-1;}
  public string[] Recent(){return paths.AsEnumerable().Reverse().ToArray();}
  public void Move(int delta,Func<string,bool> load){int next=index+delta;if(next<0||next>=paths.Count)return;replay=true;try{if(load(paths[next]))index=next;}finally{replay=false;}}
 }
 internal static class RetroNavigation {
  public static Regex Mask(string mask){if(mask=="*.*")mask="*";return new Regex("\\A"+Regex.Escape(mask).Replace("\\*",".*").Replace("\\?",".")+"\\z",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant,TimeSpan.FromSeconds(1));}
  public static string Choose(Form owner,string title,IList<string> values,Font font,bool edit,Action add=null){string result=null;using(var f=new Form{Text="[ "+title+" ]",Font=font,Size=new Size(740,420),StartPosition=FormStartPosition.CenterParent,BackColor=Color.Navy,ForeColor=Color.Cyan,KeyPreview=true}){
   var list=new ListBox{Dock=DockStyle.Fill,BackColor=Color.Navy,ForeColor=Color.Cyan,HorizontalScrollbar=true,IntegralHeight=false};var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=44};Action reload=()=>{list.Items.Clear();foreach(string p in values)list.Items.Add(p);if(list.Items.Count>0)list.SelectedIndex=0;};reload();Action open=()=>{if(list.SelectedItem!=null){result=(string)list.SelectedItem;f.Close();}};
   Action<string,Action> button=(label,action)=>{var b=new Button{Text=label,Width=155,Height=30,FlatStyle=FlatStyle.Flat,BackColor=Color.Cyan,ForeColor=Color.Black};b.Click+=(s,e)=>action();bar.Controls.Add(b);};button(Lang.T("DlgOpen"),open);if(add!=null)button(Lang.T("DlgAdd"),()=>{try{add();reload();}catch(Exception ex){RetroDialog.Info(f,Lang.T("FavoritesTitle"),ex.Message);}});if(edit){button(Lang.T("DlgRemove"),()=>{if(list.SelectedIndex>=0){values.RemoveAt(list.SelectedIndex);reload();}});}button(Lang.T("DlgClose"),()=>f.Close());list.DoubleClick+=(s,e)=>open();f.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){open();e.SuppressKeyPress=true;}else if(e.KeyCode==Keys.Escape){f.Close();e.SuppressKeyPress=true;}};f.Controls.Add(list);f.Controls.Add(bar);f.ShowDialog(owner);}return result;}
 }
 internal sealed class RetroProgress : Control {
  int value; public int Value{get{return value;}set{this.value=Math.Max(0,Math.Min(100,value));Invalidate();}}
  public RetroProgress(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);BackColor=Color.Navy;ForeColor=Color.Cyan;}
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);int w=ClientSize.Width,h=ClientSize.Height;if(w<3||h<3)return;e.Graphics.Clear(BackColor);using(var b=new SolidBrush(ForeColor))e.Graphics.FillRectangle(b,1,1,(w-2)*value/100,h-2);using(var p=new Pen(ForeColor))e.Graphics.DrawRectangle(p,0,0,w-1,h-1);}
 }
}
