using NLog.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace v8file.net
{
    public class LevelTableElm
    {
        public Elm_hdr Ehdr;
        public UInt32 LevelId;
        public UInt32 ParentId;
        public UInt32 Dummy1;
        public UInt32 Dummy2;
        public UInt32 OverrideStyle;
        public UInt32 OverrideWeight;
        public UInt32 OverrideColor;
        public UInt32 OverrideColor1;
        public UInt32 ByLevelStyle;
        public UInt32 ByLevelWeight;
        public UInt32 ByLevelColor;
        public UInt32 ByLevelColor1;
        public float Transparency;
        public Int32 Priority;
        public UInt32 Dummy7;
        public UInt32 LevelCode;
        public Linkage[] Linkages;
        public string LevelName;
        public string LevelDescription;

        public LevelTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            LevelId = br.ReadUInt32();
            ParentId = br.ReadUInt32();
            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            OverrideStyle = br.ReadUInt32();
            OverrideWeight = br.ReadUInt32();
            OverrideColor = br.ReadUInt32();
            OverrideColor1 = br.ReadUInt32();
            ByLevelStyle = br.ReadUInt32();
            ByLevelWeight = br.ReadUInt32();
            ByLevelColor = br.ReadUInt32();
            ByLevelColor1 = br.ReadUInt32();
            Transparency = br.ReadSingle();
            Priority = br.ReadInt32();
            Dummy7 = br.ReadUInt32();
            LevelCode = br.ReadUInt32();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            LevelName = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            LevelDescription = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}LevelId={LevelId}");
            sw.WriteLine($"{ident}LevelName=\"{LevelName}\"");
            sw.WriteLine($"{ident}LevelDescription=\"{LevelDescription}\"");
            sw.WriteLine($"{ident}ParentId={((ParentId == 0xffffffff) ? -1 : ParentId)}");
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}OverrideStyle={OverrideStyle}");
            sw.WriteLine($"{ident}OverrideWeight={OverrideWeight}");
            sw.WriteLine($"{ident}OverrideColor={OverrideColor}");
            sw.WriteLine($"{ident}OverrideColor1={OverrideColor1}");
            sw.WriteLine($"{ident}ByLevelStyle={ByLevelStyle}");
            sw.WriteLine($"{ident}ByLevelWeight={ByLevelWeight}");
            sw.WriteLine($"{ident}ByLevelColor={ByLevelColor}");
            sw.WriteLine($"{ident}ByLevelColor1={ByLevelColor1}");
            sw.WriteLine($"{ident}Transparency={Transparency}");
            sw.WriteLine($"{ident}Priority={Priority}");
            sw.WriteLine($"{ident}Dummy7={Dummy7}");
            sw.WriteLine($"{ident}LevelCode={LevelCode}");
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class FontTableElm
    {
        public Elm_hdr Ehdr;
        public UInt32 Dummy1;
        public UInt32 Dummy2;
        public UInt32 FontNumber;
        public UInt16 NameLength;
        public byte[] NameBytes;
        public string FontName;
        public Linkage[] Linkages;

        public FontTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            FontNumber = br.ReadUInt32();
            NameLength = br.ReadUInt16();
            NameBytes = br.ReadBytes(NameLength);
            FontName = Encoding.Unicode.GetString(NameBytes);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}FontNumber={FontNumber}");
            sw.WriteLine($"{ident}FontName={FontName}");
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class TextStyleTableElm
    {
        public Elm_hdr Ehdr;
        public UInt64 StyleId;
        public UInt32 FontNumber;
        public UInt32 Dummy1;
        public double Width;
        public double Height;
        public double Slant;
        public double LineSpacing;
        public double InterCharSpacing;
        public double UnderlineOffset;
        public double OverlineOffset;
        public double Dummy2;
        public DPoint2d LineOffset;
        public UInt16 Justification;
        public UInt16 Dummy8;
        public UInt16 LineLength;
        public UInt16 Dummy9;
        public UInt16 Dummy10;
        public UInt16 Dummy11;
        public Int32 BackgroudWeight;
        public Int32 BackgroudColor;
        public Int32 BackgroudFillColor;
        public DPoint2d BackgroundBorder;
        public Int32 UnderlineStyle;
        public UInt32 UnderlineWeight;
        public UInt32 UnderlineColor;
        public Int32 OverlineStyle;
        public UInt32 OverlineWeight;
        public UInt32 OverlineColor;
        public UInt32 Dummy4;
        public UInt32 Dummy5;
        public UInt32 Dummy6;
        public UInt32 Dummy7;
        public UInt32 ColorIndex;
        public UInt32 Dummy12;
        public UInt32 Dummy13;
        public UInt32 Dummy14;
        public UInt32 Dummy15;
        public UInt32 Dummy16;
        public UInt16 TextStyleNameLength;
        public string TextStyleName;
        public Linkage[] Linkages;

        public TextStyleTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            StyleId = br.ReadUInt64();              // 0x20
            FontNumber = br.ReadUInt32();           // 0x28
            Dummy1 = br.ReadUInt32();               // 0x2c
            Width = br.ReadDouble();                // 0x30
            Height = br.ReadDouble();               // 0x38
            Slant = br.ReadDouble();                // 0x40
            LineSpacing = br.ReadDouble();          // 0x48
            InterCharSpacing = br.ReadDouble();     // 0x50
            UnderlineOffset = br.ReadDouble();      // 0x58
            OverlineOffset = br.ReadDouble();       // 0x60
            Dummy2 = br.ReadDouble();               // 0x68
            LineOffset = new DPoint2d().Read(br);   // 0x70
            Justification = br.ReadUInt16();        // 0x80
            Dummy8 = br.ReadUInt16();               // 0x82
            LineLength = br.ReadUInt16();           // 0x84
            Dummy9 = br.ReadUInt16();               // 0x86
            Dummy10 = br.ReadUInt16();              // 0x88
            Dummy11 = br.ReadUInt16();              // 0x8a
            BackgroudWeight = br.ReadInt32();       // 0x8c
            BackgroudColor = br.ReadInt32();        // 0x90
            BackgroudFillColor = br.ReadInt32();    // 0x94
            BackgroundBorder = new DPoint2d().Read(br);   // 0x98
            UnderlineStyle = br.ReadInt32();        // 0xa8
            UnderlineWeight = br.ReadUInt32();      // 0xac
            UnderlineColor = br.ReadUInt32();       // 0xb0
            OverlineStyle = br.ReadInt32();         // 0xb4
            OverlineWeight = br.ReadUInt32();       // 0xb8
            OverlineColor = br.ReadUInt32();        // 0xbc
            Dummy4 = br.ReadUInt32();               // 0xc0
            Dummy5 = br.ReadUInt32();               // 0xc4
            Dummy6 = br.ReadUInt32();               // 0xc8
            Dummy7 = br.ReadUInt32();               // 0xcc
            ColorIndex = br.ReadUInt32();           // 0xd0
            Dummy12 = br.ReadUInt32();              // 0xd4
            Dummy13 = br.ReadUInt32();              // 0xd8
            Dummy14 = br.ReadUInt32();              // 0xdc
            Dummy15 = br.ReadUInt32();              // 0xe0
            Dummy16 = br.ReadUInt32();              // 0xe4
            TextStyleNameLength = br.ReadUInt16();  // 0xe8
            var namePosition = br.BaseStream.Position;
            var Data = br.ReadBytes(TextStyleNameLength);
            if ((TextStyleNameLength >= 4) && (Data[0] == 0xff) && (Data[1] == 0xfe) && (Data[2] == 0x01) && (Data[3] == 0x00))
            {
                // skip UTF32 LE BOM
                br.BaseStream.Seek(namePosition + 4, SeekOrigin.Begin);
                TextStyleNameLength -= 4;
            }
            else
            {
                br.BaseStream.Seek(namePosition, SeekOrigin.Begin);
            }

            TextStyleName = System.Text.Encoding.UTF8.GetString(br.ReadBytes(TextStyleNameLength));
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}StyleId={StyleId}");
            sw.WriteLine($"{ident}FontNumber={FontNumber}");
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}Width={Width}");
            sw.WriteLine($"{ident}Height={Height}");
            sw.WriteLine($"{ident}Slant={Slant}");
            sw.WriteLine($"{ident}LineSpacing={LineSpacing}");
            sw.WriteLine($"{ident}InterCharSpacing={InterCharSpacing}");
            sw.WriteLine($"{ident}UnderlineOffset={UnderlineOffset}");
            sw.WriteLine($"{ident}OverlineOffset={OverlineOffset}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}LineOffset > ");
            LineOffset.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Justification={Justification}");
            sw.WriteLine($"{ident}Dummy8={Dummy8}");
            sw.WriteLine($"{ident}LineLength={LineLength}");
            sw.WriteLine($"{ident}Dummy9={Dummy9}");
            sw.WriteLine($"{ident}Dummy10={Dummy10}");
            sw.WriteLine($"{ident}Dummy11={Dummy11}");
            sw.WriteLine($"{ident}BackgroudWeight={BackgroudWeight}");
            sw.WriteLine($"{ident}BackgroudColor={BackgroudColor}");
            sw.WriteLine($"{ident}BackgroudFillColor={BackgroudFillColor}");
            sw.WriteLine($"{ident}BackgroundBorder > ");
            BackgroundBorder.Dump(sw, level + 1);
            sw.WriteLine($"{ident}UnderlineStyle={UnderlineStyle}");
            sw.WriteLine($"{ident}UnderlineWeight={UnderlineWeight}");
            sw.WriteLine($"{ident}UnderlineColor={UnderlineColor}");
            sw.WriteLine($"{ident}OverlineStyle={OverlineStyle}");
            sw.WriteLine($"{ident}OverlineWeight={OverlineWeight}");
            sw.WriteLine($"{ident}OverlineColor={OverlineColor}");
            sw.WriteLine($"{ident}Dummy4={Dummy4}");
            sw.WriteLine($"{ident}Dummy5={Dummy5}");
            sw.WriteLine($"{ident}Dummy6={Dummy6}");
            sw.WriteLine($"{ident}Dummy7={Dummy7}");
            sw.WriteLine($"{ident}ColorIndex={ColorIndex}");
            sw.WriteLine($"{ident}Dummy12={Dummy12}");
            sw.WriteLine($"{ident}Dummy13={Dummy13}");
            sw.WriteLine($"{ident}Dummy14={Dummy14}");
            sw.WriteLine($"{ident}Dummy15={Dummy15}");
            sw.WriteLine($"{ident}Dummy16={Dummy16}");
            sw.WriteLine($"{ident}TextStyleName=\"{TextStyleName}\"");
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class FilterTableElm
    {
        public Elm_hdr Ehdr;
        public UInt32 FilterId;
        public UInt32 ParentFilterId;
        public UInt16 Dummy1;
        public UInt16 FilterType;
        public UInt32 Dummy2;
        public Linkage[] Linkages;

        public FilterTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            FilterId = br.ReadUInt32();
            ParentFilterId = br.ReadUInt32();
            Dummy1 = br.ReadUInt16();
            FilterType = br.ReadUInt16();
            Dummy2 = br.ReadUInt32();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}FilterId={FilterId}");
            sw.WriteLine($"{ident}ParentFilterId={((ParentFilterId == 0xffffffff) ? -1 : ParentFilterId)}");
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}FilterType={FilterType}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class DimStyleTableElm
    {
        public Elm_hdr Ehdr;
        public byte[] BodyBytes = Array.Empty<byte>(); // body between Ehdr end (32 bytes) and AttrOffset start
        public Linkage[] Linkages;

        // REVERSE-ENGINEERED DimensionStyle fields (from IDA decompile of DimStyleEntryHandler::_ProcessProperties @ 0x1807bc010
        // and sub_1807AED70). The DimensionStyle object has an 8-byte vftable at offset 0 which is NOT stored in the DGN file,
        // so file body offset = object offset - 8 in the LOW region only. This rule does NOT hold for the whole object:
        // the property getters read object offsets up to 0x3D0 while a sampled body is only 0x2D8 bytes, so the object also
        // holds computed/cached members. See C:\temp\v8re\dimstyle_props.csv (property id -> object offset/width/mask/shift).
        //
        // REA-proven accesses (object offsets including vftable):
        //   Object+0xA8 (168): DWORD flags, bit 0x400 checked        -> File body 0xA0 (160)
        //   Object+0x134 (308): DWORD weight                           -> File body 0x12C (300)
        //   Object+0x138 (312): DWORD weight                           -> File body 0x130 (304)
        //   Object+0x198 (408): WORD flags (bits 0x0008,0x0080,0x0004,0x0040) -> File body 0x190 (400)
        //   Object+0x1A4 (420): DWORD weight/color                     -> File body 0x19C (412)
        //   Object+0x1A8 (428): DWORD weight/color                     -> File body 0x1A0 (416)
        //   Object+0x1B0 (432): DWORD weight                           -> File body 0x1A8 (424)
        //   Object+0x1B4 (436): DWORD weight/color                     -> File body 0x1AC (428)
        //   Name is NOT in body - it's a string linkage (GetName uses ExtractNamedStringLinkageByIndex index 1)

        public UInt32 FlagsDword;           // body+0xA0 (tentative): DimensionStyle flags (bit 0x400 at object+0xA8)
        public UInt32 WeightAt0x12C;        // body+0x12C (tentative): object+0x134 weight
        public UInt32 WeightAt0x130;        // body+0x130 (tentative): object+0x138 weight
        public UInt16 FlagsWordAt0x190;     // body+0x190 (tentative): object+0x198 WORD flags
        public UInt32 WeightColorAt0x19C;   // body+0x19C (tentative): object+0x1A4 weight/color
        public UInt32 WeightColorAt0x1A0;   // body+0x1A0 (tentative): object+0x1A8 weight/color
        public UInt32 WeightAt0x1A8;        // body+0x1A8 (tentative): object+0x1B0 weight
        public UInt32 WeightColorAt0x1AC;   // body+0x1AC (tentative): object+0x1B4 weight/color

        public DimStyleTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);

            // Capture raw body bytes between Ehdr end and AttrOffset start
            long bodyStart = br.BaseStream.Position;
            long attrStart = Ehdr.HeaderPosition + 2 * Ehdr.AttrOffset;
            int bodyLen = (int)(attrStart - bodyStart);
            if (bodyLen > 0)
            {
                BodyBytes = br.ReadBytes(bodyLen);
            }
            else
            {
                BodyBytes = Array.Empty<byte>();
            }

            // Parse tentative DimensionStyle fields from body
            if (BodyBytes.Length >= 0xA4)
            {
                FlagsDword = BitConverter.ToUInt32(BodyBytes, 0xA0);
            }
            if (BodyBytes.Length >= 0x130)
            {
                WeightAt0x12C = BitConverter.ToUInt32(BodyBytes, 0x12C);
                WeightAt0x130 = BitConverter.ToUInt32(BodyBytes, 0x130);
            }
            if (BodyBytes.Length >= 0x192)
            {
                FlagsWordAt0x190 = BitConverter.ToUInt16(BodyBytes, 0x190);
            }
            if (BodyBytes.Length >= 0x1B0)
            {
                WeightColorAt0x19C = BitConverter.ToUInt32(BodyBytes, 0x19C);
                WeightColorAt0x1A0 = BitConverter.ToUInt32(BodyBytes, 0x1A0);
                WeightAt0x1A8 = BitConverter.ToUInt32(BodyBytes, 0x1A8);
            }
            if (BodyBytes.Length >= 0x1B0)
            {
                WeightColorAt0x1AC = BitConverter.ToUInt32(BodyBytes, 0x1AC);
            }

            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (BodyBytes.Length > 0)
            {
                sw.WriteLine($"{ident}BodyLength={BodyBytes.Length} (0x{BodyBytes.Length:X})");
                sw.WriteLine($"{ident}BodyHex=");
                for (int i = 0; i < BodyBytes.Length; i += 16)
                {
                    int remaining = Math.Min(16, BodyBytes.Length - i);
                    var hex = new List<string>();
                    var asc = new List<char>();
                    for (int j = 0; j < remaining; j++)
                    {
                        hex.Add(BodyBytes[i + j].ToString("X2"));
                        asc.Add((BodyBytes[i + j] >= 32 && BodyBytes[i + j] < 127) ? (char)BodyBytes[i + j] : '.');
                    }
                    sw.WriteLine($"{ident}  {i:X4}: {string.Join(" ", hex).PadRight(48)}  {new string(asc.ToArray())}");
                }
                if (FlagsDword != 0 || WeightAt0x12C != 0 || WeightAt0x130 != 0 || FlagsWordAt0x190 != 0 ||
                    WeightColorAt0x19C != 0 || WeightColorAt0x1A0 != 0 || WeightAt0x1A8 != 0 || WeightColorAt0x1AC != 0)
                {
                    sw.WriteLine($"{ident}DimStyle Fields (TENTATIVE - from IDA REA):");
                    sw.WriteLine($"{ident}  FlagsDword(@0xA0 body)={FlagsDword} (0x{FlagsDword:X8})");
                    sw.WriteLine($"{ident}  WeightAt0x12C(@0x12C body)={WeightAt0x12C} (0x{WeightAt0x12C:X8})");
                    sw.WriteLine($"{ident}  WeightAt0x130(@0x130 body)={WeightAt0x130} (0x{WeightAt0x130:X8})");
                    sw.WriteLine($"{ident}  FlagsWord@0x190(@0x190 body)=0x{FlagsWordAt0x190:X4}");
                    sw.WriteLine($"{ident}  WeightColor@0x19C(@0x19C body)={WeightColorAt0x19C} (0x{WeightColorAt0x19C:X8})");
                    sw.WriteLine($"{ident}  WeightColor@0x1A0(@0x1A0 body)={WeightColorAt0x1A0} (0x{WeightColorAt0x1A0:X8})");
                    sw.WriteLine($"{ident}  Weight@0x1A8(@0x1A8 body)={WeightAt0x1A8} (0x{WeightAt0x1A8:X8})");
                    sw.WriteLine($"{ident}  WeightColor@0x1AC(@0x1AC body)={WeightColorAt0x1AC} (0x{WeightColorAt0x1AC:X8})");
                }
            }
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class MLineStyleTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public MLineStyleTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class LStyleNameTableElm
    {
        public Elm_hdr Ehdr;
        public UInt32[] Dummy;
        public UInt32 LineStyleEntryId;
        public string LineStyleName;
        public Linkage[] Linkages;

        public LStyleNameTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dummy = new UInt32[15];
            for (int i = 0; i < 15; i++)
            {
                Dummy[i] = br.ReadUInt32();
            }
            LineStyleEntryId = br.ReadUInt32();
            LineStyleName = System.Text.Encoding.UTF8.GetString(br.ReadBytes(0x80));
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}LineStyleEntryId={LineStyleEntryId}");
            sw.WriteLine($"{ident}LineStyleName={LineStyleName.Replace("\x00", "")}");
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class LStyleDefTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public LStyleDefTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class DictionaryTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public DictionaryTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class RegAppTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public RegAppTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class ColorBookTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public ColorBookTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class SymbolStyleTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public SymbolStyleTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class ColorBookElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public ColorBookElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class MaterialPaletteTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public MaterialPaletteTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class LevelNameDictionaryTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public LevelNameDictionaryTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class AnimationParameterTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public AnimationParameterTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class AnimationScheduleInfoTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public AnimationScheduleInfoTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class RenderSetupTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public RenderSetupTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class LightSetupTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public LightSetupTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }

    public class NamedPresentationTableElm
    {
        public Elm_hdr Ehdr;
        public Linkage[] Linkages;

        public NamedPresentationTableElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
            if (V8FileLoader.Xattributes.ContainsKey(Ehdr.UniqueId))
            {
                var xattributes = V8FileLoader.Xattributes[Ehdr.UniqueId];
                if (xattributes != null)
                {
                    sw.WriteLine($"{ident}XAttribute Linkages > ({xattributes.Count} items)");
                    foreach (var xattribute in xattributes)
                    {
                        xattribute.Dump(sw, level + 1);
                    }
                }
            }
        }
    }
}
