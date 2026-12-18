# All launchers derive from the same original painting. Sizes match the
# Windows Godot 4.6.3 template and Android's adaptive icon safe area.
function New-AndroidLauncherIcons {
    $output = Join-Path $script:GodotProject '.godot/launcher'
    New-Item -ItemType Directory -Path $output -Force | Out-Null
    $source = [Drawing.Bitmap]::new((Join-Path $script:GodotProject 'icon.png'))
    $layer = [Drawing.Bitmap]::new(432,432)
    $canvas = [Drawing.Graphics]::FromImage($layer)
    try {
        $canvas.Clear([Drawing.Color]::FromArgb(4,6,24))
        $layer.Save("$output/background.png",[Drawing.Imaging.ImageFormat]::Png)
        $canvas.Clear([Drawing.Color]::Transparent)
        $canvas.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $canvas.DrawImage($source,84,84,264,264)
        $layer.Save("$output/foreground.png",[Drawing.Imaging.ImageFormat]::Png)
        # Android themed icons use the alpha channel as a mask.
        for ($y=84; $y -lt 348; $y++) {
            for ($x=84; $x -lt 348; $x++) {
                $c=$layer.GetPixel($x,$y)
                $opacity=[Math]::Clamp([int](($c.R+2*$c.G+$c.B-220)*0.75),0,255)
                $layer.SetPixel($x,$y,[Drawing.Color]::FromArgb($opacity,255,255,255))
            }
        }
        $layer.Save("$output/monochrome.png",[Drawing.Imaging.ImageFormat]::Png)
    } finally {
        $canvas.Dispose()
        $layer.Dispose()
        $source.Dispose()
    }
}

function Set-WindowsLauncherIcon([string]$Executable) {
    # The Windows exporter does not require an external resource editor.
    # Retain the template's icon group name, language and six standard IDs.
    if (-not ('WarLauncher.Resources' -as [type])) {
        Add-Type -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
namespace WarLauncher {
    public static class Resources {
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        static extern IntPtr BeginUpdateResource(string path, bool clear);
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        static extern bool UpdateResource(IntPtr handle, IntPtr type, IntPtr name, ushort lang, byte[] data, int length);
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        static extern bool UpdateResource(IntPtr handle, IntPtr type, string name, ushort lang, byte[] data, int length);
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        static extern bool EndUpdateResource(IntPtr handle, bool discard);
        public static void Write(string path, byte[][] images, byte[] group) {
            IntPtr handle = BeginUpdateResource(path, false);
            if (handle == IntPtr.Zero) throw new Win32Exception();
            bool discard = true;
            try {
                for (int i=0; i<images.Length; i++)
                    if (!UpdateResource(handle,(IntPtr)3,(IntPtr)(i+1),1033,images[i],images[i].Length))
                        throw new Win32Exception();
                if (!UpdateResource(handle,(IntPtr)14,"GODOT_ICON",1033,group,group.Length))
                    throw new Win32Exception();
                discard = false;
            } finally {
                if (!EndUpdateResource(handle,discard)) throw new Win32Exception();
            }
        }
    }
}
'@
    }
    $source = [Drawing.Bitmap]::new((Join-Path $script:GodotProject 'icon.png'))
    $group = [IO.BinaryWriter]::new([IO.MemoryStream]::new())
    $images = [Collections.Generic.List[byte[]]]::new()
    try {
        $group.Write([uint16]0)
        $group.Write([uint16]1)
        $group.Write([uint16]6)
        foreach ($size in 16,32,48,64,128,256) {
            $bitmap=[Drawing.Bitmap]::new($size,$size)
            $graphics=[Drawing.Graphics]::FromImage($bitmap)
            $png=[IO.MemoryStream]::new()
            try {
                $graphics.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $graphics.DrawImage($source,0,0,$size,$size)
                $bitmap.Save($png,[Drawing.Imaging.ImageFormat]::Png)
                $images.Add($png.ToArray())
                $group.Write([byte]($size % 256))
                $group.Write([byte]($size % 256))
                $group.Write([uint16]0)
                $group.Write([uint16]1)
                $group.Write([uint16]32)
                $group.Write([int]$png.Length)
                $group.Write([uint16]$images.Count)
            } finally {
                $graphics.Dispose()
                $bitmap.Dispose()
                $png.Dispose()
            }
        }
        [WarLauncher.Resources]::Write($Executable,$images.ToArray(),$group.BaseStream.ToArray())
    } finally {
        $source.Dispose()
        $group.Dispose()
    }
}
