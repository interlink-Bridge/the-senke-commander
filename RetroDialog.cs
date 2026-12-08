using System;
using System.Drawing;
using System.Windows.Forms;
namespace Commander64 {
class RetroDialog : Form {
 TextBox input; Button yes,no;
 RetroDialog(string title,string message,string initial,bool confirm){
  Text=title; FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.CenterParent; ShowInTaskbar=false; ClientSize=new Size(620,220); BackColor=Color.FromArgb(0,170,170); ForeColor=Color.Black; Font=new Font("Consolas",11); KeyPreview=true;
  var heading=new Label{Text="[ "+title+" ]",TextAlign=ContentAlignment.MiddleCenter,Bounds=new Rectangle(16,8,588,26),BackColor=BackColor}; Controls.Add(heading);
  var msg=new TextBox{Multiline=true,ReadOnly=true,TabStop=false,BorderStyle=BorderStyle.None,BackColor=BackColor,ForeColor=Color.Black,Text=(message??"").Replace("\r\n","\n").Replace("\n","\r\n"),ScrollBars=ScrollBars.Vertical,Bounds=new Rectangle(25,48,570,initial==null?105:65)};Controls.Add(msg);
  if(initial!=null){input=new TextBox{Text=initial,BackColor=Color.Navy,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Bounds=new Rectangle(25,120,570,28)};Controls.Add(input);}
  yes=MakeButton(confirm?Lang.T("DlgYes"):Lang.T("DlgOk"),confirm||initial!=null?165:250,DialogResult.OK); AcceptButton=yes;
  if(confirm||initial!=null){no=MakeButton(Lang.T("DlgCancel"),325,DialogResult.Cancel);CancelButton=no;}
  Shown+=(s,e)=>{if(input!=null){input.Focus();input.SelectAll();}else if(no!=null)no.Focus();else yes.Focus();};
 }
 Button MakeButton(string text,int x,DialogResult result){var b=new Button{Text=text,Bounds=new Rectangle(x,170,130,30),FlatStyle=FlatStyle.Flat,BackColor=Color.Navy,ForeColor=Color.White,DialogResult=result};Controls.Add(b);return b;}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);using(var p=new Pen(Color.Black)){e.Graphics.DrawRectangle(p,5,5,ClientSize.Width-11,ClientSize.Height-11);e.Graphics.DrawRectangle(p,9,9,ClientSize.Width-19,ClientSize.Height-19);}}
 protected override bool ProcessCmdKey(ref Message m,Keys k){if(k==Keys.Escape){DialogResult=DialogResult.Cancel;Close();return true;}return base.ProcessCmdKey(ref m,k);}
 DialogResult Run(IWin32Window owner){return owner==null?ShowDialog():ShowDialog(owner);}
 public static string Input(IWin32Window owner,string title,string message,string initial){using(var d=new RetroDialog(title,message,initial??"",false))return d.Run(owner)==DialogResult.OK?d.input.Text:null;}
 public static bool Confirm(IWin32Window owner,string title,string message){using(var d=new RetroDialog(title,message,null,true))return d.Run(owner)==DialogResult.OK;}
 public static void Info(IWin32Window owner,string title,string message){using(var d=new RetroDialog(title,message,null,false))d.Run(owner);}
}
}
