using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.ComponentModel;
using Microsoft.Win32.SafeHandles;
namespace Commander64 {
internal static class WindowsPathResolver {
 const uint MountPoint=0xA0000003, GetReparsePoint=0x000900A8;
 [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
 static extern SafeFileHandle CreateFile(string name,uint access,uint share,IntPtr security,uint disposition,uint flags,IntPtr template);
 [DllImport("kernel32.dll",SetLastError=true)]
 [return:MarshalAs(UnmanagedType.Bool)]
 static extern bool DeviceIoControl(SafeFileHandle h,uint code,IntPtr input,uint inputSize,[Out] byte[] output,uint outputSize,out uint returned,IntPtr overlapped);
 static string JunctionTarget(string path){
  using(var h=CreateFile(path,0,7,IntPtr.Zero,3,0x02200000,IntPtr.Zero)){
   if(h.IsInvalid)throw new Win32Exception(Marshal.GetLastWin32Error());
   byte[] b=new byte[16384]; uint n;
   if(!DeviceIoControl(h,GetReparsePoint,IntPtr.Zero,0,b,(uint)b.Length,out n,IntPtr.Zero))throw new Win32Exception(Marshal.GetLastWin32Error());
   if(n<8)throw new IOException(Lang.B("Ungültige Reparse-Daten.","Invalid reparse data."));
   if(BitConverter.ToUInt32(b,0)!=MountPoint) return null;
   int len=BitConverter.ToUInt16(b,4);
   if(n<16||len<8||len+8>n)throw new IOException(Lang.B("Ungültige Junction-Daten.","Invalid junction data."));
   int offset=BitConverter.ToUInt16(b,8), count=BitConverter.ToUInt16(b,10);
   if(count==0||(offset%2)!=0||(count%2)!=0||offset+count>len-8)throw new IOException(Lang.B("Ungültiger Junction-Zielpfad.","Invalid junction target path."));
   string target=Encoding.Unicode.GetString(b,16+offset,count);
   if(target.IndexOf('\0')>=0)throw new IOException(Lang.B("Ungültiger Junction-Zielpfad.","Invalid junction target path."));
   if(target.StartsWith(@"\??\",StringComparison.Ordinal))target=target.Substring(4);
   // Only absolute local DOS-drive paths. No device namespaces, volume mounts or network redirection.
   if(target.Length<3||!((target[0]>='A'&&target[0]<='Z')||(target[0]>='a'&&target[0]<='z'))||target[1]!=':'||target[2]!='\\'||target.IndexOf(':',2)>=0) return null;
   return Path.GetFullPath(target);
  }
 }
 public static string Resolve(string input){
  string full=Path.GetFullPath(input);
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  for(int hop=0;hop<32;hop++){
   if(!seen.Add(full))throw new IOException(Lang.B("Zirkulärer Verzeichnisverweis.","Circular directory link."));
   string root=Path.GetPathRoot(full), current=root;
   string[] parts=full.Substring(root.Length).Split(new[]{'\\','/'},StringSplitOptions.RemoveEmptyEntries);
   bool changed=false;
   for(int i=0;i<parts.Length;i++){
    current=Path.Combine(current,parts[i]);
    FileAttributes a=File.GetAttributes(current);
    if((a&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=(FileAttributes.Directory|FileAttributes.ReparsePoint))continue;
    string target=JunctionTarget(current);
    if(target==null)continue; // Other tags retain normal OS semantics.
    for(int j=i+1;j<parts.Length;j++)target=Path.Combine(target,parts[j]);
    full=Path.GetFullPath(target);changed=true;break;
   }
   if(!changed)return full;
  }
  throw new IOException(Lang.B("Zu viele Verzeichnisverweise (maximal 32).","Too many directory links (maximum 32)."));
 }
}
}
