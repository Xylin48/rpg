using System;
using System.IO;
using System.Globalization;
using System.Text;
namespace LifeSim.Engine;
public static class PpmImporter
{
    // Reference interchange format: binary P6, 8-bit RGB, LF or CRLF header.
    public static TextureData Read(Stream stream)
    {
        int delimiter=0;
        string Token()
        {
            int c;
            do {
                c=stream.ReadByte();
                if(c=='#') { do { c=stream.ReadByte(); } while(c>=0 && c!='\n'); }
            } while(c>=0 && char.IsWhiteSpace((char)c));
            var token=new StringBuilder();
            while(c>=0 && !char.IsWhiteSpace((char)c))
            {
                if(token.Length>=64) throw new FormatException("Invalid PPM header token.");
                token.Append((char)c); c=stream.ReadByte();
            }
            delimiter=c;
            if(token.Length==0 || c<0) throw new EndOfStreamException();
            return token.ToString();
        }
        if(Token()!="P6") throw new FormatException("Expected binary PPM.");
        int width=int.Parse(Token(),CultureInfo.InvariantCulture);
        int height=int.Parse(Token(),CultureInfo.InvariantCulture);
        if(width<=0 || height<=0 || width>8192 || height>8192 || Token()!="255")
            throw new FormatException("Unsupported texture dimensions or channel depth.");
        // CRLF is accepted as a single line ending by this importer.
        if(delimiter=='\r' && stream.ReadByte()!='\n') throw new FormatException("Expected LF after CR.");
        var pixels=new byte[checked(width*height*3)];
        stream.ReadExactly(pixels);
        return new TextureData(width,height,pixels);
    }
}
