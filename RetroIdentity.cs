using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
namespace Commander64 {
class RetroIdentity : Form {
 static readonly Color Ink=Color.Cyan;
 RetroIdentity(string title,int height) {
  Text=title; FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.CenterParent; ShowInTaskbar=false;
  ClientSize=new Size(680,height); BackColor=Color.Navy; ForeColor=Ink; Font=new Font("Consolas",11); KeyPreview=true;
  LabelAt("[ "+title+" ]",16,14,648,30,Ink,true);
 }
 void LabelAt(string text,int x,int y,int w,int h,Color color,bool center) {
  Controls.Add(new Label{Text=text,Bounds=new Rectangle(x,y,w,h),ForeColor=color,TextAlign=center?ContentAlignment.MiddleCenter:ContentAlignment.MiddleLeft});
 }
 Button ActionButton(string text,int x,int y,int w,DialogResult result){
  var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,34),FlatStyle=FlatStyle.Flat,BackColor=Ink,ForeColor=Color.Black,DialogResult=result}; b.FlatAppearance.BorderColor=Ink;Controls.Add(b);return b;
 }
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);using(var pen=new Pen(Ink))e.Graphics.DrawRectangle(pen,6,6,ClientSize.Width-13,ClientSize.Height-13);}
 protected override bool ProcessCmdKey(ref Message m,Keys k){if(k==Keys.Escape){DialogResult=DialogResult.Cancel;Close();return true;}return base.ProcessCmdKey(ref m,k);}
 public static void About(IWin32Window owner){using(var d=new RetroIdentity(Lang.T("AboutTitle"),470))using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("TSC.Brand.png"))using(var img=Image.FromStream(stream)){
  var picture=new PictureBox{Image=img,SizeMode=PictureBoxSizeMode.Zoom,Bounds=new Rectangle(275,52,130,130)};d.Controls.Add(picture);
  d.LabelAt("THE SENKE COMMANDER",20,190,640,35,Color.Yellow,true);
  d.LabelAt(Lang.T("AboutVersion"),20,228,640,26,Color.White,true);
  d.LabelAt(Lang.T("AboutTagline"),20,258,640,26,Ink,true);
  d.LabelAt(Lang.T("AboutDev"),20,294,640,26,Color.White,true);
  d.LabelAt(Lang.T("AboutCollab"),20,322,640,26,Ink,true);
  d.LabelAt("© 2026 Alexanja Senke",20,350,640,24,Color.White,true);
  d.LabelAt(Lang.T("AboutPortable"),20,376,640,24,Ink,true);
  var ok=d.ActionButton(Lang.T("DlgOk"),270,418,140,DialogResult.OK);d.AcceptButton=ok;d.CancelButton=ok;d.Shown+=(s,e)=>ok.Focus();d.ShowDialog(owner);picture.Image=null;
 }}
 public static DialogResult Conflict(IWin32Window owner,string path){using(var d=new RetroIdentity(Lang.T("ConflictTitle"),270)){
  d.LabelAt(Lang.T("ConflictExists"),24,52,632,32,Color.Yellow,false);
  var box=new TextBox{Text=path,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.Navy,ForeColor=Color.White,Bounds=new Rectangle(24,92,632,78),TabStop=false};d.Controls.Add(box);
  d.LabelAt(Lang.T("ConflictChoose"),24,176,632,24,Ink,false);
  d.ActionButton(Lang.T("DlgSkip"),50,216,190,DialogResult.Yes);d.ActionButton(Lang.T("DlgRename"),250,216,180,DialogResult.No);var cancel=d.ActionButton(Lang.T("DlgCancel"),440,216,190,DialogResult.Cancel);
  d.CancelButton=cancel;d.AcceptButton=cancel;d.Shown+=(s,e)=>cancel.Focus();return d.ShowDialog(owner);
 }}
}
}
