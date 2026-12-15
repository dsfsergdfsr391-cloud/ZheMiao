using System.IO;
using System.Security.Cryptography;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
[assembly:System.Reflection.AssemblyTitle("遮喵 Vero")]
[assembly:System.Reflection.AssemblyProduct("Vero")][assembly:System.Reflection.AssemblyVersion("5.9.6.0")]
static class Lang{
 public static bool en=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="zh";
 public static string T(string cn,string english){return en?english:cn;}
}
class Picker:Form{
 public Rectangle target,sample; public int choice;
 Bitmap photo;Point anchor;bool drawing;string tip="";
 public Picker(Bitmap b,Rectangle screen,Rectangle fixedArea){
 photo=b;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;Bounds=screen;
 target=fixedArea;if(photo==null){Opacity=0.45;BackColor=Color.Black;}else sample=At(new Point(Cursor.Position.X-screen.X,Cursor.Position.Y-screen.Y));TopMost=true;ShowInTaskbar=false;DoubleBuffered=true;Cursor=Cursors.Cross;
 }
 Rectangle start;int side;
 int Hit(Point p){
 var area=sample;area.Inflate(6,6);if(!area.Contains(p))return -1;
 int dx=Math.Min(6,sample.Width/4),dy=Math.Min(6,sample.Height/4);
 return (p.X<=sample.Left+dx?1:p.X>=sample.Right-dx?2:0)|(p.Y<=sample.Top+dy?4:p.Y>=sample.Bottom-dy?8:0);}
 int Limit(int x,int max){return Math.Max(0,Math.Min(x,max));}
 Rectangle Place(int x,int y,int w,int h){return new Rectangle(Limit(x,Width-w),Limit(y,Height-h),w,h);}
 protected override void OnMouseWheel(MouseEventArgs e){
 if(photo==null||drawing)return;
 double f=Math.Pow(1.15,e.Delta/120.0);
 int w=Math.Max(8,Math.Min(Width,(int)Math.Round(sample.Width*f))),h=Math.Max(8,Math.Min(Height,(int)Math.Round(sample.Height*f)));
 sample=Place(sample.X+(sample.Width-w)/2,sample.Y+(sample.Height-h)/2,w,h);Invalidate();}
 void MoveSample(Point p){
 int k=drawing?side:Hit(p);
 Cursor=k<0?Cursors.Cross:k==0?Cursors.SizeAll:k<=2?Cursors.SizeWE:k==4||k==8?Cursors.SizeNS:k==5||k==10?Cursors.SizeNWSE:Cursors.SizeNESW;
 if(!drawing)return;
 int dx=p.X-anchor.X,dy=p.Y-anchor.Y;
 if(k==0)sample=Place(start.X+dx,start.Y+dy,start.Width,start.Height);
 else sample=Rectangle.FromLTRB(
 (k&1)!=0?Limit(start.Left+dx,start.Right-8):start.Left,
 (k&4)!=0?Limit(start.Top+dy,start.Bottom-8):start.Top,
 (k&2)!=0?Math.Max(start.Left+8,Math.Min(Width,start.Right+dx)):start.Right,
 (k&8)!=0?Math.Max(start.Top+8,Math.Min(Height,start.Bottom+dy)):start.Bottom);
 Invalidate();}
 protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture)drawing=false;base.OnMouseCaptureChanged(e);}

 Rectangle At(Point p){
 return new Rectangle(Math.Max(0,Math.Min(Width-target.Width,p.X-target.Width/2)),Math.Max(0,Math.Min(Height-target.Height,p.Y-target.Height/2)),target.Width,target.Height);}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;
 if(photo!=null){
 g.DrawImageUnscaled(photo,0,0);
 g.DrawImage(photo,target,sample,GraphicsUnit.Pixel);
 using(var pen=new Pen(Color.Aquamarine,2))g.DrawRectangle(pen,target);
 using(var pen=new Pen(Color.Gold,2))g.DrawRectangle(pen,sample);
 foreach(int x in new[]{sample.Left,sample.Left+sample.Width/2,sample.Right})foreach(int y in new[]{sample.Top,sample.Top+sample.Height/2,sample.Bottom})if(x!=sample.Left+sample.Width/2||y!=sample.Top+sample.Height/2)g.FillRectangle(Brushes.Gold,x-3,y-3,7,7);
 }else if(!target.IsEmpty){g.FillRectangle(Brushes.Teal,target);g.DrawRectangle(Pens.White,target);}
 string msg=photo==null?"拖动框选遮挡位置，松开生效    Esc 取消":"黄框 "+sample.Width+" × "+sample.Height+"   拖动移动 · 拉边或滚轮缩放   双击框内或 Enter 确认   R 原位   Esc 取消";
 if(Lang.en)msg=photo==null?"Drag to select. Esc cancels.":"Sample "+sample.Width+" × "+sample.Height+"    Drag to move or resize · Scroll to zoom · Enter or double-click to apply · R to align · Esc to cancel";
 if(tip!="")msg=tip;
 var s=Rectangle.Intersect(ClientRectangle,RectangleToClient(Screen.FromPoint(Cursor.Position).Bounds));
 using(var font=new Font("Microsoft YaHei UI",14,GraphicsUnit.Pixel)){
 var bar=new Rectangle(s.X+8,s.Y+18,s.Width-16,54);
 if(bar.Contains(PointToClient(Cursor.Position)))bar.Y=s.Bottom-74;
 g.FillRectangle(Brushes.Black,bar);TextRenderer.DrawText(g,msg,font,bar,Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.WordBreak);}
 }
 protected override void OnMouseDown(MouseEventArgs e){
 if(e.Button==MouseButtons.Right){DialogResult=DialogResult.Cancel;return;}
 if(e.Button!=MouseButtons.Left)return;
 if(photo!=null){
 if(e.Clicks>=2&&sample.Contains(e.Location)){Finish(0);return;}
 side=Hit(e.Location);
 if(side<0){sample=Place(e.X-sample.Width/2,e.Y-sample.Height/2,sample.Width,sample.Height);side=0;Invalidate();}
 start=sample;}
 anchor=e.Location;drawing=true;Capture=true;
 }
 protected override void OnMouseMove(MouseEventArgs e){
 if(photo!=null){MoveSample(e.Location);return;}
 tip="";
 if(drawing)target=Rectangle.Intersect(ClientRectangle,Rectangle.FromLTRB(Math.Min(anchor.X,e.X),Math.Min(anchor.Y,e.Y),Math.Max(anchor.X,e.X),Math.Max(anchor.Y,e.Y)));
 else if(!target.IsEmpty)sample=At(e.Location);
 Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){
 if(!drawing)return;OnMouseMove(e);drawing=false;Capture=false;
 if(photo!=null)return;
 if(target.Width<20||target.Height<8){target=Rectangle.Empty;tip=Lang.T("选区太小，请重新拖动","Selection too small. Drag again.");}else Finish(2);Invalidate();}
 void Finish(int n){choice=n;DialogResult=DialogResult.OK;}
 protected override void OnKeyDown(KeyEventArgs e){
 if(e.KeyCode==Keys.Escape)DialogResult=DialogResult.Cancel;
 if(photo==null||drawing||target.IsEmpty)return;
 if(e.KeyCode==Keys.Enter)Finish(0);
 if(e.KeyCode==Keys.R){sample=target;Invalidate();}
 
 }
}
class Cover:Form{ [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int i);
 [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h,int i,int v);
  public int radius,normalAlpha,glassAlpha=35;
 public bool glass;
 public int trans{get{return glass?glassAlpha:normalAlpha;}set{if(glass)glassAlpha=value;else normalAlpha=value;}}
 readonly Color[] tones=new Color[20];
 public void Material(bool enabled){
 glass=enabled;Appearance();Invalidate();}
 public void Frost(){
 if(!glass||!Visible||drag)return;
 var screen=Screen.FromRectangle(Bounds).Bounds;
 int x0=Math.Max(Left,screen.Left),w=Math.Min(Right,screen.Right)-x0;
 if(w<10)return;
 try{
 using(var strip=new Bitmap(w,2)){
 using(var g=Graphics.FromImage(strip)){
 for(int j=0;j<2;j++){
 int y=j==0?Top-2:Bottom+1;
 if(y<screen.Top||y>=screen.Bottom)y=j==0?Bottom+1:Top-2;
 if(y<screen.Top||y>=screen.Bottom){Array.Clear(tones,0,20);Invalidate();return;}
 g.CopyFromScreen(x0,y,0,j,new Size(w,1));}}
 for(int i=0;i<20;i++){
 int r=0,g=0,b=0;
 for(int k=0;k<32;k++){
 var c=strip.GetPixel(Math.Min(w-1,(i%10*32+k)*w/320),i/10);r+=c.R;g+=c.G;b+=c.B;}
 var old=tones[i];int weight=old.IsEmpty?0:2;
 tones[i]=Color.FromArgb((weight*old.R+r/32)/(weight+1),(weight*old.G+g/32)/(weight+1),(weight*old.B+b/32)/(weight+1));
 }}
 }catch{Array.Clear(tones,0,20);}
 Invalidate();}
 void DrawFrost(Graphics g){
 using(var tiny=new Bitmap(10,2)){
 for(int i=0;i<20;i++){
 var c=tones[i].IsEmpty?Color.FromArgb(72,72,72):tones[i];
 int gray=(c.R*3+c.G*6+c.B)/10;
 double f=glassAlpha/100.0;
 int neutral=(int)((1-f)*58+f*gray*.75);
 tiny.SetPixel(i%10,i/10,Color.FromArgb(neutral+(int)(f*c.R*.25),neutral+(int)(f*c.G*.25),neutral+(int)(f*c.B*.25)));}
 using(var attr=new System.Drawing.Imaging.ImageAttributes()){
 attr.SetWrapMode(WrapMode.TileFlipXY);
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.DrawImage(tiny,ClientRectangle,0,0,10,2,GraphicsUnit.Pixel,attr);}
 }
}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);if(glass)DrawFrost(e.Graphics);}
 public static GraphicsPath Rounded(int w,int h,int rad){
 var p=new GraphicsPath();int d=Math.Min(Math.Min(w,h),rad*2);
 if(d<=0){p.AddRectangle(new Rectangle(0,0,w,h));return p;}
 p.AddArc(0,0,d,d,180,90);p.AddArc(w-d,0,d,d,270,90);p.AddArc(w-d,h-d,d,d,0,90);p.AddArc(0,h-d,d,d,90,90);p.CloseFigure();return p;}
 public void Appearance(){
 if(radius==0)Region=null;else using(var p=Rounded(Width,Height,radius))Region=new Region(p);
 if(IsHandleCreated)SetLayeredWindowAttributes(Handle,0,(byte)Math.Round(255*(100-(glass?0:trans))/100.0),2);}
 protected override void OnSizeChanged(EventArgs e){base.OnSizeChanged(e);Appearance();}

 public bool locked,drag;
 Rectangle initial;Point origin;int edges;
 public void Switch(){
 locked=!locked;int s=GetWindowLong(Handle,-20);
 SetWindowLong(Handle,-20,locked?s|32:s&~32);}
 int Edge(Point p){
 int d=Math.Min(7,Height/4);
 return (p.X<d?1:p.X>=Width-d?2:0)|(p.Y<d?4:p.Y>=Height-d?8:0);}
 protected override void OnMouseDown(MouseEventArgs e){
 if(locked||e.Button!=MouseButtons.Left)return;
 edges=Edge(e.Location);initial=Bounds;origin=PointToScreen(e.Location);Capture=true;drag=true;}
 protected override void OnMouseMove(MouseEventArgs e){
 if(!drag){int k=Edge(e.Location);Cursor=k==0?Cursors.SizeAll:k<=2?Cursors.SizeWE:k==4||k==8?Cursors.SizeNS:k==5||k==10?Cursors.SizeNWSE:Cursors.SizeNESW;return;}
 var p=PointToScreen(e.Location);int dx=p.X-origin.X,dy=p.Y-origin.Y;
 var r=initial;
 if(edges==0)r.Offset(dx,dy);
 else r=Rectangle.FromLTRB((edges&1)!=0?Math.Min(r.Right-20,r.Left+dx):r.Left,(edges&4)!=0?Math.Min(r.Bottom-8,r.Top+dy):r.Top,(edges&2)!=0?Math.Max(r.Left+20,r.Right+dx):r.Right,(edges&8)!=0?Math.Max(r.Top+8,r.Bottom+dy):r.Bottom);
 var desk=Screen.FromPoint(p).Bounds;
 if(edges==0&&r.Width<=desk.Width&&r.Height<=desk.Height){
 r.X=Math.Max(desk.Left,Math.Min(desk.Right-r.Width,r.X));
 r.Y=Math.Max(desk.Top,Math.Min(desk.Bottom-r.Height,r.Y));}
 else{var lim=Screen.FromRectangle(initial).Bounds;r=Rectangle.Intersect(lim,r);if(r.Width<20||r.Height<8)return;}
 Bounds=r;}
 protected override void OnMouseUp(MouseEventArgs e){if(e.Button==MouseButtons.Left){drag=false;Capture=false;}}
 protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture)drag=false;base.OnMouseCaptureChanged(e);}

 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x80000|0x8000000|128;return c;}}
 protected override bool ShowWithoutActivation{get{return true;}}
 public Cover(){BackgroundImageLayout=ImageLayout.Stretch;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;BackColor=Color.Black;AutoScaleMode=AutoScaleMode.None;}
 [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h,uint key,byte alpha,uint flags);
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Material(glass);}
}
class App:ApplicationContext{
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("dwmapi.dll")] static extern int DwmFlush();
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 class Panel59:Form{
 Cover target;Action save;int held=-1;
 public Action Language; public Panel59(Cover c,Action s){
 target=c;save=s;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;TopMost=true;ShowInTaskbar=false;DoubleBuffered=true;
 AutoScaleMode=AutoScaleMode.None;Size=new Size(462,138);Font=new Font("Microsoft YaHei UI",14,GraphicsUnit.Pixel);
 using(var p=Cover.Rounded(Width,Height,20))Region=new Region(p);
 KeyPreview=true;KeyDown+=delegate(object o,KeyEventArgs e){if(e.KeyCode==Keys.Escape)Hide();};
 Deactivate+=delegate{Hide();};}
 public void Open(){ Show();Activate();Invalidate();}
 void TextAt(Graphics g,string t,Rectangle r,Color c,bool center){
 TextRenderer.DrawText(g,t,Font,r,c,TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|(center?TextFormatFlags.HorizontalCenter:TextFormatFlags.Left));}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
 using(var fill=new LinearGradientBrush(ClientRectangle,Color.FromArgb(40,46,56),Color.FromArgb(26,30,38),90f))g.FillRectangle(fill,ClientRectangle);
 using(var edge=Cover.Rounded(Width-1,Height-1,20))using(var pen=new Pen(Color.FromArgb(81,89,102)))g.DrawPath(pen,edge);
 Color mint=Color.FromArgb(142,235,214),soft=Color.FromArgb(184,195,207);
 TextAt(g,Lang.T("遮挡框外观","Appearance"),new Rectangle(22,6,150,32),Color.White,false);
 TextAt(g,Lang.T("English","简体中文"),new Rectangle(242,6,102,32),mint,true);
 TextAt(g,Lang.T("重置","Reset"),new Rectangle(354,6,48,32),mint,true);
 using(var pen=new Pen(soft,1.6f)){g.DrawLine(pen,423,17,433,27);g.DrawLine(pen,433,17,423,27);}
 using(var pen=new Pen(Color.FromArgb(35,255,255,255)))g.DrawLine(pen,22,43,440,43);
 for(int i=0;i<2;i++){
 int y=68+i*40,val=i==0?target.radius:target.trans;
 int x=166+(int)Math.Round(val*188.0/(i==0?80:95));
 using(var pen=new Pen(soft,1.5f)){
 if(i==0){g.DrawArc(pen,23,y-7,20,20,180,90);g.DrawLine(pen,33,y-7,38,y-7);g.DrawLine(pen,23,y+3,23,y+8);}
 else{g.DrawEllipse(pen,23,y-7,14,14);using(var b=new SolidBrush(soft))g.FillPie(b,23,y-7,14,14,90,180);}}
 TextAt(g,i==0?Lang.T("圆角","Radius"):target.glass?Lang.T("背景融合","Blend"):Lang.T("透明度","Transparency"),new Rectangle(48,y-15,105,30),Color.White,false);
 using(var b=new SolidBrush(Color.FromArgb(21,255,255,255)))using(var shape=Cover.Rounded(62,26,8)){
 var state=g.Save();g.TranslateTransform(378,y-13);g.FillPath(b,shape);g.Restore(state);}
 TextAt(g,val+(i==0?" px":"%"),new Rectangle(378,y-13,62,26),Color.White,true);
 using(var pen=new Pen(Color.FromArgb(84,95,110),4)){pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,166,y,354,y);pen.Color=mint;g.DrawLine(pen,166,y,x,y);}
 using(var halo=new SolidBrush(Color.FromArgb(held==i?80:28,mint)))g.FillEllipse(halo,x-10,y-10,20,20);
 g.FillEllipse(Brushes.White,x-6,y-6,12,12);
 }}
 void Commit(){target.Invalidate();target.Appearance();save();Invalidate();}
 void Slide(int x){int v=(int)Math.Round(Math.Max(0,Math.Min(188,x-166))*(held==0?80:95)/188.0);
 if(held==0)target.radius=v;else target.trans=v;Commit();}
 bool Track(MouseEventArgs e){return e.X>=155&&e.X<=365&&(Math.Abs(e.Y-68)<=16||Math.Abs(e.Y-108)<=16);}
 protected override void OnMouseDown(MouseEventArgs e){
 if(e.Button!=MouseButtons.Left)return;
 if(e.Y<43){if(e.X>=242&&e.X<=344){Language();return;}if(e.X>=410)Hide();else if(e.X>=352){target.radius=0;target.trans=target.glass?35:0;Commit();}return;}
 if(Track(e)){held=e.Y<88?0:1;Capture=true;Slide(e.X);}}
 protected override void OnMouseMove(MouseEventArgs e){if(held>=0)Slide(e.X);Cursor=held>=0||Track(e)||e.Y<43&&e.X>=242?Cursors.Hand:Cursors.Default;}

 protected override void OnMouseUp(MouseEventArgs e){held=-1;Capture=false;Invalidate();}
 protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture)held=-1;base.OnMouseCaptureChanged(e);}
 }
 Panel59 panel;

 class Bar:Form{
 public Action toggle;
 public Action<int> run;
 public int selected=2;
 public bool locked;
 static readonly string[] zh={"取样","磨砂","纯黑","隐藏","锁定","更多","退出"},eng={"Sample","Frost","Black","Hide","Lock","More","Exit"};
 public string[] names{get{return Lang.en?eng:zh;}}
 int hot=-1,down=-1;
 [DllImport("user32.dll")]static extern bool UpdateLayeredWindow(IntPtr h,IntPtr d,ref Point p,ref Size s,IntPtr src,ref Point o,int key,ref int blend,int flags);
 [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr h);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr h,IntPtr b);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr b);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr h);
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x8080000|128;return c;}}
 protected override void WndProc(ref Message m){if(m.Msg==786){toggle();return;}base.WndProc(ref m);}
 static GraphicsPath Pill(Rectangle r){
 var path=new GraphicsPath();int d=r.Height;
 path.AddArc(r.X,r.Y,d,d,90,180);path.AddArc(r.Right-d,r.Y,d,d,270,180);path.CloseFigure();return path;}
 Rectangle Box(int i){return new Rectangle(11+62*i+(i>=3?16:0)+(Lang.en?(i==1?6:i==2?26:i>=3?28:0)-(i>=4?10:0)-(i>=5?2:0)-(i>=6?12:0):0),11,Lang.en?new int[]{66,80,62,50,58,48,56}[i]:60,34);}
 int Hit(Point p){for(int i=0;i<7;i++)if(Box(i).Contains(p))return i;return -1;}
 protected override void OnMouseMove(MouseEventArgs e){int i=Hit(e.Location);if(i!=hot){hot=i;Cursor=i<0?Cursors.Default:Cursors.Hand;PaintBar();}}
 protected override void OnMouseLeave(EventArgs e){hot=-1;PaintBar();}
 protected override void OnMouseDown(MouseEventArgs e){if(e.Button==MouseButtons.Left){down=Hit(e.Location);PaintBar();}}
 protected override void OnMouseUp(MouseEventArgs e){int i=down;down=-1;PaintBar();if(i>=0&&i==Hit(e.Location)&&e.Button==MouseButtons.Left)run(i);}
 protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);hot=down=-1;PaintBar();}
 public Bitmap Draw(){
 var b=new Bitmap(Width,Height,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 using(var g=Graphics.FromImage(b)){
 g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 Rectangle r=new Rectangle(4,4,Width-9,48);
 for(int i=1;i<=4;i++){var sr=Rectangle.Inflate(r,i,i);sr.Offset(0,2);using(var path=Pill(sr))using(var shadow=new SolidBrush(Color.FromArgb(16,0,0,0)))g.FillPath(shadow,path);}
 using(var body=Pill(r))
 using(var bg=new LinearGradientBrush(r,Color.FromArgb(207,76,87,103),Color.FromArgb(225,16,22,32),90f))
 using(var shine=new LinearGradientBrush(r,Color.FromArgb(95,248,255,255),Color.FromArgb(48,221,243,255),90f))
 using(var pen=new Pen(shine,1.2f)){
 bg.InterpolationColors=new ColorBlend{Positions=new float[]{0,.18f,.72f,1},Colors=new[]{Color.FromArgb(255,65,73,85),Color.FromArgb(255,40,46,56),Color.FromArgb(255,26,30,38),Color.FromArgb(255,32,37,45)}};
 g.FillPath(bg,body);g.DrawPath(pen,body);}
 using(var line=new Pen(Color.FromArgb(65,255,255,255)))g.DrawLine(line,Lang.en?232:204,19,Lang.en?232:204,37);
 using(var font=new Font("Microsoft YaHei UI",Lang.en?13:14,GraphicsUnit.Pixel))
 using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
 for(int i=0;i<7;i++){
 var box=Box(i);bool on=i==selected||i==4&&locked;
 if(on||hot==i){
 Color top=on?Color.FromArgb(164,243,224):i==6?Color.FromArgb(210,221,91,100):Color.FromArgb(80,255,255,255);
 Color bottom=on?Color.FromArgb(116,220,198):i==6?Color.FromArgb(210,147,42,58):Color.FromArgb(22,255,255,255);
 using(var shape=Pill(box))using(var fill=new LinearGradientBrush(box,down==i?bottom:top,bottom,90f))
 using(var edge=new Pen(Color.FromArgb(on?170:60,255,255,255))){g.FillPath(fill,shape);g.DrawPath(edge,shape);}
 }
 using(var ink=new SolidBrush(on?Color.FromArgb(10,54,55):Color.White))
 if(i==5){for(int k=-1;k<=1;k++)g.FillEllipse(ink,box.Left+box.Width/2-2+8*k,box.Top+15,4,4);}else g.DrawString(i==4&&locked?Lang.T("解锁","Unlock"):names[i],font,ink,box,fmt);
 }}
 return b;}
 [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc,int[] info,uint usage,out IntPtr bits,IntPtr section,uint offset);
 byte[] buffer;
 IntPtr Surface(Bitmap b){
 int n=b.Width*b.Height*4;
 if(buffer==null||buffer.Length!=n)buffer=new byte[n];
 var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),System.Drawing.Imaging.ImageLockMode.ReadOnly,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 try{Marshal.Copy(data.Scan0,buffer,0,n);}finally{b.UnlockBits(data);}
 IntPtr bits;
 var h=CreateDIBSection(IntPtr.Zero,new int[]{40,b.Width,-b.Height,0x200001,0,n,0,0,0,0},0,out bits,IntPtr.Zero,0);
 if(h==IntPtr.Zero)throw new System.ComponentModel.Win32Exception();
 Marshal.Copy(buffer,0,bits,n);return h;}

 public void PaintBar(){
 if(!Visible||IsDisposed)return;
 using(var b=Draw()){
 IntPtr dc=CreateCompatibleDC(IntPtr.Zero),hb=Surface(b),old=SelectObject(dc,hb);
 Point pos=Location,zero=Point.Empty;Size sz=Size;int blend=0x1ff0000;
 bool ok=UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref sz,dc,ref zero,0,ref blend,2);
 SelectObject(dc,old);DeleteObject(hb);DeleteDC(dc);
 if(!ok)throw new InvalidOperationException(Lang.T("工具栏绘制失败","Unable to draw toolbar"));}}
 }

 Cover cover=new Cover();Bar bar=new Bar();NotifyIcon tray=new NotifyIcon();
 System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 Bitmap patch,blend;int mode,delay;bool busy,registered;
 

 static Bitmap GlassFill(){var b=new Bitmap(2,2);using(var g=Graphics.FromImage(b))g.Clear(Color.FromArgb(58,58,58));return b;}
 string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GlassMask");
 System.Windows.Forms.Timer saveTimer=new System.Windows.Forms.Timer{Interval=550};
 bool loaded,warned;
 byte[] cached;
 void Schedule(){if(!loaded)return;saveTimer.Stop();saveTimer.Start();}
 void Save(){
 saveTimer.Stop();if(!loaded)return;
 try{
 Directory.CreateDirectory(dir);
 string file=Path.Combine(dir,"desktop.dat"),tmp=file+"."+System.Diagnostics.Process.GetCurrentProcess().Id+".tmp";
 if(mode==0&&cached==null){
 using(var m=new MemoryStream()){
 patch.Save(m,System.Drawing.Imaging.ImageFormat.Png);
 cached=ProtectedData.Protect(m.ToArray(),null,DataProtectionScope.CurrentUser);}}
 using(var w=new BinaryWriter(File.Create(tmp))){
 var r=cover.Bounds;w.Write(59);w.Write(r.Left);w.Write(r.Top);w.Write(r.Width);w.Write(r.Height);w.Write(mode);w.Write(cover.radius);w.Write(cover.normalAlpha);w.Write(cover.glassAlpha);
 if(mode==0){w.Write(cached.Length);w.Write(cached);}
 }
 if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
 }catch{if(!warned){warned=true;tray.ShowBalloonTip(3000,Lang.T("遮喵","Vero"),Lang.T("无法保存设置，请检查本地文件夹权限。","Unable to save settings. Check folder permissions."),ToolTipIcon.Warning);}}
 }
 Rectangle Fit(Rectangle r){
 var screen=Screen.FromRectangle(r).Bounds;
 if(screen.Contains(r))return r;
 int w=Math.Min(screen.Width,r.Width),h=Math.Min(screen.Height,r.Height);
 return new Rectangle(Math.Max(screen.Left,Math.Min(screen.Right-w,r.Left)),Math.Max(screen.Top,Math.Min(screen.Bottom-h,r.Top)),w,h);}
 void Restore(Rectangle fallback){
 Rectangle r=fallback;int n=2;Bitmap img=null;
 try{
 using(var b=new BinaryReader(File.OpenRead(Path.Combine(dir,"desktop.dat")))){
 int ver=b.ReadInt32();if(ver!=57&&ver!=58&&ver!=59)throw new InvalidDataException();
 Rectangle saved=new Rectangle(b.ReadInt32(),b.ReadInt32(),b.ReadInt32(),b.ReadInt32());
 int v=b.ReadInt32();if(ver>=58){cover.radius=Math.Max(0,Math.Min(80,b.ReadInt32()));cover.normalAlpha=Math.Max(0,Math.Min(95,b.ReadInt32()));if(ver==59)cover.glassAlpha=Math.Max(0,Math.Min(95,b.ReadInt32()));}
 if(saved.Width<20||saved.Height<8||saved.Width>65536||saved.Height>65536||Math.Abs((long)saved.X)>100000||Math.Abs((long)saved.Y)>100000||v<0||v>2)throw new InvalidDataException();
 r=Fit(saved);
 if(v==0){
 int len=b.ReadInt32();if(len<=0||len>128*1024*1024||len!=b.BaseStream.Length-b.BaseStream.Position)throw new InvalidDataException();
 cached=b.ReadBytes(len);
 using(var m=new MemoryStream(ProtectedData.Unprotect(cached,null,DataProtectionScope.CurrentUser)))
 using(var png=new Bitmap(m))img=new Bitmap(png);
 }
 n=v;}}
 catch{cached=null;n=2;cover.normalAlpha=0;cover.glassAlpha=35;cover.radius=0;}
 ResetArea(r);patch=img;Apply(n);cover.Appearance();
 }

 void ResetArea(Rectangle r){
 cover.BackgroundImage=null;if(patch!=null)patch.Dispose();if(blend!=null)blend.Dispose();
 patch=null;blend=GlassFill();cover.Bounds=r;Apply(2);}
 static EventWaitHandle wake;
 bool alternate;
 string Shortcut{get{return alternate?"Ctrl + Alt + Shift + H":"Ctrl + Alt + H";}}
 void Place(bool expanded){
 var r=cover.Bounds;var s=Screen.FromRectangle(r).WorkingArea;
 int above=r.Top-s.Top,below=s.Bottom-r.Bottom;
 int need=bar.Height+4+(expanded?panel.Height+3:0);
 bool up=above>=need||(below<need&&above>=below);
 int bx=Math.Max(s.Left,Math.Min(s.Right-bar.Width,r.Left+(r.Width-bar.Width)/2));
 int by=up?r.Top-bar.Height-4:r.Bottom+4;
 int min=s.Top+(expanded&&up?panel.Height+3:0),max=s.Bottom-bar.Height-(expanded&&!up?panel.Height+3:0);
 by=Math.Max(min,Math.Min(max,by));
 bar.Location=new Point(bx,by);
 if(expanded)panel.Location=new Point(bx+4,up?by-panel.Height-3:by+bar.Height+3);
 }
 void Toolbar(){Place(panel.Visible);bar.Show();}
 void Recover(){
 if(busy)return;panel.Hide();if(cover.locked)Run(4);
 cover.Bounds=Fit(cover.Bounds);cover.Show();Toolbar();delay=-75;}
 void Recenter(){
 if(busy)return;var s=Screen.FromPoint(Cursor.Position).WorkingArea;
 cover.Bounds=new Rectangle(s.Left+s.Width/6,s.Bottom-s.Height/5,s.Width*2/3,Math.Max(60,s.Height/9));Recover();}

 void Apply(int n){
 mode=n;cover.BackgroundImage=n==0?patch:n==1?blend:null;cover.Material(n==1);panel.Invalidate();
 bar.selected=n;bar.PaintBar();Schedule();
 }
 void Toggle(){if(busy||blend==null)return;panel.Hide();bar.Hide();delay=0;if(cover.Visible){cover.Hide();tray.ShowBalloonTip(3500,Lang.T("遮喵 已隐藏","Vero hidden"),registered?Lang.T("双击托盘图标或按 ","Double-click the tray icon or press ")+Shortcut:Lang.T("快捷键不可用，请双击右下角 遮喵 托盘图标恢复","Shortcut unavailable. Double-click the Vero tray icon to restore."),ToolTipIcon.Info);}else{cover.Show();Toolbar();delay=-50;}}
 public void Pick(bool same){

 if(busy)return;busy=true;panel.Hide();bool visible=cover.Visible;bar.Hide();cover.Hide();delay=0;
 try{
 Rectangle screen=SystemInformation.VirtualScreen;
 Rectangle old=cover.Bounds;old.Offset(-screen.X,-screen.Y);
 if(same&&!new Rectangle(Point.Empty,screen.Size).Contains(old)){MessageBox.Show(Lang.T("请先重选遮挡位置。","Move the entire mask onto the screen before sampling."));return;}
 using(var photo=same?new Bitmap(screen.Width,screen.Height):null){
 if(same){DwmFlush();Thread.Sleep(120);using(var g=Graphics.FromImage(photo))g.CopyFromScreen(screen.Location,Point.Empty,screen.Size);}
 using(var p=new Picker(photo,screen,same?old:Rectangle.Empty)){
 if(p.ShowDialog()==DialogResult.OK){
 if(same){var copy=photo.Clone(p.sample,photo.PixelFormat);cover.BackgroundImage=null;if(patch!=null)patch.Dispose();cached=null;patch=copy;Apply(0);}
 else{var r=p.target;r.Offset(screen.Location);ResetArea(r);}
 visible=true;
 }}}
 }catch(Exception ex){MessageBox.Show("操作失败。\n"+ex.Message);}
 finally{busy=false;if(visible){cover.Show();Toolbar();delay=-50;}}
 }
 void Run(int i){if(busy)return;if(i==0)Pick(true);else if(i<3)Apply(i);else if(i==3){Toggle();}else if(i==4){cover.Switch();bar.locked=cover.locked;if(cover.locked){panel.Hide();bar.Hide();tray.ShowBalloonTip(2500,Lang.T("已锁定","Locked"),Lang.T("右键托盘 V 图标选择解锁","Right-click the tray icon to unlock"),ToolTipIcon.Info);}tray.ContextMenuStrip.Items[4].Text=cover.locked?Lang.T("解锁","Unlock"):bar.names[4];bar.PaintBar();}else if(i==5){if(panel.Visible)panel.Hide();else{if(!cover.Visible)Toggle();Toolbar();Place(true);panel.Open();}}else ExitThread();}
 void Language(bool change){
 string path=Path.Combine(dir,"language.txt");
 try{if(change){Lang.en=!Lang.en;Directory.CreateDirectory(dir);File.WriteAllText(path,Lang.en?"en":"zh");}
 else if(File.Exists(path))Lang.en=File.ReadAllText(path).Trim()=="en";}catch{if(change)MessageBox.Show(Lang.T("无法保存语言设置","Could not save language preference."));}
 bar.Text=Lang.T("遮喵","Vero")+" 5.9.6";
 tray.Text=bar.Text+(registered?" · "+Shortcut:Lang.T(" · 双击显隐"," · Double-click to toggle"));
 var items=tray.ContextMenuStrip.Items;
 for(int i=0;i<7;i++)items[i].Text=i==4&&cover.locked?Lang.T("解锁","Unlock"):bar.names[i];
 items[9].Text=Lang.T("恢复默认位置和尺寸","Reset position and size");items[8].Text=Lang.T("English","简体中文");panel.Invalidate();bar.PaintBar();
 }
 int tick; public App(){panel=new Panel59(cover,Schedule);panel.VisibleChanged+=delegate{if(!panel.Visible&&bar.Visible&&!bar.IsDisposed)Place(false);};
 bar.FormBorderStyle=FormBorderStyle.None;bar.StartPosition=FormStartPosition.Manual;bar.TopMost=true;bar.ShowInTaskbar=false;bar.BackColor=Color.FromArgb(26,31,36);bar.Size=new Size(470,59);
 var menu=new ContextMenuStrip();
 bar.run=Run;
 for(int i=0;i<7;i++){int k=i;menu.Items.Add(i==3?"显隐":bar.names[i],null,delegate{Run(k);});}
 menu.Items.Add("-");panel.Language=delegate{Language(true);};menu.Items.Add("English",null,delegate{Language(true);});menu.Items.Add("Reset",null,delegate{Recenter();});
 menu.Opening+=delegate{menu.Items[3].Text=cover.Visible?Lang.T("隐藏遮挡条","Hide mask"):Lang.T("显示遮挡条","Show mask");};
 bar.toggle=Toggle;registered=RegisterHotKey(bar.Handle,1,0x4003,72);if(!registered){alternate=true;registered=RegisterHotKey(bar.Handle,1,0x4007,72);}
 tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);tray.ContextMenuStrip=menu;Language(false);tray.DoubleClick+=delegate{Toggle();};
 saveTimer.Tick+=delegate{Save();};cover.LocationChanged+=delegate{Schedule();if(bar.Visible)Toolbar();};cover.SizeChanged+=delegate{Schedule();if(bar.Visible)Toolbar();};timer.Interval=50;timer.Tick+=delegate{
 if(loaded&&!busy&&wake!=null&&wake.WaitOne(0))Recover();
 if(!busy&&cover.glass&&++tick%3==0)cover.Frost();
 if(panel.Visible||busy||cover.drag||!cover.Visible)return;
 if(cover.locked){if(bar.Visible)bar.Hide();return;}
 Point pt=Cursor.Position;Rectangle r=cover.Bounds;
 if(delay<0){delay++;return;}if(r.Contains(pt)){
 if(!bar.Visible&&++delay>=7){
 Toolbar();}return;}
 if(bar.Visible){Rectangle hit=bar.Bounds;hit.Inflate(5,8);if(hit.Contains(pt))return;bar.Hide();}delay=0;
 };
 timer.Start();timer.Tick+=Start;
 }
 void Start(object sender,EventArgs e){timer.Tick-=Start;var r=Screen.FromPoint(Cursor.Position).WorkingArea;Restore(new Rectangle(r.X+r.Width/6,r.Bottom-r.Height/5,r.Width*2/3,Math.Max(60,r.Height/9)));tray.Visible=true;cover.Show();Toolbar();delay=-80;loaded=true;}
 protected override void ExitThreadCore(){timer.Stop();Save();saveTimer.Dispose();tray.Dispose();if(registered)UnregisterHotKey(bar.Handle,1);panel.Dispose();bar.Dispose();cover.Dispose();if(patch!=null)patch.Dispose();if(blend!=null)blend.Dispose();base.ExitThreadCore();}
 [STAThread]static void Main(string[] args){SetProcessDPIAware();Application.EnableVisualStyles();bool first;using(wake=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\Vero.Desktop.Wake",out first)){if(!first){wake.Set();return;}Application.Run(new App());}}
}



















