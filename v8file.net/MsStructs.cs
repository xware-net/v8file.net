using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ModelId = System.UInt32;
using T_Adouble = System.Double;

namespace v8file.net
{
    public struct Cache
    {
        public int Size;
        public byte[] Bytes;
    };

    public struct DgnCache
    {
        public bool Valid;
        public int ModelNum;
        public DgnFileObj DgnFileObj;
        public string ModelName;                    // name of the model
        public Cache ModelCache;                    // load the Dgn^Mh
        public int NumControlCaches;
        public Cache[] ControlCaches;               // load the Dgn^C...
        public int NumControlAttributesCaches;
        public Cache[] ControlAttributesCaches;     // load the Dgn^CA...
        public int NumGraphicCaches;
        public Cache[] GraphicCaches;               // load the Dgn^G...
        public int NumGraphicAttributesCaches;
        public Cache[] GraphicAttributesCaches;     // load the Dgn^GA...
    };

    public struct ModelHeaderElm
    {
        public Elm_hdr Ehdr;
        public UInt16 SignatureWord;           // 0x20
        public UInt16 ModelType;               // 0x22
        public UInt32 Dummy2;                  // 0x24
        public UInt32 Dummy3;                  // 0x28
        public UInt32 Dummy4;                  // 0x2c
        public UInt32 Dummy5;                  // 0x30
        public ModelInfoSettings1 SettingFlags1;           // 0x34
        public ModelInfoSettings SettingsFlags;           // 0x38
        public UInt32 GridPerReference;        // 0x3c
        public UnitFlags StorageUnitFlags;     // 0x40                   
        public ModelInfoProperties PropertyFlags;           // 0x44
        public UnitFlags MasterUnitFlags;      // 0x48
        public UnitFlags SubUnitFlags;         // 0x4c
        public double MuNumerator;             // 0x50
        public double MuDenominator;           // 0x58
        public double SuNumerator;             // 0x60
        public double SuDenominator;           // 0x68
        public DPoint3d GlobalOrigin;          // 0x70
        public double LastModified; /* last time this element was changed */    // 0x88
        public ScanRange Rng;                  // 0x90
        public Int64 Y6;                       // 0xc0
        public Int64 Y7;                       // 0xc8
        public Int64 Y8;                       // 0xd0 // at this offset it is the CellLibrayType !!
        public Int64 Y9;                       // 0xd8
        public double UorsPerStorage;          // 0xe0
        public double StNumerator;             // 0xe8
        public double StDenominator;           // 0xf0
        public double SolidExtent;             // 0xf8
        public UInt64 AcsElementId;            // 0x100
        public DPoint3d AcsOrigin;             // 0x108
        public RotMatrix AcsRotMatrix;         // 0x120
        public double RoundoffUnit;            // 0x168
        public double UorPerGrid;              // 0x170
        public double GridRatio;               // 0x178
        public DPoint2d GridBase;              // 0x180
        public DPoint3d InsertionBase;         // 0x190
        public double RoundoffRatio;           // 0x1a8
        public double LineStyleScale;          // 0x1b0
        public double GridAngle;               // 0x1b8
        public RgbColorDef BackgroundColor;    // 0x1c0
        private byte Pad1;
        private Int32 Pad2;
        public double AcsScale;                // 0x1c8
        public double Transparency;            // 0x1d0
        public double Azimuth;                 // 0x1d8
        public double DirectionBaseDir;        // 0x1e0
        public double Z30;                     // 0x1e8
        public Linkage[] Linkages;             // 0x1f0

        public ModelHeaderElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            SignatureWord = br.ReadUInt16();
            ModelType = br.ReadUInt16();
            Dummy2 = br.ReadUInt32();
            Dummy3 = br.ReadUInt32();
            Dummy4 = br.ReadUInt32();
            Dummy5 = br.ReadUInt32();
            SettingFlags1 = new ModelInfoSettings1().Read(br); //br.ReadUInt32();
            SettingsFlags = new ModelInfoSettings().Read(br); //br.ReadUInt32();
            GridPerReference = br.ReadUInt32();
            StorageUnitFlags = new UnitFlags().Read(br);
            PropertyFlags = new ModelInfoProperties().Read(br); //br.ReadUInt32();
            MasterUnitFlags = new UnitFlags().Read(br);
            SubUnitFlags = new UnitFlags().Read(br);
            MuNumerator = br.ReadDouble();
            MuDenominator = br.ReadDouble();
            SuNumerator = br.ReadDouble();
            SuDenominator = br.ReadDouble();
            GlobalOrigin = new DPoint3d().Read(br);
            LastModified = br.ReadDouble();
            Rng = new ScanRange().Read(br);
            Y6 = br.ReadInt64();
            Y7 = br.ReadInt64();
            Y8 = br.ReadInt64();
            Y9 = br.ReadInt64();
            UorsPerStorage = br.ReadDouble();
            StNumerator = br.ReadDouble();
            StDenominator = br.ReadDouble();
            SolidExtent = br.ReadDouble();
            AcsElementId = br.ReadUInt64();
            AcsOrigin = new DPoint3d().Read(br);
            AcsRotMatrix = new RotMatrix().Read(br);
            RoundoffUnit = br.ReadDouble();
            UorPerGrid = br.ReadDouble();
            GridRatio = br.ReadDouble();
            GridBase = new DPoint2d().Read(br);
            InsertionBase = new DPoint3d().Read(br);
            RoundoffRatio = br.ReadDouble();
            LineStyleScale = br.ReadDouble();
            GridAngle = br.ReadDouble();
            BackgroundColor = new RgbColorDef().Read(br);
            Pad1 = br.ReadByte();
            Pad2 = br.ReadInt32();
            AcsScale = br.ReadDouble();
            Transparency = br.ReadDouble();
            Azimuth = br.ReadDouble();
            DirectionBaseDir = br.ReadDouble();
            Z30 = br.ReadDouble();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }
    };

    public struct UnitDefinition
    {
        public UnitBase Base;
        public UnitSystem System;
        public double Numerator;
        public double Denominator;
        public string Label;

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Base={Base}");
            sw.WriteLine($"{ident}System={System}");
            sw.WriteLine($"{ident}Numerator={Numerator}");
            sw.WriteLine($"{ident}Denominator={Denominator}");
            sw.WriteLine($"{ident}Label=\"{Label}\"");
        }
    };

    public struct ModelInfo
    {
        public int ModelId;
        public string ModelName;
        public string ModelDescription;
        public string DefaultRefLogical;
        public int LibraryType; // 3
        public CellLibraryType CellLibraryType; // 3
        public int ModelType;   // 1
        public DgnModelType DgnModelType; // 1
        public double UorPerMaster;
        public double UorPerSub;
        public double SubPerMaster;
        public double UorPerStorage;
        public UnitDefinition StorageUnit;
        public UnitDefinition MasterUnit;
        public UnitDefinition SubUnit;
        public string MasterUnitLabel;
        public string SubUnitLabel;
        public DPoint3d GlobalOrigin;   // 4
        public DPoint3d InsertionBase;  // 5
        public double UorPerGrid;
        public UInt32 GridPerReference;
        public double GridRatio;
        public DPoint2d GridBase;
        public double GridAngle;
        public double RoundOffUnit;
        public double RoundOffRatio;
        public double Azimuth;
        public double SolidExtent;
        public double LineStyleScale;
        public double LastModified;
        public UInt64 AcsElementId; // 6
        public DPoint3d AcsOrigin;  // 7
        public RotMatrix AcsRotMatrix;  // 8
        public ScanRange Rng;
        public double DirectionBaseDir;
        public double Transparency;
        public RgbColorDef BackgroundColor;
        public double AcsScale;     // 9
        public int AcsType;   // 2  
        public ACSType ACSType; // 2
        public ModelInfoSettings1 SettingFlags1;
        public ModelInfoSettings SettingFlags;
        public ModelInfoProperties PropertyFlags;
        public Int64 I1;
        public Int64 I2;
        public Int64 I3;
        public double D;
        public int Dummy0;
        public int Dummy3;
        public int Dummy;
        public SheetModelLinkage SheetDef;
        public SheetScaleLinkage SheetScale;
        public string SheetName;
        public Linkage[] Linkages;

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}ModelId={ModelId}");
            sw.WriteLine($"{ident}ModelName=\"{ModelName}\"");
            sw.WriteLine($"{ident}ModelDescription=\"{ModelDescription}\"");
            sw.WriteLine($"{ident}DgnModelType={DgnModelType}");
            sw.WriteLine($"{ident}CellLibraryType={CellLibraryType}");
            sw.WriteLine($"{ident}StorageUnit >");
            StorageUnit.Dump(sw, level + 1);
            sw.WriteLine($"{ident}MasterUnit >");
            MasterUnit.Dump(sw, level + 1);
            sw.WriteLine($"{ident}SubUnit >");
            SubUnit.Dump(sw, level + 1);
            sw.WriteLine($"{ident}...");
            sw.WriteLine($"{ident}GlobalOrigin >");
            GlobalOrigin.Dump(sw, level + 1);
            sw.WriteLine($"{ident}SolidExtent={SolidExtent}");
            sw.WriteLine($"{ident}Rng >");
            Rng.Dump(sw, level + 1);
            sw.WriteLine($"{ident}...");
            sw.WriteLine($"{ident}GridPerReference={GridPerReference}");
            sw.WriteLine($"{ident}GridRatio={GridRatio}");
            sw.WriteLine($"{ident}GridAngle={GridAngle}");
            sw.WriteLine($"{ident}GridBase >");
            GridBase.Dump(sw, level + 1);
            sw.WriteLine($"{ident}...");
            sw.WriteLine($"{ident}ACSType={ACSType}");
            sw.WriteLine($"{ident}AcsOrigin >");
            AcsOrigin.Dump(sw, level + 1);
            sw.WriteLine($"{ident}AcsRotMatrix >");
            AcsRotMatrix.Dump(sw, level + 1);
            sw.WriteLine($"{ident}AcsElementId={AcsElementId}");
            sw.WriteLine($"{ident}...");
            sw.WriteLine($"{ident}RoundOffUnit={RoundOffUnit}");
            sw.WriteLine($"{ident}RoundOffRatio={RoundOffRatio}");
            sw.WriteLine($"{ident}Azimuth={Azimuth}");
            sw.WriteLine($"{ident}LineStyleScale={LineStyleScale}");
            sw.WriteLine($"{ident}DirectionBaseDir={DirectionBaseDir}");
            sw.WriteLine($"{ident}Transparency={Transparency}");
            sw.WriteLine($"{ident}BackgroundColor >");
            BackgroundColor.Dump(sw, level + 1);
            sw.WriteLine($"{ident}LineStyleScale={LineStyleScale}");
            sw.WriteLine($"{ident}InsertionBase >");
            InsertionBase.Dump(sw, level + 1);
            sw.WriteLine($"{ident}SettingFlags >");
            SettingFlags.Dump(sw, level + 1);
            sw.WriteLine($"{ident}SettingFlags1 >");
            SettingFlags1.Dump(sw, level + 1);
            sw.WriteLine($"{ident}PropertyFlags >");
            PropertyFlags.Dump(sw, level + 1);
            sw.WriteLine($"{ident}...");
            if (DgnModelType == DgnModelType.Sheet)
            {
                sw.WriteLine($"{ident}SheetName={SheetName}");
            }

            if (Linkages.Length > 0)
            {
                sw.WriteLine($"{ident}Attribute Linkages > ({Linkages.Length} items)");
                for (int i = 0; i < Linkages.Length; i++)
                {
                    Linkages[i].LinkageDump(sw, level + 1);
                }
            }
        }
    };

    /// <summary>
    /// The 20 bytes that precede the (compressed) header payload inside the
    /// physical top-level "Dgn~H" stream. The stream reader
    /// (DgnPlatform5.dll sub_1803441B0) reads exactly 20 bytes into
    /// {flags, compressionLevel, encryptionData[16]}, masks the flags with
    /// 0xFFE1 and hashes them; the remaining bytes decompress to a
    /// <see cref="DesignHeader"/> (0x628 bytes).
    /// The extractor writes these 20 bytes to "prefix@Dgn~H".
    /// </summary>
    public struct DgnV8HeaderPrefix
    {
        public UInt16 Flags;                        // 0x00: masked with 0xFFE1 by the reader
        public UInt16 CompressionLevel;             // 0x02: 4 in every corpus file
        public byte[] EncryptionData;               // 0x04: 16 bytes, all zero when unencrypted

        public void Read(BinaryReader br)
        {
            Flags = br.ReadUInt16();
            CompressionLevel = br.ReadUInt16();
            EncryptionData = br.ReadBytes(16);
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}v8hdr.Flags={Flags} (0x{Flags:X4})");
            sw.WriteLine($"{ident}v8hdr.CompressionLevel={CompressionLevel}");
            sw.WriteLine($"{ident}v8hdr.EncryptionData={string.Join(" ", EncryptionData.Select(b => b.ToString("X2")))}");
        }
    };

    /// <summary>
    /// Cached copy of the V8 <c>DesignFileHeader</c> stored in the top-level
    /// "Dgn~H" stream (0x628 = 1576 bytes, identical in every V8 DGN). The same
    /// structure is embedded in memory at <c>DgnFile + 0x10</c>; the file
    /// offsets below therefore equal <c>DgnFile - 0x10</c>.
    ///
    /// Names and offsets are proven against DgnPlatform5.dll:
    ///  - DgnFileHashDump prints baseRev/flags/originalFormat/primaryApplicationID/
    ///    encryptionPrefs/revNoFmt/fileFormatMinorVersion/encryptedByFormatMinorVersion
    ///    from exactly these offsets,
    ///  - DgnFileIO::InitializeHeader writes major/minor/fileFormat/highestModelId/
    ///    defaultModelId/highestElementId/fileTime,
    ///  - the dgnFileObj_* accessor block exposes highestElementId, nextGraphicGroup,
    ///    nextTextNode, defaultModelId and the version triple,
    ///  - 0x110 is proven to be the default model's 3D flag by a 201-file
    ///    differential against ModelInfoProperties.Is3D (report section 11.4).
    /// See DGN_Element_Property_Report.md section 11.
    /// </summary>
    public struct DesignHeader
    {
        public int Length;                          // bytes actually read from Dgn~H (normally 0x628)

        public UInt32 DefaultModelIs3D;             // 0x110: 1 iff the default model (see DefaultModelId) is 3D
        public int MajorVersion;                    // 0x114: 8 in every V8 file
        public int MinorVersion;                    // 0x118: 5/9/102/103/104/202 in the corpus
        public int DesignFileType;                  // 0x11c: DgnFileFormatType (V8 = 2)
        public int HighestModelId;                  // 0x120: -1 when the file has no models
        public int DefaultModelId;                  // 0x124: 0 for most files
        public ulong HighestElementId;              // 0x128: high-water mark for element IDs
        public double LastSavedTime;                // 0x130: Unix milliseconds (double)
        public uint NextGraphicGroup;               // 0x138: 1-based graphic group counter
        public uint NextTextNode;                   // 0x13c: 1-based text node counter
        public uint RevisionNumber;                 // 0x140: document revision counter; equals OLE SummaryInformation PID 9

        public uint ModelWriteCount;                // 0x308: incremented by DgnV8FileIO::_WriteModel
        public ushort BaseRev;                      // 0x30c: always 0 in the corpus
        public ushort Flags;                        // 0x310: 1 normally; bit 4 set on one seed file
        public uint OriginalFormat;                 // 0x314: DgnFileFormatType the file was created as (0 = current)
        public uint PrimaryApplicationId;           // 0x320: 0 in the corpus
        public uint EncryptionPrefs;                // 0x324: 0 in the corpus
        public string RevNoFmt;                     // 0x340: 64-byte revision string, empty in the corpus
        public ushort FileFormatMinorVersion;       // 0x388: writer clamps this to >= 1
        public ushort EncryptedByFormatMinorVersion;// 0x38c: 0 in the corpus

        public void Read(BinaryReader br)
        {
            var b = br.ReadBytes(0x628);
            Length = b.Length;

            DefaultModelIs3D = U32(b, 0x110);
            MajorVersion = I32(b, 0x114);
            MinorVersion = I32(b, 0x118);
            DesignFileType = I32(b, 0x11c);
            HighestModelId = I32(b, 0x120);
            DefaultModelId = I32(b, 0x124);
            HighestElementId = U64(b, 0x128);
            LastSavedTime = F64(b, 0x130);
            NextGraphicGroup = U32(b, 0x138);
            NextTextNode = U32(b, 0x13c);
            RevisionNumber = U32(b, 0x140);

            ModelWriteCount = U32(b, 0x308);
            BaseRev = U16(b, 0x30c);
            Flags = U16(b, 0x310);
            OriginalFormat = U32(b, 0x314);
            PrimaryApplicationId = U32(b, 0x320);
            EncryptionPrefs = U32(b, 0x324);
            RevNoFmt = AsciiZ(b, 0x340, 64);
            FileFormatMinorVersion = U16(b, 0x388);
            EncryptedByFormatMinorVersion = U16(b, 0x38c);
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}> Design File Header (Dgn~H, {Length} bytes)");
            sw.WriteLine($"{ident}  DefaultModelIs3D               = {DefaultModelIs3D} (0x110, 1 = default model is 3D)");
            sw.WriteLine($"{ident}  MajorVersion                   = {MajorVersion} (0x114)");
            sw.WriteLine($"{ident}  MinorVersion                   = {MinorVersion} (0x118)");
            sw.WriteLine($"{ident}  DesignFileType                 = {DesignFileType} ({(DgnFileFormatType)DesignFileType}) (0x11c)");
            sw.WriteLine($"{ident}  HighestModelId                 = {HighestModelId} (0x120)");
            sw.WriteLine($"{ident}  DefaultModelId                 = {DefaultModelId} (0x124)");
            sw.WriteLine($"{ident}  HighestElementId               = {HighestElementId} (0x128)");
            sw.WriteLine($"{ident}  LastSavedTime                  = {Utils.V8BentleyTime(LastSavedTime)} (0x130)");
            sw.WriteLine($"{ident}  NextGraphicGroup               = {NextGraphicGroup} (0x138)");
            sw.WriteLine($"{ident}  NextTextNode                   = {NextTextNode} (0x13c)");
            sw.WriteLine($"{ident}  RevisionNumber                 = {RevisionNumber} (0x140, OLE SummaryInformation RevisionNumber)");
            sw.WriteLine($"{ident}  ModelWriteCount                = {ModelWriteCount} (0x308)");
            sw.WriteLine($"{ident}  BaseRev                        = {BaseRev} (0x30c)");
            sw.WriteLine($"{ident}  Flags                          = 0x{Flags:X4} (0x310)");
            sw.WriteLine($"{ident}  OriginalFormat                 = {OriginalFormat} ({(DgnFileFormatType)OriginalFormat}) (0x314)");
            sw.WriteLine($"{ident}  PrimaryApplicationId           = {PrimaryApplicationId} (0x320)");
            sw.WriteLine($"{ident}  EncryptionPrefs                = {EncryptionPrefs} (0x324)");
            sw.WriteLine($"{ident}  RevNoFmt                       = \"{RevNoFmt}\" (0x340)");
            sw.WriteLine($"{ident}  FileFormatMinorVersion         = {FileFormatMinorVersion} (0x388)");
            sw.WriteLine($"{ident}  EncryptedByFormatMinorVersion  = {EncryptedByFormatMinorVersion} (0x38c)");
        }

        private static UInt32 U32(byte[] b, int o) => o >= 0 && o + 4 <= b.Length ? BitConverter.ToUInt32(b, o) : 0;
        private static UInt16 U16(byte[] b, int o) => o >= 0 && o + 2 <= b.Length ? BitConverter.ToUInt16(b, o) : (UInt16)0;
        private static Int32 I32(byte[] b, int o) => o >= 0 && o + 4 <= b.Length ? BitConverter.ToInt32(b, o) : 0;
        private static UInt64 U64(byte[] b, int o) => o >= 0 && o + 8 <= b.Length ? BitConverter.ToUInt64(b, o) : 0;
        private static double F64(byte[] b, int o) => o >= 0 && o + 8 <= b.Length ? BitConverter.ToDouble(b, o) : 0.0;

        private static string AsciiZ(byte[] b, int o, int max)
        {
            if (o < 0 || o >= b.Length)
                return string.Empty;
            int end = o;
            while (end < b.Length && end < o + max && b[end] != 0)
                end++;
            return System.Text.Encoding.ASCII.GetString(b, o, end - o);
        }
    };

    public struct DgnFileObj
    {
        public string FileName;
        public DesignHeader DesignHeader;
        public int NumModels;                       // number of models in file
        public ModelInfo[] Models;                  // models in file
        public ModelIndex ModelIndex;               // model index in file
        public DgnCache[] Caches;                   // caches in file (a cache for each model)
        public int NumNonModelCaches;               // the same for each model
        public Cache[] NonModelCaches;              // load the Dgn^Nm...
        public int NumNonModelAttributesCaches;     // the same for each model
        public Cache[] NonModelAttributesCaches;    // load the Dgn^Nm...
    };

    public struct CmFileInfo
    {
        public int NumFiles;
        public DgnFileObj[] Files;
    };

    public struct XAttribute
    {
        public Int32 XAttributeHandler;
        public Int32 AttributeId;
        public UInt32 Size;
        public Int32 Dummy2;
        public string Data;
        public byte[] Bytes;

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            if ((XAttributeHandler == 0x570b0003) ||
              (XAttributeHandler == 0x570b0004) ||
              (XAttributeHandler == 0x570b0005))
            {
                sw.WriteLine($"{ident}xattribute, handler=0x{XAttributeHandler:X8}, size={Size} is {Data}");
            }
            else
            {
                sw.WriteLine($"{ident}xattribute, handler=0x{XAttributeHandler:X8}, size={Size}");
            }
        }
    };

    public class ModelIndex
    {
        // 0xaa00ba11 - magic/validation constant (verified by Debugger.Break check in Read)
        public UInt32 Magic;           // 0x00
        public UInt32 Reserved1;       // 0x04 - always 0
        public UInt32 NumModels;       // 0x08
        public UInt32 Reserved2;       // 0x0C - always 0
        public ModelIndexItem[] ModelIndexItems;

        public void Read(byte[] bytes)
        {
            using MemoryStream ms = new(bytes);
            using BinaryReader br = new(ms, System.Text.Encoding.Unicode);
            // read each field
            Magic = br.ReadUInt32();
            if (Magic != 0xaa00ba11)
                Debugger.Break();
            Reserved1 = br.ReadUInt32();
            NumModels = br.ReadUInt32();
            Reserved2 = br.ReadUInt32();

            // guard against corrupt/oversized model counts
            if (NumModels > 100000)
                NumModels = 0;

            ModelIndexItems = new ModelIndexItem[NumModels];
            for (int i = 0; i < NumModels; i++)
            {
                ModelIndexItems[i].Read(br);
            }
        }
    }

    public struct ModelIndexItem
    {
        public UInt16 ModelType;       // 0x00 - DgnModelType: 0=Design, 1=Sheet
        // 0x02 - 0 or 1; 1 for primary/master Design model (ModelId=0), 0 for others
        public UInt16 IsPrimaryModel;  // 0x02 - flag: 1=primary/master model, 0=other
        public Int32 ModelId;          // 0x04
        public double LastSavedTime;   // 0x08
        public DgnModelType DgnModelType;
        public CellLibraryType CellLibraryType;
        public string ModelName;
        public string ModelDescription;
        public UInt16 ModelIndexSize;
        public UInt16 NameLength;
        public UInt16 DescriptionLength;
        public UInt16 Reserved1;       // 0x16 - always 0
        public UInt16 Reserved2;       // 0x18 - always 0 (except Piping model = 10)
        public UInt16 CellType;        // 0x1A
        public UInt32 Reserved3;       // 0x1C - always 0 (only read if extra data remains)
        public UInt32 Reserved4;       // 0x20+ - always 0 (only read if extra data remains)
        public UInt32 Reserved5;       // 0x24+ - always 0 (only read if extra data remains)
        public UInt16 Reserved6;       // 0x28+ - always 0 (only read if extra data remains)
        public UInt16 Reserved7;       // 0x2A+ - always 0 (only read if extra data remains)

        public void Read(BinaryReader br)
        {
            // read each field
            var modelIndexPosition = br.BaseStream.Position;

            ModelType = br.ReadUInt16();
            DgnModelType = (DgnModelType)ModelType;
            IsPrimaryModel = br.ReadUInt16();
            ModelId = br.ReadInt32();
            LastSavedTime = br.ReadDouble();
            ModelIndexSize = br.ReadUInt16();
            NameLength = br.ReadUInt16();
            DescriptionLength = br.ReadUInt16();
            Reserved1 = br.ReadUInt16();
            Reserved2 = br.ReadUInt16();
            CellType = br.ReadUInt16();
            CellLibraryType = (CellLibraryType)CellType;
            Reserved3 = br.ReadUInt32();

            // read Name
            ModelName = new string(br.ReadChars(NameLength / 2));

            // read description
            ModelDescription = new string(br.ReadChars(DescriptionLength / 2));
            if (modelIndexPosition + ModelIndexSize > br.BaseStream.Position)
            {
                // normal model (not sheet)
                Reserved4 = br.ReadUInt32();
                Reserved5 = br.ReadUInt32();
                Reserved6 = br.ReadUInt16();
            }

            if (modelIndexPosition + ModelIndexSize > br.BaseStream.Position)
            {
                // normal model (not sheet)
                Reserved7 = br.ReadUInt16();
            }

            br.BaseStream.Seek(modelIndexPosition, SeekOrigin.Begin);
            var bytes = br.ReadBytes(ModelIndexSize);
            Utils.WriteOutBytes(bytes, Path.GetFileNameWithoutExtension(V8FileManipulation.CMFileInfo.Files[V8FileManipulation.CMFileInfo.NumFiles - 1].FileName) + "_" + ModelId.ToString() + "_" + ModelName + ".modelIndexItem");
            br.BaseStream.Seek(modelIndexPosition + ModelIndexSize, SeekOrigin.Begin);
        }
    }

    // Type 106 (0x6A) EXTENDED_ELM - the "extended graphics" element.
    // The element on disk is a fixed displayable element body:
    //   Ehdr (32) + Dhdr (72) + ComponentCount (4) + Flags (4) = 112 bytes.
    // Bentley's ExtendedElementHandler stores the real payload out of line in
    // XAttributes; the defining one is the ExtendedElementType attribute
    // (0x56EC0000) whose data is { u32 elementType; u32 flags; }. The element
    // type value selects a vendor/ODA specific handler (e.g. geometry cache).
    public struct ExtendedElm           // 106
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        public UInt32 ComponentCount;   // raw +0x68, always 0 for an extended element (not a complex header)
        public UInt32 Flags;            // raw +0x6C
        public Linkage[] Linkages;

        public ExtendedElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            Flags = br.ReadUInt32();
            // AttrOffset is always 56 (words) for type 106, so the fixed body is
            // exactly 112 bytes; any larger ElementSize is the linkage area.
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public static string ExtendedTypeName(UInt32 type)
        {
            switch (type)
            {
                case 0x006D0000: return "kSectionClipElement";
                case 0x006B0002: return "kXRefViewsElement";
                case 0x006E0000: return "kKMLPlacemarkElement";
                case 0x006F0000: return "kDisplayStyleElement";
                case 0x58740000: return "kLuxSetupElement";
                case 0x58740001: return "kEnvironmentMapTableElement";
                case 0x587E0000: return "kExtendedElementWithGrCache";
                case 0x58EC0015: return "kTerrainCtrlElement";
                case 0x58EC000B: return "kTerrainGraphElement";
                case 0x58D3000C: return "kTerrainGraphElementCE";
                case 0x592D0000: return "kTableElement";
                case 0xEC340000: return "kItemLibrary";
                case 0xEC3A0000: return "kTablePrototype";
                case 0x58E40005: return "kVariables";
                case 0x56DA001E: return "kConstraints2d";
                case 0x57000001: return "kDetailingSymbolElement";
                case 0x57000006: return "kSectionCalloutElement";
                case 0x57000007: return "kDetailCalloutUnderlinedElement";
                case 0x57000008: return "kElevationCalloutElement";
                case 0x57000009: return "kTitleTextElement";
                case 0x5700000A: return "kDetailCalloutElement";
                case 0x5700000D: return "kDrawingBoundaryElement";
                case 0x57000012: return "kPlaneCalloutElement";
                case 0x57000018: return "kInteriorElevationCalloutElement";
                case 0x57000019: return "kDetailCallout3dElement";
                case 0x56DA001F: return "vendor 0x56DA001F (constraints 3d?)";
                case 0x58DA0001: return "vendor 0x58DA0001";
                case 0x58DA0002: return "vendor 0x58DA0002";
                case 0x58E40006: return "vendor 0x58E40006";
                case 0x58FE0001: return "vendor 0x58FE0001";
                case 0x59410000: return "vendor 0x59410000";
                default: return $"(unknown)";
            }
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");
            sw.WriteLine($"{ident}Flags=0x{Flags:X8}");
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
                        //if (xattribute.XAttributeHandler == 0x56EC0000 && xattribute.Bytes != null &&
                        //    xattribute.Bytes.Length >= 8)
                        //{
                        //    UInt32 etype = BitConverter.ToUInt32(xattribute.Bytes, 0);
                        //    UInt32 eflags = BitConverter.ToUInt32(xattribute.Bytes, 4);
                        //    sw.WriteLine($"{ident}  ExtendedElementType=0x{etype:X8} ({ExtendedTypeName(etype)}), TypeFlags=0x{eflags:X8}");
                        //}
                        //else if (xattribute.XAttributeHandler == 0x587A0000 && xattribute.Bytes != null)
                        //{
                        //    string s = System.Text.Encoding.Unicode.GetString(xattribute.Bytes).Replace("\x00", "");
                        //    sw.WriteLine($"{ident}  Description=\"{s}\"");
                        //}
                        //else if (xattribute.XAttributeHandler == 0x57180000 && xattribute.Bytes != null)
                        //{
                        //    sw.WriteLine($"{ident}  GeometryCache bytes={xattribute.Bytes.Length}");
                        //}
                    }
                }
            }
        }
    }

    public struct ExtendedNonGraphicElm
    {
        public Elm_hdr Ehdr;
        public UInt32 ComponentCount;
        public UInt32 Padding;
        public Linkage[] Linkages;

        public ExtendedNonGraphicElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            Padding = br.ReadUInt32();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");
            //sw.WriteLine($"{ident}Padding={Padding}");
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

    public struct ViewElm
    {
        public Elm_hdr Ehdr;
        public UInt32 ComponentCount;
        public UInt32 Dummy1;
        public RotMatrix RMatrix;
        public DRectangle ViewportGlobalRect;
        public DPoint3d Origin;
        public DPoint3d Delta;
        public double[] Y;
        public double ActiveZ;
        public SRectangle PixelRect;
        public ViewFlags Flags;
        public UInt32 Dummy4;
        public UInt32 ViewNumber;
        public ModelId ModelId;
        public UInt32[] Z;
        // this are extra for saved views
        public string Name;
        public string Description;
        public Linkage[] Linkages;

        public ViewElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            Dummy1 = br.ReadUInt32();
            RMatrix = new RotMatrix().Read(br);
            ViewportGlobalRect = new DRectangle().Read(br);
            Origin = new DPoint3d().Read(br);
            Delta = new DPoint3d().Read(br);
            Y = new double[5];
            for (int i = 0; i < 5; i++)
            {
                Y[i] = br.ReadDouble();
            }
            ActiveZ = br.ReadDouble();
            PixelRect = new SRectangle().Read(br);
            Flags = new ViewFlags().Read(br);
            Dummy4 = br.ReadUInt32();
            ViewNumber = br.ReadUInt32();
            ModelId = br.ReadUInt32();
            Z = new UInt32[8];
            for (int i = 0; i < 8; i++)
            {
                Z[i] = br.ReadUInt32();
            }
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}RMatrix >");
            RMatrix.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ViewportGlobalRect >");
            ViewportGlobalRect.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Origin >");
            Origin.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Delta >");
            Delta.Dump(sw, level + 1);
            for (int i = 0; i < 5; i++)
            {
                sw.WriteLine($"{ident}Y[{i}]={Y[i]}");
            }
            sw.WriteLine($"{ident}ActiveZ={ActiveZ}");
            sw.WriteLine($"{ident}PixelRect >");
            PixelRect.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Flags >");
            Flags.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dummy4={Dummy4}");
            sw.WriteLine($"{ident}ViewNumber={ViewNumber}");
            sw.WriteLine($"{ident}ModelId={ModelId}");
            for (int i = 0; i < 8; i++)
            {
                sw.WriteLine($"{ident}Z[{i}]={Z[i]}");
            }
            if (!string.IsNullOrEmpty(Name))
                sw.WriteLine($"{ident}Name={Name}");
            if (!string.IsNullOrEmpty(Description))
                sw.WriteLine($"{ident}Description={Description}");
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

        public bool IsNamed => !string.IsNullOrEmpty(Name) && ViewNumber >= 0 && ViewNumber <= 7;
    }

    public struct ViewGroupElm
    {
        public Elm_hdr Ehdr;
        public UInt32 ComponentCount;
        //public ViewElm[] Views;
        //public Bitmask[] ViewLevelsMasks;
        public ModelId ModelId;

        // extras
        public string Name;
        public string Description;
        public Linkage[] Linkages;

        public ViewGroupElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            //Views = new 


            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");


            if (!string.IsNullOrEmpty(Name))
                sw.WriteLine($"{ident}Name={Name}");
            if (!string.IsNullOrEmpty(Description))
                sw.WriteLine($"{ident}Description={Description}");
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

    public struct Bitmask
    {
        public Int32 Size;
        public byte[] Bits;

        public Bitmask Read(BinaryReader br)
        {
            // read each field
            Size = br.ReadInt32();
            Bits = new byte[2 * Size];
            Bits = br.ReadBytes(2 * Size);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
        }

        public override string ToString()
        {
            return BitConverter.ToString(Bits).Replace("-", ",");
        }
    }

    public struct BitmaskOld
    {
        public Int32 Size;
        public byte[] Bits;

        public BitmaskOld Read(BinaryReader br)
        {
            // read each field
            Size = br.ReadInt32();
            Bits = new byte[Size / 8];
            Bits = br.ReadBytes(Size / 8);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}TODO=");
        }
    }

    public struct DimensionElm          // 33
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        // TODO
        public Linkage[] Linkages;

        public DimensionElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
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

    public enum MeshStyles : int
    {
        FaceLoops = 1,
        PointCloud = 2,
        TriangleList = 3,
        QuadList = 4,
        TriangleGrid = 5,
        QuadGrid = 6,
        LargeMesh = 7
    };

    public class MeshHeaderElm      // 105
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        public UInt32 ComponentCount;
        public MeshStyles MeshStyle;
        public Linkage[] Linkages;

        public MeshHeaderElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            MeshStyle = (MeshStyles)br.ReadUInt32();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");
            sw.WriteLine($"{ident}MeshStyle={MeshStyle}");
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

    public class MatrixHeaderElm
    {
        public Elm_hdr Ehdr;
        public UInt32 ComponentCount;
        public UInt32[] Dummy;
        public UInt32 Dummy1;
        public UInt32 Dummy2;
        public UInt32 Dummy3;
        public UInt32 Dummy4;
        public UInt32 Dummy5;
        // TODO
        public Linkage[] Linkages;

        public MatrixHeaderElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            Dummy = new UInt32[18];
            for (int i = 0; i < 18; i++)
            {
                Dummy[i] = br.ReadUInt32();
            }

            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            Dummy3 = br.ReadUInt32();
            Dummy4 = br.ReadUInt32();
            Dummy5 = br.ReadUInt32();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");
            for (int i = 0; i < 18; i++)
            {
                if (Dummy[i] != 0x00000000)
                {
                    sw.WriteLine("!!!!!!!!!!!!!!!!!!");
                    Debugger.Break();
                }
                sw.WriteLine($"{ident}Dummy[{i}]={Dummy[i]}");
            }

            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}Dummy3={Dummy3}");
            sw.WriteLine($"{ident}Dummy4={Dummy4}");
            sw.WriteLine($"{ident}Dummy5={Dummy5}");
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

    public class FaceIndexes
    {
        public UInt32 I1;
        public UInt32 I2;
        public UInt32 I3;
        public UInt32 I4;

        public FaceIndexes Read(BinaryReader br)
        {
            // read each field
            I1 = br.ReadUInt32();
            I2 = br.ReadUInt32();
            I3 = br.ReadUInt32();
            I4 = br.ReadUInt32();
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}(I1,I2,I3,I4)=({I1},{I2},{I3},{I4})");
        }
    }

    public class MatrixIntDataElm
    {
        public Elm_hdr Ehdr;
        public UInt32[] Dummy;
        public UInt32 Dummy1;
        public UInt32 Dummy2;
        public UInt32 Dummy3;
        public UInt32 Dummy4;
        public UInt32 NumFaces;
        public FaceIndexes[] Faces;
        // TODO
        public Linkage[] Linkages;

        public MatrixIntDataElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dummy = new UInt32[18];
            for (int i = 0; i < 18; i++)
            {
                Dummy[i] = br.ReadUInt32();
            }

            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            Dummy3 = br.ReadUInt32();
            Dummy4 = br.ReadUInt32();
            // IDA: MatrixHeaderUtils::Read(vector<int>) reads *((int*)element + 27)
            // ints from element+120.  That count is the dword at 0x6C (Dummy2).
            // FaceIndexes consumes four ints per face.  Clamp to the space before
            // the 4-byte linkage terminator at 2*AttrOffset.
            int maxFaces = Math.Max(0, (int)(2 * Ehdr.AttrOffset - 124) / (4 * sizeof(UInt32)));
            NumFaces = (UInt32)Math.Min((long)Dummy2 / 4, maxFaces);
            Faces = new FaceIndexes[NumFaces];
            for (int i = 0; i < NumFaces; i++)
            {
                Faces[i] = new FaceIndexes().Read(br);
            }

            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            for (int i = 0; i < 18; i++)
            {
                if (Dummy[i] != 0x00000000)
                {
                    sw.WriteLine("!!!!!!!!!!!!!!!!!!");
                    sw.WriteLine($"{ident}Dummy[{i}]={Dummy[i]}");
                    Debugger.Break();
                }
            }

            if (Dummy1 != Dummy2)
            {
                sw.WriteLine("!!!!!!!!!!!!!!!!!&");
                sw.WriteLine($"{ident}Dummy1={Dummy1}");
                sw.WriteLine($"{ident}Dummy2={Dummy2}");
                Debugger.Break();
            }

            if ((Dummy3 != 0x00001122) && (Dummy3 != 0x00001121))
            {
                sw.WriteLine("!!!!!!!!!!!!!!!!!§");
                sw.WriteLine($"{ident}Dummy3={Dummy3}");
                Debugger.Break();
            }

            if (Dummy4 != 0x00000000)
            {
                sw.WriteLine("!!!!!!!!!!!!!!!!!%");
                sw.WriteLine($"{ident}Dummy4={Dummy4}");
                Debugger.Break();
            }

            sw.WriteLine($"{ident}NumFaces={NumFaces}");
            for (int i = 0; i < NumFaces; i++)
            {
                sw.WriteLine($"{ident}Faces[{i}] >");
                Faces[i].Dump(sw, level + 1);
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

    public class MatrixDoubleDataElm
    {
        public Elm_hdr Ehdr;
        public UInt32[] Dummy;
        public UInt32 Dummy1;
        public UInt32 Dummy2;
        public UInt32 Dummy3;
        public UInt32 Dummy4;
        public double[] Values;
        // TODO
        public Linkage[] Linkages;

        public MatrixDoubleDataElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dummy = new UInt32[18];
            for (int i = 0; i < 18; i++)
            {
                Dummy[i] = br.ReadUInt32();
            }

            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            Dummy3 = br.ReadUInt32();
            Dummy4 = br.ReadUInt32();

            // IDA: MatrixHeaderUtils::Read(vector<double>) reads *((int*)element + 27)
            // doubles from element+120.  That count is the dword at 0x6C (Dummy2).
            // The element ends with a 4-byte linkage terminator before the linkage area.
            int maxValues = Math.Max(0, (int)(2 * Ehdr.AttrOffset - 124) / sizeof(double));
            int valueCount = (int)Math.Min((long)Dummy2, maxValues);
            Values = new double[valueCount];
            for (int i = 0; i < valueCount; i++)
            {
                Values[i] = br.ReadDouble();
            }

            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            for (int i = 0; i < 18; i++)
            {
                if (Dummy[i] != 0x00000000)
                {
                    sw.WriteLine("!!!!!!!!!!!!!!!!!!");
                    sw.WriteLine($"{ident}Dummy[{i}]={Dummy[i]}");
                    Debugger.Break();
                }
            }

            if (Dummy1 != Dummy2)
            {
                sw.WriteLine("!!!!!!!!!!!!!!!!!&");
                sw.WriteLine($"{ident}Dummy1={Dummy1}");
                sw.WriteLine($"{ident}Dummy2={Dummy2}");
                Debugger.Break();
            }

            if ((Dummy3 != 0x00000133) && (Dummy3 != 0x00000031) && (Dummy3 != 0x00000000))
            {
                sw.WriteLine("!!!!!!!!!!!!!!!!!§");
                sw.WriteLine($"{ident}Dummy3={Dummy3}");
                Debugger.Break();
            }

            if (Dummy4 != 0x00000000)
            {
                sw.WriteLine("!!!!!!!!!!!!!!!!!%");
                sw.WriteLine($"{ident}Dummy4={Dummy4}");
                Debugger.Break();
            }

            sw.WriteLine($"{ident}ValueCount={Values.Length}");
            for (int i = 0; i < Values.Length; i += 4)
            {
                var values = string.Join(" ", Values.Skip(i).Take(4).Select(v => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture)));
                sw.WriteLine($"{ident}Values[{i}..{Math.Min(i + 3, Values.Length - 1)}]={values}");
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

    public class LevelMaskElm
    {
        public Elm_hdr Ehdr;
        public UInt32 Dummy1;
        public UInt16 Dummy2;
        public UInt16 ViewNumber;
        public UInt64 ReferenceId;  // an ElementId for a REFERENCE_ATTACH_ELM
        public BitmaskOld BitmaskOld;
        public Linkage[] Linkages;

        public LevelMaskElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt16();
            ViewNumber = br.ReadUInt16();
            ReferenceId = br.ReadUInt64();
            BitmaskOld = new BitmaskOld().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}ViewNumber={ViewNumber}");
            sw.WriteLine($"{ident}ReferenceId=0x{ReferenceId:X16}");
            sw.WriteLine($"{ident}Bitmask Old >");
            BitmaskOld.Dump(sw, level + 1);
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

    public struct NamedGroupHeaderElm
    {
        public Elm_hdr Ehdr;
        // 0x20/0x24: reserved by the named-group allocator
        public UInt32 Reserved20;
        public UInt32 Reserved24;
        // 0x28: NamedGroupFlags (low 6 bits)
        public UInt32 Flags;
        // 0x2C: default NamedGroupMemberFlags (low 6 bits)
        public UInt32 DefaultMemberFlags;
        // 0x30: NamedGroup::ContainsGroups; 0x32 has no SDK getter
        public UInt16 ContainsGroups;
        public UInt16 Bool0x32;
        public string Name;
        public string Description;
        public string GroupType;
        public Linkage[] Linkages;

        public NamedGroupHeaderElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Reserved20 = br.ReadUInt32();
            Reserved24 = br.ReadUInt32();
            Flags = br.ReadUInt32();
            DefaultMemberFlags = br.ReadUInt32();
            ContainsGroups = br.ReadUInt16();
            Bool0x32 = br.ReadUInt16();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_NamedGroupName);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_NamedGroupDescription);
            GroupType = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_NamedGroupType);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Reserved20=0x{Reserved20:X8}");
            sw.WriteLine($"{ident}Reserved24=0x{Reserved24:X8}");
            sw.WriteLine($"{ident}Flags=0x{Flags:X8}");
            sw.WriteLine($"{ident}DefaultMemberFlags=0x{DefaultMemberFlags:X8}");
            sw.WriteLine($"{ident}ContainsGroups={ContainsGroups}");
            sw.WriteLine($"{ident}Bool0x32={Bool0x32}");
            sw.WriteLine($"{ident}Name=\"{Name}\"");
            sw.WriteLine($"{ident}Description=\"{Description}\"");
            sw.WriteLine($"{ident}GroupType=\"{GroupType}\"");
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

    public struct NamedGroupComponentElm
    {
        public Elm_hdr Ehdr;
        // Fixed part is only the 32-byte element header. The attribute area
        // holds a dependency linkage with key 512 (see sub_1801DAA90).
        public Linkage[] Linkages;

        public NamedGroupComponentElm Read(BinaryReader br)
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

    public struct ReferenceOverrideElm
    {
        public Elm_hdr Ehdr;
        // 0x20: not written by sub_18006DF00; observed 0 or 8
        public UInt32 Unknown20;
        // 0x24: written as 1 by sub_18006DF00
        public UInt32 Unknown24;
        // 0x28..: zero-terminated qword parent attachment IDs (max 19 entries)
        // (sub_18006DF00 rejects nesting depth >= 20)
        public UInt64[] ParentIds;
        // MSElementDescr dwords 68..71 are element offsets 0xC8..0xD4.
        public UInt32 OverrideMask1;
        public UInt32 OverrideValue1;
        public UInt32 OverrideMask2;
        public UInt32 OverrideValue2;
        public Linkage[] Linkages;

        public ReferenceOverrideElm Read(BinaryReader br)
        {
            Ehdr = new Elm_hdr().Read(br);
            Unknown20 = br.ReadUInt32();
            Unknown24 = br.ReadUInt32();

            var parentIds = new List<UInt64>();
            long bodyEnd = Ehdr.HeaderPosition + 2L * Ehdr.AttrOffset;
            // 19 IDs occupy 0x28..0xBF; 0xC8 begins the override mask words.
            long idEnd = Math.Min(Ehdr.HeaderPosition + 0xC0, bodyEnd);
            for (long pos = Ehdr.HeaderPosition + 0x28; pos + 8 <= idEnd; pos += 8)
            {
                br.BaseStream.Seek(pos, SeekOrigin.Begin);
                ulong id = br.ReadUInt64();
                if (id == 0)
                    break;
                parentIds.Add(id);
            }
            ParentIds = parentIds.ToArray();

            if (Ehdr.HeaderPosition + 0xD8 <= bodyEnd)
            {
                br.BaseStream.Seek(Ehdr.HeaderPosition + 0xC8, SeekOrigin.Begin);
                OverrideMask1 = br.ReadUInt32();
                OverrideValue1 = br.ReadUInt32();
                OverrideMask2 = br.ReadUInt32();
                OverrideValue2 = br.ReadUInt32();
            }
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Unknown20=0x{Unknown20:X8}");
            sw.WriteLine($"{ident}Unknown24={Unknown24}");
            for (int i = 0; i < ParentIds.Length; i++)
            {
                sw.WriteLine($"{ident}ParentIds[{i}]=0x{ParentIds[i]:X16}");
            }
            sw.WriteLine($"{ident}OverrideMask1=0x{OverrideMask1:X8}");
            sw.WriteLine($"{ident}OverrideValue1=0x{OverrideValue1:X8}");
            sw.WriteLine($"{ident}OverrideMask2=0x{OverrideMask2:X8}");
            sw.WriteLine($"{ident}OverrideValue2=0x{OverrideValue2:X8}");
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

    /// <summary>
    /// SDK-proven helpers for the tag type and tag property masks.
    /// </summary>
    internal static class TagUtils
    {
        public static string GetTagTypeName(UInt16 tagType)
        {
            return tagType switch
            {
                (UInt16)TagType.MS_TAGTYPE_CHAR => "CHAR",
                (UInt16)TagType.MS_TAGTYPE_SINT => "SINT",
                (UInt16)TagType.MS_TAGTYPE_LINT => "LINT",
                (UInt16)TagType.MS_TAGTYPE_DOUBLE => "DOUBLE",
                (UInt16)TagType.MS_TAGTYPE_BINARY => "BINARY",
                (UInt16)TagType.MS_TAGTYPE_WCHAR => "WCHAR",
                _ => "UNKNOWN",
            };
        }

        public static string DecodePropertiesMask(UInt16 mask)
        {
            if (mask == 0) return "none";

            var names = new List<string>();
            if ((mask & (UInt16)TagProperty.TAG_PROP_DISPOFF) != 0) names.Add(nameof(TagProperty.TAG_PROP_DISPOFF));
            if ((mask & (UInt16)TagProperty.TAG_PROP_DEF) != 0) names.Add(nameof(TagProperty.TAG_PROP_DEF));
            if ((mask & (UInt16)TagProperty.TAG_PROP_CONF) != 0) names.Add(nameof(TagProperty.TAG_PROP_CONF));
            if ((mask & (UInt16)TagProperty.TAG_PROP_CONST) != 0) names.Add(nameof(TagProperty.TAG_PROP_CONST));

            UInt16 unknown = (UInt16)(mask & ~(UInt16)0x000F);
            if (unknown != 0) names.Add($"0x{unknown:X4}");

            return string.Join("|", names);
        }

        /// <summary>
        /// Decode the serialized value bytes using the stored TagType.
        /// CHAR/WCHAR are decoded up to the first NUL; numeric and binary
        /// values use the raw bytes.
        /// </summary>
        public static string DecodeValue(UInt16 tagType, byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return string.Empty;

            switch (tagType)
            {
                case (UInt16)TagType.MS_TAGTYPE_CHAR:
                    {
                        int n = Array.IndexOf(bytes, (byte)0);
                        if (n < 0) n = bytes.Length;
                        return System.Text.Encoding.ASCII.GetString(bytes, 0, n);
                    }
                case (UInt16)TagType.MS_TAGTYPE_WCHAR:
                    {
                        int n = 0;
                        while (n + 1 < bytes.Length && !(bytes[n] == 0 && bytes[n + 1] == 0)) n += 2;
                        return System.Text.Encoding.Unicode.GetString(bytes, 0, n);
                    }
                case (UInt16)TagType.MS_TAGTYPE_SINT:
                    return bytes.Length >= 2 ? BitConverter.ToInt16(bytes, 0).ToString() : string.Empty;
                case (UInt16)TagType.MS_TAGTYPE_LINT:
                    return bytes.Length >= 4 ? BitConverter.ToInt32(bytes, 0).ToString() : string.Empty;
                case (UInt16)TagType.MS_TAGTYPE_DOUBLE:
                    return bytes.Length >= 8
                        ? BitConverter.ToDouble(bytes, 0).ToString("R", System.Globalization.CultureInfo.InvariantCulture)
                        : string.Empty;
                case (UInt16)TagType.MS_TAGTYPE_BINARY:
                    return BitConverter.ToString(bytes).Replace('-', ' ');
                default:
                    return BitConverter.ToString(bytes).Replace('-', ' ');
            }
        }

        /// <summary>
        /// Decode the default value stored inside a tag-set definition record.
        /// This differs from an inline tag value (see <see cref="DecodeValue"/>):
        /// a DOUBLE default is serialized as a legacy little-endian 8-byte value
        /// whose first two 16-bit words are swapped, then read as an IEEE single
        /// and divided by four. Proven against the old v8file reader and by a
        /// DOUBLE default of 1.5 that is stored as C0 40 00 00 00 00 00 00
        /// (swap -> 00 00 C0 40 -> 6.0f -> /4 -> 1.5).
        /// </summary>
        public static string DecodeTagDefinitionDefaultValue(UInt16 tagType, byte[] bytes)
        {
            if (tagType == (UInt16)TagType.MS_TAGTYPE_DOUBLE && bytes != null && bytes.Length >= 8)
            {
                // Swap the first two 16-bit words, then read the result as a
                // single-precision float. The stored value is four times the
                // real default because the legacy writer scaled it.
                byte[] swapped = new byte[4]
                {
                    bytes[2], bytes[3], bytes[0], bytes[1]
                };
                // The scaled single is the stored representation; keep it in
                // float so the text matches the SDK's GetDoubleValue view
                // instead of exposing the widened binary noise.
                float value = BitConverter.ToSingle(swapped, 0) / 4.0f;
                // Seven significant digits is the round-trip precision of the
                // single-precision source; "R" would expose widened noise.
                return value.ToString("G7", System.Globalization.CultureInfo.InvariantCulture);
            }

            return DecodeValue(tagType, bytes);
        }
    }

    public class TagDefinition
    {
        public UInt16 Id;           // tag definition id, matches the id stored at 0xD0 in a type 37 tag
        public string Name;         // NUL-terminated tag name
        public string Prompt;       // NUL-terminated prompt
        public UInt16 TagType;      // 0x00: TagType (MS_TAGTYPE_CHAR/SINT/LINT/DOUBLE/BINARY/WCHAR)
        public UInt16 DefaultValueLength; // 0x02: byte length of the serialized default value
        public UInt16 PropertiesMask;     // 0x04: TagProperty bit mask (DISPOFF/DEF/CONF/CONST)
        public byte Unknown;        // 0x06: 0 in every sample
        public byte[] DefaultValueBytes = Array.Empty<byte>();
        public string DefaultValue; // decoded default tag value

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}TagDefinition >");
            sw.WriteLine($"{ident}  Id={Id}");
            sw.WriteLine($"{ident}  Name={Name}");
            sw.WriteLine($"{ident}  Prompt={Prompt}");
            sw.WriteLine($"{ident}  TagType={TagType} ({TagUtils.GetTagTypeName(TagType)})");
            sw.WriteLine($"{ident}  PropertiesMask=0x{PropertiesMask:X4} ({TagUtils.DecodePropertiesMask(PropertiesMask)})");
            sw.WriteLine($"{ident}  DefaultValueLength={DefaultValueLength}");
            sw.WriteLine($"{ident}  DefaultValue=\"{DefaultValue}\"");
        }
    }

    /// <summary>
    /// A type 39 (DGNSTORE_HDR / TagSet) element projected into a flat record.
    /// Built while a type 39 element is parsed and registered in
    /// <see cref="V8FileLoader.TagSetDefinitions"/>.
    /// </summary>
    public struct TagSetDefinition
    {
        public string TagsetName;
        public string TagsetReportName;
        public UInt32 TagsetId;
        public UInt32 TagOwnerId;
        public UInt64 ElementId;        // UniqueId of the type 39 element; referenced by tag dependency linkages
        public List<TagDefinition> TagDefinitions;

        /// <summary>
        /// Returns the definition with the given id, or null. Type 37 tag elements
        /// store this id at 0xD0 (TagDefinitionId).
        /// </summary>
        public TagDefinition FindDefinition(UInt16 definitionId)
        {
            if (TagDefinitions == null)
                return null;

            for (int i = 0; i < TagDefinitions.Count; i++)
            {
                if (TagDefinitions[i].Id == definitionId)
                    return TagDefinitions[i];
            }

            return null;
        }
    }

    public class DgnStoreHdrElm        // 39 (0x27)
    {
        public const uint TagsetIdTSet = 0x74536574;   // 'tSet' as little-endian UInt32

        public Elm_hdr Ehdr;
        public UInt32 Dummy1;       // 0x20     // unknown (0 in every sample)
        public UInt32 Dummy2;       // 0x24     // unknown (0 in every sample)
        public UInt32 TagsetId;     // 0x28     // 'tSet' = 0x74536574
        public UInt32 TagOwnerId;   // 0x2C     // DgnTagSetSpec::ownerId / DgnStoreHdrHandler::GetDgnStoreIds dgnStoreId
        public UInt32 Dummy3;       // 0x30     // per-definition-content id/hash; purpose not yet proven
        public UInt32 DefinitionsLength;  // 0x34   // byte length of the definition records
        public UInt32 DefinitionsLength2; // 0x38   // duplicate of 0x34 in every sample

        public string TagsetName;
        public string TagsetReportName;
        public List<TagDefinition> TagDefinitions = new();
        public Linkage[] Linkages = Array.Empty<Linkage>();

        public DgnStoreHdrElm Read(BinaryReader br)
        {
            Ehdr = new Elm_hdr().Read(br);
            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            TagsetId = br.ReadUInt32();
            TagOwnerId = br.ReadUInt32();
            if (TagsetId == TagsetIdTSet)
            {
                Dummy3 = br.ReadUInt32();
                DefinitionsLength = br.ReadUInt32();
                DefinitionsLength2 = br.ReadUInt32();

                // The tag definitions follow the fixed header at 0x3C and run up to the
                // attribute area. Each record is: name\0, u16 id, prompt\0, u16 tagType,
                // u16 valueSize, u16 propsMask, u8 unknown, value bytes (optionally NUL
                // terminated). Proven with the SDK's DgnTagDefinition/DgnTagValue and by
                // creating tag sets whose propsMask/tagType/value are known.
                // A tag element's dependency linkage roots at this DGNSTORE_HDR element,
                // and the u16 at 0xD0 in that tag matches one of these ids.
                long defsStart = br.BaseStream.Position;
                long attrStart = Ehdr.HeaderPosition + 2 * Ehdr.AttrOffset;
                int avail = (int)Math.Max(0, attrStart - defsStart);
                if (DefinitionsLength > 0 && DefinitionsLength <= (uint)avail)
                {
                    byte[] buf = br.ReadBytes((int)DefinitionsLength);
                    ParseTagDefinitions(buf);
                }

                // this is a tagset header, read the linkages for the set and report names
                Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
                TagsetName = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
                TagsetReportName = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_ReportName);
            }

            V8FileLoader.AddTagSetDefinition(this);
            return this;
        }

        private void ParseTagDefinitions(byte[] buf)
        {
            int p = 0;
            while (p < buf.Length)
            {
                int z = Array.IndexOf(buf, (byte)0, p);
                if (z <= p) break;
                string name = System.Text.Encoding.ASCII.GetString(buf, p, z - p);
                p = z + 1;
                if (p + 2 > buf.Length) break;
                UInt16 id = BitConverter.ToUInt16(buf, p);
                p += 2;
                z = Array.IndexOf(buf, (byte)0, p);
                if (z < 0) break;
                string prompt = System.Text.Encoding.ASCII.GetString(buf, p, z - p);
                p = z + 1;

                // tail: u16 tagType, u16 valueSize, u16 propsMask, u8 unknown, value bytes.
                // valueSize is the DgnTagValue size in bytes. Depending on how the value
                // was authored it may or may not include the trailing NUL, so consume one
                // optional NUL after the value (a tag name can never start with NUL).
                if (p + 7 > buf.Length) break;
                UInt16 tagType = BitConverter.ToUInt16(buf, p);
                UInt16 valueLength = BitConverter.ToUInt16(buf, p + 2);
                UInt16 propsMask = BitConverter.ToUInt16(buf, p + 4);
                byte unknown = buf[p + 6];
                p += 7;
                if (valueLength > (uint)(buf.Length - p)) break;
                byte[] valueBytes = new byte[valueLength];
                Array.Copy(buf, p, valueBytes, 0, valueLength);
                p += valueLength;
                if (p < buf.Length && buf[p] == 0) p++; // optional trailing NUL
                string defaultValue = TagUtils.DecodeTagDefinitionDefaultValue(tagType, valueBytes);

                TagDefinitions.Add(new TagDefinition
                {
                    Id = id,
                    Name = name,
                    Prompt = prompt,
                    TagType = tagType,
                    DefaultValueLength = valueLength,
                    PropertiesMask = propsMask,
                    Unknown = unknown,
                    DefaultValueBytes = valueBytes,
                    DefaultValue = defaultValue,
                });
            }
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}TagsetId='{new string(BitConverter.GetBytes(TagsetId).Reverse().Select(b => (char)b).ToArray())}'");
            sw.WriteLine($"{ident}TagOwnerId={TagOwnerId} ({TagOwnerId:X8})");
            sw.WriteLine($"{ident}TagsetName={TagsetName}");
            sw.WriteLine($"{ident}TagsetReportName={TagsetReportName}");
            if (DefinitionsLength > 0 || DefinitionsLength2 > 0)
            {
                sw.WriteLine($"{ident}DefinitionsLength={DefinitionsLength}");
                sw.WriteLine($"{ident}DefinitionsLength2={DefinitionsLength2}");
            }
            if (TagDefinitions.Count > 0)
            {
                sw.WriteLine($"{ident}TagsetDefinitions > ({TagDefinitions.Count} items, {DefinitionsLength} bytes)");
                foreach (var tagDefinition in TagDefinitions)
                {
                    tagDefinition.Dump(sw, level + 1);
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

    public class AttributeElm       // 37 (0x25)
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        public UInt32 Dummy1;   // 0x68 - always 0; meaning unknown
        public UInt32 Dummy2;   // 0x6c - always 0; meaning unknown
        public UInt32 Dummy3;   // 0x70 - always 0; meaning unknown
        public UInt32 Dummy4;   // 0x74 - always 0; meaning unknown
        public UInt32 Dummy5;   // 0x78 - always 0; meaning unknown
        public UInt32 Dummy6;   // 0x7c - always 0; meaning unknown
        public UInt32 Dummy7;   // 0x80 - always 0; meaning unknown
        public UInt32 Dummy8;   // 0x84 - always 0; meaning unknown
        public UInt32 Dummy9;   // 0x88 - always 0; meaning unknown (may contain Slant double for prop 23)
        public UInt32 Dummy10;  // 0x8c - always 0; meaning unknown
        public UInt32 Dummy11;  // 0x90 - always 0; meaning unknown
        public UInt32 Dummy12;  // 0x94 - always 0; meaning unknown
        public UInt16 Dummy13;  // 0x98 - always 3; constant across all samples (version???)
        public UInt16 TagFlags;       // 0x9a - flags: default=3; 19 when HideForSharedCellFlag=true; 11 when Justification=kCenterCenter
        public UInt32 Dummy15;  // 0x9c - always 0; meaning unknown
        public DPoint3d Origin; // 0xa0
        public DPoint3d Offset; // 0xb8
        public UInt16 TagDefinitionId;  // 0xd0, definition id inside the tag set
        public UInt16 TagType;  // 0xd2, TagType (MS_TAGTYPE_*); proven by changing a CHAR tag to LINT through the SDK (1 -> 3)
        public UInt32 TextFlags;    // 0xd4 - text formatting flags bitfield. Bits: 16=UseInterCharSpacing, 17=FixedWidthSpacing, 18=Underlined, 19=UseSlant, 20=Vertical, 21=RightToLeft, 22=ReverseMLine, 23=Kerning, 24=UseCodepage (inferred), 25=UseShxBigFont (inferred), 28=Subscript, 29=Superscript, 31=UseTextStyle. Bits 26-27, 30 unassigned/gap.
        public T_Adouble Slant;  // 0xd8 - always 0; meaning unknown, slant???
        public T_Adouble CharacterSpacing;  // 0xe0
        public T_Adouble UnderlineSpacing;  // 0xe8 - always 0; meaning unknown
        public double LengthMultiplier; // 0xf0
        public double HeightMultiplier; // 0xf8
        public T_Adouble[] Quat;    // 0x100
        public UInt32 FormattingFlags;  // 0x120 - formatting flags bitfield
        public UInt32 TextStyleId;  // 0x124 - always 0; meaning unknown
        public UInt32 Dummy29;  // 0x128 - always 0; meaning unknown
        public UInt32 FontNumber;  // 0x12c
        public TextElementJustification Justification;  // 0x130
        public UInt32 Dummy31;  // 0x134 - always 0; meaning unknown
        public UInt32 ValueLength;  // 0x138, byte length of the inline tag value    
        public UInt32 Dummy33;  // 0x13c - always 0; meaning unknown
        public byte[] ValueBytes;   // 0x140, raw inline tag value
        public string Value;    // decoded from ValueBytes using TagType

        /// <summary>TagFlags bit 4 (0x10): HideForSharedCellFlag. Default bit pattern is 0x03.</summary>
        public bool HideForSharedCellFlag => (TagFlags & 0x10u) != 0;
        /// <summary>TagFlags bit 3 (0x08): set when Justification=kCenterCenter.</summary>
        public bool JustificationCenterFlag => (TagFlags & 0x08u) != 0;
        /// <summary>TextFlags bit 16 (0x00010000): UseInterCharSpacingFlag.</summary>
        public bool UseInterCharSpacingFlag => (TextFlags & 0x00010000u) != 0;
        /// <summary>TextFlags bit 17 (0x00020000): FixedWidthSpacing.</summary>
        public bool FixedWidthSpacingFlag => (TextFlags & 0x00020000u) != 0;
        /// <summary>TextFlags bit 18 (0x00040000): Underlined.</summary>
        public bool UnderlinedFlag => (TextFlags & 0x00040000u) != 0;
        /// <summary>TextFlags bit 19 (0x00080000): UseSlant.</summary>
        public bool UseSlantFlag => (TextFlags & 0x00080000u) != 0;
        /// <summary>TextFlags bit 20 (0x00100000): Vertical.</summary>
        public bool VerticalFlag => (TextFlags & 0x00100000u) != 0;
        /// <summary>TextFlags bit 21 (0x00200000): RightToLeft.</summary>
        public bool RightToLeftFlag => (TextFlags & 0x00200000u) != 0;
        /// <summary>TextFlags bit 22 (0x00400000): ReverseMLine.</summary>
        public bool ReserveMLineFlag => (TextFlags & 0x00400000u) != 0;
        /// <summary>TextFlags bit 23 (0x00800000): Kerning.</summary>
        public bool KerningFlag => (TextFlags & 0x00800000u) != 0;
        /// <summary>TextFlags bit 24 (0x01000000): UseCodepage. Inferred from ODA Toolkit DgTagElement.h macro order; not confirmed by any test bin file.</summary>
        public bool UseCodepageFlag => (TextFlags & 0x01000000u) != 0;
        /// <summary>TextFlags bit 25 (0x02000000): UseShxBigFont. Inferred from ODA Toolkit DgTagElement.h macro order; not confirmed by any test bin file.</summary>
        public bool UseShxBigFontFlag => (TextFlags & 0x02000000u) != 0;
        /// <summary>TextFlags bit 28 (0x10000000): Subscript.</summary>
        public bool SubscriptFlag => (TextFlags & 0x10000000u) != 0;
        /// <summary>TextFlags bit 29 (0x20000000): Superscript.</summary>
        public bool SuperscriptFlag => (TextFlags & 0x20000000u) != 0;
        /// <summary>TextFlags bit 31 (0x80000000): UseTextStyle.</summary>
        public bool UseTextStyleFlag => (TextFlags & 0x80000000u) != 0;
        /// <summary>FormattingFlags bit 0 (0x00000001): Overline.</summary>
        public bool OverlineFlag => (FormattingFlags & 0x00000001u) != 0;
        /// <summary>FormattingFlags bit 12 (0x00001000): FullJustification.</summary>
        public bool FullJustificationFlag => (FormattingFlags & 0x00001000u) != 0;
        /// <summary>FormattingFlags bit 14 (0x00004000): AcadInterCharSpacing.</summary>
        public bool AcadInterCharSpacingFlag => (FormattingFlags & 0x00004000u) != 0;
        /// <summary>FormattingFlags bit 15 (0x00008000): Bold.</summary>
        public bool BoldFlag => (FormattingFlags & 0x00008000u) != 0;
        /// <summary>FormattingFlags bit 24 (0x01000000): Backwards.</summary>
        public bool BackwardsFlag => (FormattingFlags & 0x01000000u) != 0;
        /// <summary>FormattingFlags bit 25 (0x02000000): UpsideDown.</summary>
        public bool UpsideDownFlag => (FormattingFlags & 0x02000000u) != 0;
        /// <summary>FormattingFlags bit 26 (0x04000000): AcadFittedText.</summary>
        public bool AcadFittedTextFlag => (FormattingFlags & 0x04000000u) != 0;
        /// <summary>Unscaled LengthMultiplier value (stored as scaled double at 0xF0).</summary>
        public double LengthMultiplierValue => LengthMultiplier / 1666666.666666667;
        /// <summary>Unscaled HeightMultiplier value (stored as scaled double at 0xF8).</summary>
        public double HeightMultiplierValue => HeightMultiplier / 1666666.666666667;
        public UInt64 TagSetElementId;
        public Linkage[] Linkages;

        public AttributeElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            Dummy3 = br.ReadUInt32();
            Dummy4 = br.ReadUInt32();
            Dummy5 = br.ReadUInt32();
            Dummy6 = br.ReadUInt32();
            Dummy7 = br.ReadUInt32();
            Dummy8 = br.ReadUInt32();
            Dummy9 = br.ReadUInt32();
            Dummy10 = br.ReadUInt32();
            Dummy11 = br.ReadUInt32();
            Dummy12 = br.ReadUInt32();
            Dummy13 = br.ReadUInt16();
            TagFlags = br.ReadUInt16();
            Dummy15 = br.ReadUInt32();
            Origin = new DPoint3d().Read(br);
            Offset = new DPoint3d().Read(br);
            TagDefinitionId = br.ReadUInt16();
            TagType = br.ReadUInt16();
            TextFlags = br.ReadUInt32();
            Slant = br.ReadDouble();
            CharacterSpacing = br.ReadDouble();
            UnderlineSpacing = br.ReadDouble();
            LengthMultiplier = br.ReadDouble();
            HeightMultiplier = br.ReadDouble();
            Quat = new T_Adouble[4];
            for (int i = 0; i < 4; i++)
            {
                Quat[i] = br.ReadDouble();
            }
            FormattingFlags = br.ReadUInt32();
            TextStyleId = br.ReadUInt32();
            Dummy29 = br.ReadUInt32();
            FontNumber = br.ReadUInt32();
            Justification = (TextElementJustification)br.ReadUInt32();
            Dummy31 = br.ReadUInt32();
            ValueLength = br.ReadUInt32();
            Dummy33 = br.ReadUInt32();

            // The tag value is stored inline immediately after Dummy33.
            // ValueLength holds its byte length; the dumper proved this by renaming
            // a tag through the MicroStation SDK (length 1 -> 9, bytes at 0x140
            // became "Zq7x9K2p\0"). TagType (0xD2) selects how the bytes are decoded.
            int valueStart = (int)br.BaseStream.Position;
            int attributeStart = (int)(Ehdr.HeaderPosition + 2 * Ehdr.AttrOffset);
            int valueRoom = attributeStart - valueStart;
            if (ValueLength > 0 && ValueLength <= (uint)valueRoom && valueRoom > 0)
            {
                ValueBytes = br.ReadBytes((int)ValueLength);
            }
            else
            {
                ValueBytes = Array.Empty<byte>();
            }
            Value = TagUtils.DecodeValue(TagType, ValueBytes);

            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);

            // The owning tag set is recorded as a dependency linkage with app id
            // 10007 (DEPENDENCYAPPID_TagSetDef); its root is the type 39 element id.
            TagSetElementId = DepLinkage.FindTagSetElementId(Linkages);
            return this;
        }

        /// <summary>The tag set this tag belongs to, if it has been parsed.</summary>
        public bool TryGetTagSetDefinition(out TagSetDefinition tagSet)
        {
            return V8FileLoader.TryGetTagSetDefinition(TagSetElementId, out tagSet);
        }

        /// <summary>
        /// The tag definition referenced by <see cref="TagDefinitionId"/> inside
        /// the owning tag set, or null when the set/definition is not available.
        /// </summary>
        public TagDefinition ResolvedTagDefinition
        {
            get
            {
                if (!TryGetTagSetDefinition(out var tagSet))
                    return null;
                return tagSet.FindDefinition(TagDefinitionId);
            }
        }

        /// <summary>
        /// The value this tag element actually displays: the inline value stored
        /// at 0x140 when the element carries one (ValueLength &gt; 0), otherwise
        /// the default value from its tag definition. This matches the SDK note
        /// on ITagCreateData::SetAttributeValue ("by default, the value comes
        /// from the default value of tag in the tagset").
        /// </summary>
        public string EffectiveValue
        {
            get
            {
                if (ValueLength > 0)
                    return Value;
                return ResolvedTagDefinition?.DefaultValue ?? string.Empty;
            }
        }

        public bool UsesDefaultValue => ValueLength == 0;

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}Dummy3={Dummy3}");
            sw.WriteLine($"{ident}Dummy4={Dummy4}");
            sw.WriteLine($"{ident}Dummy5={Dummy5}");
            sw.WriteLine($"{ident}Dummy6={Dummy6}");
            sw.WriteLine($"{ident}Dummy7={Dummy7}");
            sw.WriteLine($"{ident}Dummy8={Dummy8}");
            sw.WriteLine($"{ident}Dummy9={Dummy9}");
            sw.WriteLine($"{ident}Dummy10={Dummy10}");
            sw.WriteLine($"{ident}Dummy11={Dummy11}");
            sw.WriteLine($"{ident}Dummy12={Dummy12}");
            sw.WriteLine($"{ident}Dummy13={Dummy13}");
            sw.WriteLine($"{ident}TagFlags=0x{TagFlags:X4} >");
            sw.WriteLine($"{ident}  HideForSharedCellFlag={HideForSharedCellFlag}");
            sw.WriteLine($"{ident}  JustificationCenterFlag={JustificationCenterFlag}");
            sw.WriteLine($"{ident}Dummy15={Dummy15}");
            sw.WriteLine($"{ident}Origin >");
            Origin.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Offset >");
            Offset.Dump(sw, level + 1);
            sw.WriteLine($"{ident}TagDefinitionId={TagDefinitionId}");   // 0xD0: id inside the tag-set element referenced by the 0x56D0 dependency linkage
            sw.WriteLine($"{ident}TagType={TagType} ({TagUtils.GetTagTypeName(TagType)})");
            sw.WriteLine($"{ident}TextFlags=0x{TextFlags:X8}");
            sw.WriteLine($"{ident}  UseInterCharSpacingFlag={UseInterCharSpacingFlag}");
            sw.WriteLine($"{ident}  FixedWidthSpacingFlag={FixedWidthSpacingFlag}");
            sw.WriteLine($"{ident}  UnderlinedFlag={UnderlinedFlag}");
            sw.WriteLine($"{ident}  UseSlantFlag={UseSlantFlag}");
            sw.WriteLine($"{ident}  VerticalFlag={VerticalFlag}");
            sw.WriteLine($"{ident}  RightToLeftFlag={RightToLeftFlag}");
            sw.WriteLine($"{ident}  ReserveMLineFlag={ReserveMLineFlag}");
            sw.WriteLine($"{ident}  KerningFlag={KerningFlag}");
            sw.WriteLine($"{ident}  UseCodepageFlag={UseCodepageFlag}");
            sw.WriteLine($"{ident}  UseShxBigFontFlag={UseShxBigFontFlag}");
            sw.WriteLine($"{ident}  SubscriptFlag={SubscriptFlag}");
            sw.WriteLine($"{ident}  SuperscriptFlag={SuperscriptFlag}");
            sw.WriteLine($"{ident}  UseTextStyleFlag={UseTextStyleFlag}");
            sw.WriteLine($"{ident}Slant={Slant}");
            sw.WriteLine($"{ident}CharacterSpacing={CharacterSpacing}");
            sw.WriteLine($"{ident}UnderlineSpacing={UnderlineSpacing}");
            sw.WriteLine($"{ident}LengthMultiplier={LengthMultiplier} (unscaled={LengthMultiplierValue})");
            sw.WriteLine($"{ident}HeightMultiplier={HeightMultiplier} (unscaled={HeightMultiplierValue})");
            for (int i = 0; i < 4; i++)
            {
                sw.WriteLine($"{ident}Quat[{i}]={Quat[i]}");
            }
            sw.WriteLine($"{ident}FormattingFlags=0x{FormattingFlags:X8} >");
            sw.WriteLine($"{ident}  OverlineFlag={OverlineFlag}");
            sw.WriteLine($"{ident}  FullJustificationFlag={FullJustificationFlag}");
            sw.WriteLine($"{ident}  AcadInterCharSpacingFlag={AcadInterCharSpacingFlag}");
            sw.WriteLine($"{ident}  BoldFlag={BoldFlag}");
            sw.WriteLine($"{ident}  BackwardsFlag={BackwardsFlag}");
            sw.WriteLine($"{ident}  UpsideDownFlag={UpsideDownFlag}");
            sw.WriteLine($"{ident}  AcadFittedTextFlag={AcadFittedTextFlag}");
            sw.WriteLine($"{ident}TextStyleId={TextStyleId}");
            sw.WriteLine($"{ident}Dummy29={Dummy29}");
            sw.WriteLine($"{ident}FontNumber={FontNumber}");
            sw.WriteLine($"{ident}Justification={Justification}");
            sw.WriteLine($"{ident}Dummy31={Dummy31}");
            sw.WriteLine($"{ident}ValueLength={ValueLength}");
            sw.WriteLine($"{ident}Dummy33={Dummy33}");
            sw.WriteLine($"{ident}Value=\"{Value}\"");
            sw.WriteLine($"{ident}TagSetElementId=0x{TagSetElementId:X16}");
            if (TryGetTagSetDefinition(out var tagSet))
            {
                sw.WriteLine($"{ident}TagSetName={tagSet.TagsetName}");
                var tagDefinition = tagSet.FindDefinition(TagDefinitionId);
                sw.WriteLine($"{ident}TagDefinitionName={(tagDefinition != null ? tagDefinition.Name : "<not found>")}");
            }
            else
            {
                sw.WriteLine($"{ident}TagSetName=<unresolved>");
            }
            sw.WriteLine($"{ident}EffectiveValue=\"{EffectiveValue}\" (from {(UsesDefaultValue ? "definition default" : "inline value")})");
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

    public struct SharedCellDefElm      // 34
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        public UInt32 ComponentCount;
        public byte Unused0x6C;     // 0x6c - always 0 in corpus; preserved by ODA dgnIn/dgnOutFields
        public byte Anonymous;      // 0x6d - anonymous (unnamed) shared cell definition
        public UInt16 ClassMap;     // 0x6e - cache of child element classes, bit 0 = class 0 present
        public DRange3d Range;      // 0x70
        public RotMatrix RotMatrix; // 0xa0
        public DPoint3d Origin;     // 0xe8
        public string Name;
        public string Description;
        public Linkage[] Linkages;

        public SharedCellDefElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            Unused0x6C = br.ReadByte();
            Anonymous = br.ReadByte();
            ClassMap = br.ReadUInt16();
            Range = new DRange3d().Read(br);
            RotMatrix = new RotMatrix().Read(br);
            Origin = new DPoint3d().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");
            sw.WriteLine($"{ident}Unused0x6C={Unused0x6C}");
            sw.WriteLine($"{ident}Anonymous={Anonymous}");
            sw.WriteLine($"{ident}ClassMap={ClassMap}");
            sw.WriteLine($"{ident}Range >");
            Range.Dump(sw, level + 1);
            sw.WriteLine($"{ident}RotMatrix >");
            RotMatrix.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Origin >");
            Origin.Dump(sw, level + 1);
            if (!string.IsNullOrEmpty(Name))
                sw.WriteLine($"{ident}Name={Name}");
            if (!string.IsNullOrEmpty(Description))
                sw.WriteLine($"{ident}Description={Description}");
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

    public struct SharedCellElm     // 35
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        public UInt32 Reserved;         // 0x68 - reserved, must be 0 (OdDg ESharedCellInst::isZeroReserved)
        public ScOverride SCOverride;   // 0x6c
        public UInt16 ClassMap;     // 0x6e
        public DRange3d Range;      // 0x70
        public RotMatrix RotMatrix; // 0xa0
        public DPoint3d Origin;     // 0xe8
        public string Name;
        public string Description;
        public Linkage[] Linkages;

        public SharedCellElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            Reserved = br.ReadUInt32();
            SCOverride = new ScOverride().Read(br);
            ClassMap = br.ReadUInt16();
            Range = new DRange3d().Read(br);
            RotMatrix = new RotMatrix().Read(br);
            Origin = new DPoint3d().Read(br);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Reserved={Reserved}");
            sw.WriteLine($"{ident}SCOverride >");
            SCOverride.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ClassMap={ClassMap}");
            sw.WriteLine($"{ident}Range >");
            Range.Dump(sw, level + 1);
            sw.WriteLine($"{ident}RotMatrix >");
            RotMatrix.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Origin >");
            Origin.Dump(sw, level + 1);
            if (!string.IsNullOrEmpty(Name))
                sw.WriteLine($"{ident}Name={Name}");
            if (!string.IsNullOrEmpty(Description))
                sw.WriteLine($"{ident}Description={Description}");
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

    public enum MultilineOffsetMode : byte
    {
        kByWorkLine = 0,
        kByCenter = 1,
        kByMaximum = 2,
        kByMinimum = 3
    }

    public struct MultilineElm     // 36
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        // Element-relative offsets (fixed body starts at element+0x68 = Elm_hdr(32) + Dhdr(72));
        // body-relative offset = element-relative - 0x68.
        public double OrgCapAngle;      // element+0x68 (body+0x00)
        public double EndCapAngle;      // element+0x70 (body+0x08)
        public UInt32 Dummy1;           // element+0x78 (body+0x10) - always 0; meaning unknown
        public UInt16 NPoints;          // element+0x7C (body+0x14)
        public byte Dummy2;             // element+0x7E (body+0x16) - always 3; meaning unknown
        public byte NProfiles;          // element+0x7F (body+0x17)
        public byte NOptions;           // element+0x80 (body+0x18) - flags; meaning unknown
        public byte NBreaks;            // element+0x81 (body+0x19)
        public UInt16 Closed;           // element+0x82 (body+0x1A) - shared u16: bit0=Closed flag, bit15=OffsetIsValidFlag
        /// <summary>Closed flag: bit 0 of Closed u16. 0=open, 1=closed (confirmed via setClosedFlag).</summary>
        public bool IsClosed => (Closed & 1u) != 0;
        /// <summary>OffsetIsValidFlag: bit 15 of Closed u16 (confirmed via setOffsetIsValidFlag).</summary>
        public bool OffsetIsValid => (Closed & 0x8000u) != 0;
        // element+0x84-0x97 (body+0x1C-0x2F): Dummy4-Dummy9 region. Dummy4 (u32 at element+0x84)
        // holds OffsetMode as its most-significant byte (element+0x87). Dummy5-Dummy9 always 0.
        // Dummy4 (element+0x84): MSB byte (element+0x87) = OffsetMode enum.
        // Dummy5-Dummy9: always 0, meaning unknown.
        public UInt32 OffsetModePacked; // element+0x84 (body+0x1C) - MSB byte at element+0x87 = OffsetMode enum (0=kByWorkLine,1=kByCenter,2=kByMaximum,3=kByMinimum)
        public UInt32 Dummy5;           // element+0x88 (body+0x20) - always 0; meaning unknown
        public UInt32 Dummy6;           // element+0x8C (body+0x24) - always 0; meaning unknown
        public UInt32 Dummy7;           // element+0x90 (body+0x28) - always 0; meaning unknown
        public UInt32 Dummy8;           // element+0x94 (body+0x2C) - always 0; meaning unknown
        public double Dummy9;           // element+0x98 (body+0x30) - always 0; meaning unknown
        // Symbology at body+0x38/0x4C/0x60 (= element+0xA0/0xB4/0xC8), each 20 bytes.
        MlineSymbology OrgCap;          // element+0xA0 (body+0x38)
        MlineSymbology EndCap;          // element+0xB4 (body+0x4C)
        MlineSymbology MidCap;          // element+0xC8 (body+0x60)
        public UInt32 Dummy10;          // element+0xDC (body+0x74)
        public UInt32 Dummy11;          // element+0xE0 (body+0x78)
        public UInt32 Dummy12;          // element+0xE4 (body+0x7C)
        public DPoint3d ZVector;        // element+0xE8 (body+0x80) - 3 doubles
        public MlineProfile[] Profiles; // element+0x100 (body+0x98), NProfiles entries
        public MlinePoint[] Points;     // NPoints entries
        public MlineBreak[] Breaks;     // NBreaks entries
        public Linkage[] Linkages;

        /// <summary>OffsetMode enum stored in the most-significant byte of OffsetModePacked (element+0x87).</summary>
        public MultilineOffsetMode OffsetMode => (MultilineOffsetMode)((OffsetModePacked >> 24) & 0xFF);

        public MultilineElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            OrgCapAngle = br.ReadDouble();
            EndCapAngle = br.ReadDouble();
            Dummy1 = br.ReadUInt32();
            NPoints = br.ReadUInt16();
            Dummy2 = br.ReadByte();
            NProfiles = br.ReadByte();
            NOptions = br.ReadByte();
            NBreaks = br.ReadByte();
            Closed = br.ReadUInt16();
            OffsetModePacked = br.ReadUInt32();
            Dummy5 = br.ReadUInt32();
            Dummy6 = br.ReadUInt32();
            Dummy7 = br.ReadUInt32();
            Dummy8 = br.ReadUInt32();
            Dummy9 = br.ReadDouble();
            // Symbology at body+0x38/0x4C/0x60 (= element+0xA0/0xB4/0xC8), then Dummy10-12,
            // ZVector at body+0x80 (= element+0xE8), Profiles at body+0x98 (= element+0x100).
            // Sequential reading reaches these offsets correctly because the preceding
            // fixed fields sum to body+0x38 before OrgCap.
            OrgCap = new MlineSymbology().Read(br);
            EndCap = new MlineSymbology().Read(br);
            MidCap = new MlineSymbology().Read(br);
            Dummy10 = br.ReadUInt32();
            Dummy11 = br.ReadUInt32();
            Dummy12 = br.ReadUInt32();
            ZVector = new DPoint3d().Read(br);
            Profiles = new MlineProfile[NProfiles];
            for (int i = 0; i < NProfiles; i++)
            {
                Profiles[i] = new MlineProfile().Read(br);
            }
            Points = new MlinePoint[NPoints];
            for (int i = 0; i < NPoints; i++)
            {
                Points[i] = new MlinePoint().Read(br);
            }
            Breaks = new MlineBreak[NBreaks];
            for (int i = 0; i < NBreaks; i++)
            {
                Breaks[i] = new MlineBreak().Read(br);
            }
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}OrgCapAngle={OrgCapAngle}");
            sw.WriteLine($"{ident}EndCapAngle={EndCapAngle}");
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}NPoints={NPoints}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}NProfiles={NProfiles}");
            sw.WriteLine($"{ident}NOptions={NOptions}");
            sw.WriteLine($"{ident}NBreaks={NBreaks}");
            sw.WriteLine($"{ident}Closed={Closed} (IsClosed={IsClosed}, OffsetIsValid={OffsetIsValid})");
            sw.WriteLine($"{ident}OffsetModePacked={OffsetModePacked} (OffsetMode={OffsetMode})");
            sw.WriteLine($"{ident}Dummy5={Dummy5}");
            sw.WriteLine($"{ident}Dummy6={Dummy6}");
            sw.WriteLine($"{ident}Dummy7={Dummy7}");
            sw.WriteLine($"{ident}Dummy8={Dummy8}");
            sw.WriteLine($"{ident}Dummy9={Dummy9}");
            sw.WriteLine($"{ident}OrgCap >");
            OrgCap.Dump(sw, level + 1);
            sw.WriteLine($"{ident}EndCap >");
            EndCap.Dump(sw, level + 1);
            sw.WriteLine($"{ident}MidCap >");
            MidCap.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dummy10={Dummy10}");
            sw.WriteLine($"{ident}Dummy11={Dummy11}");
            sw.WriteLine($"{ident}Dummy12={Dummy12}");
            sw.WriteLine($"{ident}ZVector >");
            ZVector.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Profiles >");
            for (int i = 0; i < NProfiles; i++)
            {
                sw.WriteLine($"{ident}  Profiles[{i}] >");
                Profiles[i].Dump(sw, level + 2);
            }
            sw.WriteLine($"{ident}Points >");
            for (int i = 0; i < NPoints; i++)
            {
                sw.WriteLine($"{ident}  Points[{i}] >");
                Points[i].Dump(sw, level + 2);
            }
            sw.WriteLine($"{ident}Breaks >");
            for (int i = 0; i < NBreaks; i++)
            {
                sw.WriteLine($"{ident}  Breaks[{i}] >");
                Breaks[i].Dump(sw, level + 2);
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

    public struct RasterReferenceAttachmentElm     // 90
    {
        public Elm_hdr Ehdr;
        public UInt32 ComponentCount;   // 0x20
        public UInt16 Dummy1;           // 0x24
        public UInt16 Dummy2;           // 0x26
        public UInt32 Dummy3;           // 0x28
        public UInt32 Dummy4;           // 0x2c
        public UInt32 Dummy5;           // 0x30
        public UInt32 Dummy6;           // 0x34
        public UInt64 RasterHierarchyId;           // 0x38
        public UInt32 Dummy8;           // 0x40
        public UInt32 Dummy9;           // 0x44
        public UInt32 Dummy10;          // 0x48
        public UInt32 Dummy11;          // 0x4c
        public UInt32 Dummy12;          // 0x50
        public UInt32 Dummy13;          // 0x54
        public UInt32 Dummy14;          // 0x58
        public UInt32 Dummy15;          // 0x5c
        public UInt32 Dummy16;          // 0x60
        public UInt32 Dummy17;          // 0x64
        public UInt32 Dummy18;          // 0x68
        public UInt32 Dummy19;          // 0x6c
        public UInt32 Dummy20;          // 0x70
        public UInt32 Dummy21;          // 0x74
        public string Name;
        public string Description;
        public string FileName;
        public string FullReferencePath;
        public Linkage[] Linkages;

        public RasterReferenceAttachmentElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            ComponentCount = br.ReadUInt32();
            Dummy1 = br.ReadUInt16();
            Dummy2 = br.ReadUInt16();
            Dummy3 = br.ReadUInt32();
            Dummy4 = br.ReadUInt32();
            Dummy5 = br.ReadUInt32();
            Dummy6 = br.ReadUInt32();
            RasterHierarchyId = br.ReadUInt64();
            Dummy8 = br.ReadUInt32();
            Dummy9 = br.ReadUInt32();
            Dummy10 = br.ReadUInt32();
            Dummy11 = br.ReadUInt32();
            Dummy12 = br.ReadUInt32();
            Dummy13 = br.ReadUInt32();
            Dummy14 = br.ReadUInt32();
            Dummy15 = br.ReadUInt32();
            Dummy16 = br.ReadUInt32();
            Dummy17 = br.ReadUInt32();
            Dummy18 = br.ReadUInt32();
            Dummy18 = br.ReadUInt32();
            Dummy20 = br.ReadUInt32();
            Dummy21 = br.ReadUInt32();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            FileName = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_FileName);
            FullReferencePath = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_FullReferencePath);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ComponentCount={ComponentCount}");
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}Dummy3={Dummy3}");
            sw.WriteLine($"{ident}Dummy4={Dummy4}");
            sw.WriteLine($"{ident}Dummy5={Dummy5}");
            sw.WriteLine($"{ident}Dummy6={Dummy6}");
            sw.WriteLine($"{ident}RasterHierarchyId={RasterHierarchyId} ({RasterHierarchyId:X16})");
            sw.WriteLine($"{ident}Dummy8={Dummy8}");
            sw.WriteLine($"{ident}Dummy9={Dummy9}");
            sw.WriteLine($"{ident}Dummy10={Dummy10}");
            sw.WriteLine($"{ident}Dummy11={Dummy11}");
            sw.WriteLine($"{ident}Dummy12={Dummy12}");
            sw.WriteLine($"{ident}Dummy13={Dummy13}");
            sw.WriteLine($"{ident}Dummy14={Dummy14}");
            sw.WriteLine($"{ident}Dummy15={Dummy15}");
            sw.WriteLine($"{ident}Dummy16={Dummy16}");
            sw.WriteLine($"{ident}Dummy17={Dummy17}");
            sw.WriteLine($"{ident}Dummy18={Dummy18}");
            sw.WriteLine($"{ident}Dummy19={Dummy19}");
            sw.WriteLine($"{ident}Dummy20={Dummy20}");
            sw.WriteLine($"{ident}Dummy21={Dummy21}");
            if (!string.IsNullOrEmpty(Name))
                sw.WriteLine($"{ident}Name={Name}");
            if (!string.IsNullOrEmpty(Description))
                sw.WriteLine($"{ident}Description={Description}");
            if (!string.IsNullOrEmpty(FileName))
                sw.WriteLine($"{ident}FileName={FileName}");
            if (!string.IsNullOrEmpty(FullReferencePath))
                sw.WriteLine($"{ident}FullReferencePath={FullReferencePath}");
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

    public struct RasterReferenceComponentElm     // 91
    {
        public Elm_hdr Ehdr;
        public UInt16 Type;       // 0x20
        public UInt16 Dummy2;       // 0x22
        public UInt32 Dummy3;       // 0x24

        // type == 0x0007
        public DPoint3d Origin;     // 0x28
        public DRange1d Extent;     // 0x40
        public DVec3d UVector;      // 0x88
        public DVec3d VVector;      // 0xa8

        // type == 0x0004
        public UInt16 Dummy4;              // 0x28
        public UInt32 NumClipPoints;       // 0x2a
        public UInt16 Dummy5;              // 0x2e
        public DPoint2d[] ClipPoints;


        public string Name;
        public string Description;
        public Linkage[] Linkages;

        public RasterReferenceComponentElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Type = br.ReadUInt16();
            Dummy2 = br.ReadUInt16();
            Dummy3 = br.ReadUInt32();
            switch (Type)
            {
                case 0x04:
                    // clip points
                    Dummy4 = br.ReadUInt16();
                    NumClipPoints = br.ReadUInt32();
                    // skip 2 bytes (alignement)
                    Dummy5 = br.ReadUInt16();
                    ClipPoints = new DPoint2d[NumClipPoints];
                    for (int i = 0; i < NumClipPoints; i++)
                    {
                        ClipPoints[i] = new DPoint2d().Read(br);
                    }
                    break;
                case 0x07:
                    break;
                case 0x08:
                    break;
                case 0x09:
                    break;
                case 0x0B:
                    break;
            }

            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Type={Type}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}Dummy3={Dummy3}");
            switch (Type)
            {
                case 0x04:
                    // clip points
                    sw.WriteLine($"{ident}Dummy4={Dummy4}");
                    sw.WriteLine($"{ident}NumClipPoints={NumClipPoints}");
                    //sw.WriteLine($"{ident}Dummy5={Dummy5}");
                    sw.WriteLine($"{ident}ClipPoints >");
                    for (int i = 0; i < NumClipPoints; i++)
                    {
                        ClipPoints[i].Dump(sw, level + 1);
                    }
                    break;
                case 0x07:
                    break;
                case 0x08:
                    break;
                case 0x09:
                    break;
                case 0x0B:
                    break;
            }
            if (!string.IsNullOrEmpty(Name))
                sw.WriteLine($"{ident}Name={Name}");
            if (!string.IsNullOrEmpty(Description))
                sw.WriteLine($"{ident}Description={Description}");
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

    public enum RasterFrameGeoPriority : uint
    {
        FromPreferences = 0,
        Attachment = 1,
        RasterHeader = 2,
        SisterFile = 3
    }

    public enum RasterFrameColorMode : ushort
    {
        UnknownMode = 0,
        RGBMode = 1,
        Colors16Mode = 2,
        Colors256Mode = 3,
        GrayscaleMode = 4,
        MonochromeMode = 5,
        RGBAMode = 6,
        Colors2Mode = 9
    }

    public enum RasterFrameDrawingPlane : uint
    {
        UnknownPlane = 0,
        BackgroundPlane = 1,
        DesignPlane = 2,
        ForegroundPlane = 3
    }

    /// <summary>
    /// Raster frame element (type 94). One frame is paired 1:1 with a
    /// raster reference attachment (type 90) in the same model; the frame is
    /// the graphic element and carries a 512 byte opaque cached block
    /// (<see cref="RasterHeaderCache"/>) whose structure is only partly known.
    ///
    /// The layout below is the serialization order of
    /// OdDgRasterFrameImpl (TG_Db 27.9), validated byte by byte against the
    /// type 94 elements of GISData.dgn and Raster1.dgn.
    /// </summary>
    public struct RasterFrameElm     // 94
    {
        public Elm_hdr Ehdr;
        public Disp_hdr Dhdr;
        public UInt32 Dummy1;                       // 0x68 - always 0 in corpus
        public UInt32 Dummy2;                       // 0x6c - always 5 in corpus
        public UInt32 Flags;                        // 0x70
        public UInt32 Reserved1;                    // 0x74
        public DMatrix4d Transformation;            // 0x78 - OdGeMatrix3d, row major
        public UInt32 PageNumber;                   // 0xf8
        public RasterFrameColorMode ColorMode;      // 0xfc
        public UInt16 Dummy3;                       // 0xfe
        public UInt32 Dummy4;                       // 0x100
        public UInt32 Reserved2;                    // 0x104
        public DPoint2d RasterDimensions;           // 0x108 - UOR extent
        public DPoint2d ScanningResolution;         // 0x118 - dots per inch (0 = unknown)
        public UInt32 DisplayFlags;                 // 0x128
        public UInt32 RasterLayer;                  // 0x12c
        public double ViewGamma;                    // 0x130
        public double PlotGamma;                    // 0x138
        public UInt32 TintColorIndex;               // 0x140
        public UInt32 ForegroundColorIndex;         // 0x144
        public UInt32 BackgroundColorIndex;         // 0x148
        public UInt32 HighlightColorIndex;          // 0x14c
        public sbyte Contrast;                      // 0x150 - -128..127, displayed as -1..1
        public sbyte Brightness;                    // 0x151 - -128..127, displayed as -1..1
        public byte AllColorsTransparentPercent;    // 0x152 - 0..255 -> 0..1
        public byte Reserved3;                      // 0x153
        public byte UnknownFlag154;                 // 0x154 - no public getter; 0/1 in corpus
        public byte Reserved4;                      // 0x155
        public UInt16 Reserved5;                    // 0x156
        // 0x158 is a union selected by ColorMode:
        //   RGB/RGBA  -> UInt32 TransparentColor
        //   all other -> four palette/transparency bytes
        public UInt32 TransparentColor;               // 0x158 (RGB/RGBA only)
        public byte UnknownTransparentByte;           // 0x158 (other modes)
        public byte BGTransparentPercent;             // 0x159 (other modes) - 0..255
        public byte TransparentColorPaletteIndex;     // 0x15a (other modes)
        public byte TransparentPercent;               // 0x15b (other modes) - 0..255
        public byte[] RasterHeaderCache;            // 0x15c - 0x200 byte opaque cached block (partly unknown)
        public UInt32 Reserved6;                    // 0x35c
        public UInt32 GeoTiffUnitFlags;             // 0x360 - UnitBase bits 0-2, UnitSystem bits 3-5
        public UInt32 Reserved7;                    // 0x364
        public UInt32 WorldFileUnitFlags;           // 0x368 - UnitBase bits 0-2, UnitSystem bits 3-5
        public UInt32 Reserved8;                    // 0x36c
        public double GeoTiffNumerator;             // 0x370
        public double GeoTiffDenominator;           // 0x378
        public double WorldFileNumerator;           // 0x380
        public double WorldFileDenominator;         // 0x388
        public double GeoTiffDefaultUnitFactor;     // 0x390
        public double WorldFileDefaultUnitFactor;   // 0x398
        public byte[] Reserved9;                    // 0x3a0 - 0x60 bytes
        public string LogicalName;
        public string Description;
        public string FileName;
        public string FullFileName;
        public Linkage[] Linkages;

        public bool IgnoreRotationFlag => (Flags & 0x0001) != 0;
        // TG_Db stores the inverse: bit 1 means "writable".
        public bool ReadOnlyFlag => (Flags & 0x0002) == 0;
        public RasterFrameGeoPriority GeoPriority => (RasterFrameGeoPriority)((Flags >> 2) & 0x3);
        public bool WUAsGeoTiffDefaultUnitsFlag => (Flags & 0x0080) != 0;
        public bool UseUnitDefinitionGeoKeyFlag => (Flags & 0x0100) != 0;

        public RasterFrameDrawingPlane DrawingPlane => (RasterFrameDrawingPlane)((DisplayFlags >> 15) & 0x3);
        public bool TransparentFlag => (DisplayFlags & (1u << 19)) != 0;
        public bool ClippingFlag => (DisplayFlags & (1u << 21)) != 0;
        public bool PrintableFlag => (DisplayFlags & (1u << 22)) != 0;
        public bool InvertFlag => (DisplayFlags & (1u << 23)) != 0;
        // ODA uses a zero based view index: 0 -> bit 31, 7 -> bit 24.
        public bool GetDisplayAtViewFlag(int viewIndex) => (DisplayFlags & (1u << (31 - viewIndex))) != 0;

        // Two positions in the opaque cached block are known; the rest is
        // passed through untouched.
        public byte CacheByte4 => RasterHeaderCache != null && RasterHeaderCache.Length > 4 ? RasterHeaderCache[4] : (byte)0;
        public UInt32 CacheTailValue => RasterHeaderCache != null && RasterHeaderCache.Length >= 0x200 ? BitConverter.ToUInt32(RasterHeaderCache, 0x1FC) : 0;

        public double ContrastValue => Contrast < 0 ? Contrast / 128.0 : Contrast / 127.0;
        public double BrightnessValue => Brightness < 0 ? Brightness / 128.0 : Brightness / 127.0;
        public double AllColorsTransparentPercentValue => AllColorsTransparentPercent / 255.0;
        public double BGTransparentPercentValue => BGTransparentPercent / 255.0;
        public double TransparentPercentValue => TransparentPercent / 255.0;

        public uint GeoTiffUnitBase => GeoTiffUnitFlags & 0x7;
        public uint GeoTiffUnitSystem => (GeoTiffUnitFlags >> 3) & 0x7;
        public uint WorldFileUnitBase => WorldFileUnitFlags & 0x7;
        public uint WorldFileUnitSystem => (WorldFileUnitFlags >> 3) & 0x7;

        public RasterFrameElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            Dhdr = new Disp_hdr().Read(br);
            // body starts at 0x68
            Dummy1 = br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            Flags = br.ReadUInt32();
            Reserved1 = br.ReadUInt32();
            Transformation = new DMatrix4d().Read(br);
            PageNumber = br.ReadUInt32();
            ColorMode = (RasterFrameColorMode)br.ReadUInt16();
            Dummy3 = br.ReadUInt16();
            Dummy4 = br.ReadUInt32();
            Reserved2 = br.ReadUInt32();
            RasterDimensions = new DPoint2d().Read(br);
            ScanningResolution = new DPoint2d().Read(br);
            DisplayFlags = br.ReadUInt32();
            RasterLayer = br.ReadUInt32();
            ViewGamma = br.ReadDouble();
            PlotGamma = br.ReadDouble();
            TintColorIndex = br.ReadUInt32();
            ForegroundColorIndex = br.ReadUInt32();
            BackgroundColorIndex = br.ReadUInt32();
            HighlightColorIndex = br.ReadUInt32();
            Contrast = br.ReadSByte();
            Brightness = br.ReadSByte();
            AllColorsTransparentPercent = br.ReadByte();
            Reserved3 = br.ReadByte();
            UnknownFlag154 = br.ReadByte();
            Reserved4 = br.ReadByte();
            Reserved5 = br.ReadUInt16();
            if (ColorMode == RasterFrameColorMode.RGBMode || ColorMode == RasterFrameColorMode.RGBAMode)
            {
                TransparentColor = br.ReadUInt32();
            }
            else
            {
                UnknownTransparentByte = br.ReadByte();
                BGTransparentPercent = br.ReadByte();
                TransparentColorPaletteIndex = br.ReadByte();
                TransparentPercent = br.ReadByte();
            }
            RasterHeaderCache = br.ReadBytes(0x200);
            Reserved6 = br.ReadUInt32();
            GeoTiffUnitFlags = br.ReadUInt32();
            Reserved7 = br.ReadUInt32();
            WorldFileUnitFlags = br.ReadUInt32();
            Reserved8 = br.ReadUInt32();
            GeoTiffNumerator = br.ReadDouble();
            GeoTiffDenominator = br.ReadDouble();
            WorldFileNumerator = br.ReadDouble();
            WorldFileDenominator = br.ReadDouble();
            GeoTiffDefaultUnitFactor = br.ReadDouble();
            WorldFileDefaultUnitFactor = br.ReadDouble();
            Reserved9 = br.ReadBytes(0x60);
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            // Type 94 has no attribute record; names live in XAttributes 0-7.
            LogicalName = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_LogicalName);
            Description = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Description);
            FileName = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_FileName);
            FullFileName = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_FullReferencePath);
            return this;
        }

        private static void DumpNonZero(StreamWriter sw, string ident, byte[] bytes)
        {
            if (bytes == null)
                return;
            var parts = new List<string>();
            for (int i = 0; i < bytes.Length; i++)
            {
                if (bytes[i] != 0)
                    parts.Add($"{i:X3}=0x{bytes[i]:X2}");
            }
            sw.WriteLine(parts.Count == 0 ? $"{ident}(all zero)" : $"{ident}{string.Join(", ", parts)}");
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Dhdr >");
            Dhdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Flags=0x{Flags:X8} (IgnoreRotation={IgnoreRotationFlag}, ReadOnly={ReadOnlyFlag}, GeoPriority={GeoPriority}, WUAsGeoTiffDefaultUnits={WUAsGeoTiffDefaultUnitsFlag}, UseUnitDefinitionGeoKey={UseUnitDefinitionGeoKeyFlag})");
            sw.WriteLine($"{ident}Dummy1={Dummy1}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}Transformation >");
            Transformation.Dump(sw, level + 1);
            sw.WriteLine($"{ident}PageNumber={PageNumber}");
            sw.WriteLine($"{ident}ColorMode={(ushort)ColorMode} ({ColorMode})");
            sw.WriteLine($"{ident}Dummy3={Dummy3}");
            sw.WriteLine($"{ident}Dummy4={Dummy4}");
            sw.WriteLine($"{ident}Reserved2={Reserved2}");
            sw.WriteLine($"{ident}RasterDimensions >");
            RasterDimensions.Dump(sw, level + 1);
            sw.WriteLine($"{ident}ScanningResolution >");
            ScanningResolution.Dump(sw, level + 1);
            sw.WriteLine($"{ident}DisplayFlags=0x{DisplayFlags:X8} (DrawingPlane={DrawingPlane}, Transparent={TransparentFlag}, Clipping={ClippingFlag}, Printable={PrintableFlag}, Invert={InvertFlag})");
            for (int view = 0; view < 8; view++)
            {
                sw.WriteLine($"{ident}DisplayAtView{view + 1}={GetDisplayAtViewFlag(view)}");
            }
            sw.WriteLine($"{ident}RasterLayer={RasterLayer}");
            sw.WriteLine($"{ident}ViewGamma={ViewGamma}");
            sw.WriteLine($"{ident}PlotGamma={PlotGamma}");
            sw.WriteLine($"{ident}TintColorIndex={TintColorIndex}");
            sw.WriteLine($"{ident}ForegroundColorIndex={ForegroundColorIndex}");
            sw.WriteLine($"{ident}BackgroundColorIndex={BackgroundColorIndex}");
            sw.WriteLine($"{ident}HighlightColorIndex={HighlightColorIndex}");
            sw.WriteLine($"{ident}Contrast={Contrast} ({ContrastValue})");
            sw.WriteLine($"{ident}Brightness={Brightness} ({BrightnessValue})");
            sw.WriteLine($"{ident}AllColorsTransparentPercent={AllColorsTransparentPercent} ({AllColorsTransparentPercentValue})");
            sw.WriteLine($"{ident}UnknownFlag154={UnknownFlag154}");
            if (ColorMode == RasterFrameColorMode.RGBMode || ColorMode == RasterFrameColorMode.RGBAMode)
            {
                sw.WriteLine($"{ident}TransparentColor=0x{TransparentColor:X8}");
            }
            else
            {
                sw.WriteLine($"{ident}UnknownTransparentByte={UnknownTransparentByte}");
                sw.WriteLine($"{ident}BGTransparentPercent={BGTransparentPercent} ({BGTransparentPercentValue})");
                sw.WriteLine($"{ident}TransparentColorPaletteIndex={TransparentColorPaletteIndex}");
                sw.WriteLine($"{ident}TransparentPercent={TransparentPercent} ({TransparentPercentValue})");
            }
            sw.WriteLine($"{ident}RasterHeaderCache > ({RasterHeaderCache?.Length ?? 0} bytes; byte4=0x{CacheByte4:X2}, u32@0x1FC={CacheTailValue})");
            DumpNonZero(sw, ident + "  ", RasterHeaderCache);
            sw.WriteLine($"{ident}Reserved6={Reserved6}");
            sw.WriteLine($"{ident}GeoTiffDefaultUnit > (Base={GeoTiffUnitBase}, System={GeoTiffUnitSystem}, Numerator={GeoTiffNumerator}, Denominator={GeoTiffDenominator}, Factor={GeoTiffDefaultUnitFactor})");
            sw.WriteLine($"{ident}WorldFileDefaultUnit > (Base={WorldFileUnitBase}, System={WorldFileUnitSystem}, Numerator={WorldFileNumerator}, Denominator={WorldFileDenominator}, Factor={WorldFileDefaultUnitFactor})");
            sw.WriteLine($"{ident}Reserved9 > ({Reserved9?.Length ?? 0} bytes)");
            DumpNonZero(sw, ident + "  ", Reserved9);
            if (!string.IsNullOrEmpty(LogicalName))
                sw.WriteLine($"{ident}LogicalName={LogicalName}");
            if (!string.IsNullOrEmpty(Description))
                sw.WriteLine($"{ident}Description={Description}");
            if (!string.IsNullOrEmpty(FileName))
                sw.WriteLine($"{ident}FileName={FileName}");
            if (!string.IsNullOrEmpty(FullFileName))
                sw.WriteLine($"{ident}FullFileName={FullFileName}");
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

    public enum AcsType : int
    {
        AcsTypeNone = 0,
        Rectangular = 1,
        Cylindrical = 2,
        Spherical = 3
    };

    public struct AcsElm // 5, level 3
    {
        public Elm_hdr Ehdr;
        public RotMatrix RotMatrix;
        public DPoint3d Origin;
        public AcsType AcsElmType;
        public UInt32 Dummy2;
        public string Name;
        public Linkage[] Linkages;

        public AcsElm Read(BinaryReader br)
        {
            // read each field
            Ehdr = new Elm_hdr().Read(br);
            RotMatrix = new RotMatrix().Read(br);
            Origin = new DPoint3d().Read(br);
            AcsElmType = (AcsType)br.ReadUInt32();
            Dummy2 = br.ReadUInt32();
            Linkages = V8Linkages.V8GetLinkages(br, Ehdr);
            Name = V8Linkages.V8GetStringLinkage(Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Ehdr >");
            Ehdr.Dump(sw, level + 1);
            sw.WriteLine($"{ident}RotMatrix >");
            RotMatrix.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Origin >");
            Origin.Dump(sw, level + 1);
            sw.WriteLine($"{ident}AcsType={AcsElmType}");
            sw.WriteLine($"{ident}Dummy2={Dummy2}");
            sw.WriteLine($"{ident}Name={Name}");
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

    public class PatternParams
    {
        public RotMatrix Orientation;
        public DPoint3d Offset;
        public double Space1;
        public double Angle1;
        public double Space2;
        public double Angle2;
        public double Scale;
        public double Tolerance;
        public double AnnotationScale;
        public string CellName;
        public UInt64 CellId;
        public PatternParamsModifierFlags PatternParamsModifierFlags;
        public int MinLine;
        public int MaxLine;
        public UInt32 Color;
        public UInt32 Weight;
        public int Style;
        public PatternParamsHoleStyleType PatternParamsHoleStyleType;
        public int Gap_4b8;
        public DwgHatchDef DwgHatchDef;
        public DPoint3d Origin;

        public PatternParams()
        {
            Orientation = new RotMatrix();
            Orientation.Form3d = new T_Adouble[3, 3];
            Orientation.Form3d[0, 0] = 1;
            Orientation.Form3d[1, 1] = 1;
            Orientation.Form3d[2, 2] = 1;
            Offset = new DPoint3d();
            Space1 = 0.0;
            Angle1 = 0.0;
            Space2 = 0.0;
            Angle2 = 0.0;
            Scale = 1.0;
            AnnotationScale = 1.0;
            Tolerance = 0.0;
            CellName = string.Empty;
            CellId = 0;
            PatternParamsModifierFlags = PatternParamsModifierFlags.None;
            MinLine = -1;
            MaxLine = -1;
            Color = 0;
            Weight = 0;
            Style = 0;
            PatternParamsHoleStyleType = 0;
            DwgHatchDef.NDefLines = 0;
            DwgHatchDef.PixelSize = 0.0;
            DwgHatchDef.IslandStyle = 0;
        }

        public PatternParams Read(BinaryReader br)
        {
            // read each field
            //Orientation = new RotMatrix().Read(br);
            //Offset = new DPoint3d().Read(br);
            //Space1 = br.ReadDouble();
            //Angle1 = br.ReadDouble();
            //Space2 = br.ReadDouble();
            //Angle2 = br.ReadDouble();
            //Scale = br.ReadDouble();
            //Tolerance = br.ReadDouble();
            //AnnotationScale = br.ReadDouble();
            //CellName = string.Empty;
            //CellId = br.ReadUInt64();
            //PatternParamsModifierFlags = new PatternParamsModifierFlags().Read(br);
            //MinLine = br.ReadInt32();
            //MaxLine = br.ReadInt32();
            //Color = br.ReadUInt32();
            //Weight = br.ReadUInt32();
            //Style = br.ReadInt32();
            //PatternParamsHoleStyleType = new PatternParamsHoleStyleType().Read(br);
            //Gap_4b8 = new BYTE[4];
            //for (int i = 0; i < 4; i++)
            //{
            //    Gap_4b8[i] = new BYTE().Read(br);
            //}
            //DwgHatchDef = new DwgHatchDef().Read(br);
            //Origin = new DPoint3d().Read(br);
            return this;
        }

        public void Dump(StreamWriter sw, int level)
        {
            var ident = new String(' ', 2 * level);
            sw.WriteLine($"{ident}Orientation >");
            Orientation.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Offset >");
            Offset.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Space1={Space1}");
            sw.WriteLine($"{ident}Angle1={Angle1}");
            sw.WriteLine($"{ident}Space2={Space2}");
            sw.WriteLine($"{ident}Angle2={Angle2}");
            sw.WriteLine($"{ident}Scale={Scale}");
            sw.WriteLine($"{ident}Tolerance={Tolerance}");
            sw.WriteLine($"{ident}AnnotationScale={AnnotationScale}");
            sw.WriteLine($"{ident}CellName={CellName}");
            sw.WriteLine($"{ident}CellId={CellId}");
            sw.WriteLine($"{ident}PatternParamsModifierFlags={PatternParamsModifierFlags}");
            sw.WriteLine($"{ident}MinLine={MinLine}");
            sw.WriteLine($"{ident}MaxLine={MaxLine}");
            sw.WriteLine($"{ident}Color={Color}");
            sw.WriteLine($"{ident}Weight={Weight}");
            sw.WriteLine($"{ident}Style={Style}");
            sw.WriteLine($"{ident}PatternParamsHoleStyleType={PatternParamsHoleStyleType}");
            //for (int i = 0; i < 4; i++)
            //{
            //    sw.WriteLine($"{ident}Gap_4b8={Gap_4b8[i]}");
            //}
            sw.WriteLine($"{ident}DwgHatchDef >");
            DwgHatchDef.Dump(sw, level + 1);
            sw.WriteLine($"{ident}Origin >");
            Origin.Dump(sw, level + 1);
        }
    }

}
