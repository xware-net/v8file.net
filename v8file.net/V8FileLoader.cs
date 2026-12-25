using Ionic.Zlib;
using NLog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace v8file.net
{
    public class V8FileLoader
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private static readonly Dictionary<UInt64, List<XAttribute>> xattributes = new();
        private static readonly List<TagSetDefinition> tagSetDefinitions = new();
        private static readonly Dictionary<ulong, TagSetDefinition> tagSetDefinitionsByElementId = new();
        private static readonly HashSet<ulong> tagSetElementIds = new();
        private static readonly Dictionary<ulong, object> nonModelElements = new();

        public static Dictionary<ulong, List<XAttribute>> Xattributes => xattributes;

        /// <summary>
        /// Every type 39 (DGNSTORE_HDR) element whose store id is 'tSet', i.e. an
        /// actual MicroStation tag set, in the order the elements were parsed.
        /// Cleared by <see cref="ClearTagSetDefinitions"/> when a new file is loaded.
        /// </summary>
        public static List<TagSetDefinition> TagSetDefinitions => tagSetDefinitions;

        /// <summary>
        /// Looks up a registered tag set by the UniqueId of its type 39 element.
        /// This is the id stored in a tag element's TagSetDef dependency linkage
        /// and returned by the SDK as TagElementHandler.GetSetDefinitionID().
        /// </summary>
        public static bool TryGetTagSetDefinition(ulong elementId, out TagSetDefinition tagSet)
        {
            return tagSetDefinitionsByElementId.TryGetValue(elementId, out tagSet);
        }

        public static void ClearTagSetDefinitions()
        {
            tagSetDefinitions.Clear();
            tagSetDefinitionsByElementId.Clear();
            tagSetElementIds.Clear();
        }

        /// <summary>
        /// Every non-model element that could be parsed into a model object
        /// (tables, views, tag sets, ...), keyed by its element id. Non-model
        /// caches are parsed before the graphic and control caches; keeping these
        /// objects in memory lets graphic/control elements (and the tag resolver)
        /// look them up by id without re-reading the cache.
        /// </summary>
        public static IReadOnlyDictionary<ulong, object> NonModelElements => nonModelElements;

        public static void CacheNonModelElement(ulong elementId, object element)
        {
            if (element != null)
                nonModelElements[elementId] = element;
        }

        public static bool TryGetNonModelElement(ulong elementId, out object element)
        {
            return nonModelElements.TryGetValue(elementId, out element);
        }

        public static T GetNonModelElement<T>(ulong elementId) where T : class
        {
            return nonModelElements.TryGetValue(elementId, out var element) ? element as T : null;
        }

        public static void ClearNonModelElements()
        {
            nonModelElements.Clear();
        }

        /// <summary>
        /// Projects a parsed type 39 tag-set header into a <see cref="TagSetDefinition"/>
        /// and appends it to <see cref="TagSetDefinitions"/>. Other type 39 store
        /// flavors ('XMLf', 'dStr', 'MSet', ...) are not tag sets and are skipped.
        /// </summary>
        public static void AddTagSetDefinition(DgnStoreHdrElm elm)
        {
            if (elm == null || elm.TagsetId != DgnStoreHdrElm.TagsetIdTSet)
                return;

            // A type 39 element may be parsed more than once (collection pass and
            // dump pass); register each element exactly once by its unique id.
            if (!tagSetElementIds.Add(elm.Ehdr.UniqueId))
                return;

            tagSetDefinitions.Add(new TagSetDefinition
            {
                TagsetName = elm.TagsetName,
                TagsetReportName = elm.TagsetReportName,
                TagsetId = elm.TagsetId,
                TagOwnerId = elm.TagOwnerId,
                ElementId = elm.Ehdr.UniqueId,
                TagDefinitions = elm.TagDefinitions,
            });

            tagSetDefinitionsByElementId[elm.Ehdr.UniqueId] = tagSetDefinitions[tagSetDefinitions.Count - 1];
        }

        private static int FindNumCaches(string prefix)
        {
            int num = 0;
            foreach (var cache in V8FileOLEStorage.ValidCaches.Values)
            {
                if (string.Equals(cache.Path, prefix, StringComparison.OrdinalIgnoreCase))
                    num++;
            }

            return num;
        }

        private static IEnumerable<V8CacheInfo> FindCaches(string prefix)
        {
            foreach (var cache in V8FileOLEStorage.ValidCaches.Values)
            {
                if (string.Equals(cache.Path, prefix, StringComparison.OrdinalIgnoreCase))
                    yield return cache;
            }
        }

        public static void V8ParseAttributeCache(string fileName, string cacheType, int modelNum, int cacheNum, Cache cache)
        {
            if (cache.Bytes == null)
                return;

            string streamName = Path.GetFileNameWithoutExtension(fileName) + string.Format("_{0}_{1}.{2}", modelNum + 1, cacheNum, cacheType);
            using StreamWriter sw = new(streamName);
            MemoryStream ms = new(cache.Bytes);
            BinaryReader br = new(ms);
            long streamPosition = ms.Position;
            while (streamPosition < ms.Length)
            {
                // Need at least 24 bytes for element header: sign(4) + size(4) + dummy2(4) + dummy3(4) + elementId(8)
                if (ms.Length - streamPosition < 24)
                    break;

                Int32 sign = br.ReadInt32();
                if (sign != 0xa11b)
                    break;
                Int32 size = br.ReadInt32();
                Int32 dummy2 = br.ReadInt32();
                if (dummy2 != 0xaa)
                    break;
                Int32 dummy3 = br.ReadInt32();
                if (dummy3 != 0x00)
                    break;
                if (ms.Length - streamPosition < 8)
                    break;
                UInt64 elementId = br.ReadUInt64();

                if (!Xattributes.ContainsKey(elementId))
                {
                    Xattributes.Add(elementId, new List<XAttribute>());
                }

                if (sw != StreamWriter.Null)
                {
                    sw.Write($"ElementId={elementId} (0x{elementId:X16})");
                }
                if (ms.Length - streamPosition < 4)
                    break;
                Int32 numXAttributes = br.ReadInt32();
                if (sw != StreamWriter.Null)
                {
                    sw.WriteLine($" has {numXAttributes} XAttributes");
                    sw.Flush();
                }
                for (int i = 0; i < numXAttributes; i++)
                {
                    var xAttribute = ReadXAttribute(sw, br);
                    if ((xAttribute.XAttributeHandler == 0x570b0003) ||
                        (xAttribute.XAttributeHandler == 0x570b0004) ||
                        (xAttribute.XAttributeHandler == 0x570b0005))
                    {
                        if (sw != StreamWriter.Null)
                            sw.WriteLine($"\t xattribute {i}, handler={xAttribute.XAttributeHandler:X8}, size={xAttribute.Size} is {xAttribute.Data}");
                    }
                    else
                    {
                        if (sw != StreamWriter.Null)
                            sw.WriteLine($"\t xattribute {i}, handler={xAttribute.XAttributeHandler:X8}, size={xAttribute.Size}");
                    }

                    Xattributes[elementId].Add(xAttribute);
                    sw.WriteLine();
                    sw.WriteLine(Utils.HexDump(xAttribute.Bytes));
                    sw.WriteLine();
                    if ((xAttribute.XAttributeHandler == 0x570b0003) ||
                        (xAttribute.XAttributeHandler == 0x570b0004) ||
                        (xAttribute.XAttributeHandler == 0x570b0005) ||
                        (xAttribute.XAttributeHandler == 0x56df0005)
                        )
                    {
                        sw.WriteLine(xAttribute.Data);
                    }

                    sw.Flush();
                }

                if (ms.Length - streamPosition < 4)
                    break;
                Int64 dummy4 = br.ReadInt32();
                streamPosition = ms.Position;
            }
        }

        public static void V8ParseAttributeCache(StreamWriter sw, Cache cache)
        {
            if (cache.Bytes == null)
                return;

            MemoryStream ms = new(cache.Bytes);
            BinaryReader br = new(ms);
            long streamPosition = ms.Position;
            while (streamPosition < ms.Length)
            {
                // Need at least 24 bytes for element header: sign(4) + size(4) + dummy2(4) + dummy3(4) + elementId(8)
                if (ms.Length - streamPosition < 24)
                    break;

                Int32 sign = br.ReadInt32();
                if (sign != 0xa11b)
                    break;
                Int32 size = br.ReadInt32();
                Int32 dummy2 = br.ReadInt32();
                if (dummy2 != 0xaa)
                    break;
                Int32 dummy3 = br.ReadInt32();
                if (dummy3 != 0x00)
                    break;
                if (ms.Length - streamPosition < 8)
                    break;
                UInt64 elementId = br.ReadUInt64();

                if (!Xattributes.ContainsKey(elementId))
                {
                    Xattributes.Add(elementId, new List<XAttribute>());
                }

                if (sw != StreamWriter.Null)
                    sw.Write("ElementId={0} (0x{0:X16}", elementId, elementId);
                if (ms.Length - streamPosition < 4)
                    break;
                Int32 numXAttributes = br.ReadInt32();
                if (sw != StreamWriter.Null)
                    sw.WriteLine(" has {0} XAttributes", numXAttributes);
                for (int i = 0; i < numXAttributes; i++)
                {
                    var xAttribute = ReadXAttribute(sw, br);
                    if ((xAttribute.XAttributeHandler == 0x570b0003) ||
                        (xAttribute.XAttributeHandler == 0x570b0004) ||
                        (xAttribute.XAttributeHandler == 0x570b0005))
                    {
                        if (sw != StreamWriter.Null)
                            sw.WriteLine("\t xattribute {0}, handler={1:X8}, size={2} is {3}", i, xAttribute.XAttributeHandler, xAttribute.Size, xAttribute.Data);
                    }
                    else
                    {
                        if (sw != StreamWriter.Null)
                            sw.WriteLine("\t xattribute {0}, handler={1:X8}, size={2}", i, xAttribute.XAttributeHandler, xAttribute.Size);
                    }

                    Xattributes[elementId].Add(xAttribute);
                }

                if (ms.Length - streamPosition < 4)
                    break;
                Int64 dummy4 = br.ReadInt32();
                streamPosition = ms.Position;
            }
        }

        private static XAttribute ReadXAttribute(StreamWriter sw, BinaryReader br)
        {
            try
            {
                Int32 xAttributeHandler = br.ReadInt32(); // eg 570b0005
                Int32 attributeId = br.ReadInt32();
                UInt32 size = br.ReadUInt32();
                if ((size & 0x80000000) == 0x80000000)
                {
                    size &= 0x7fffffff;
                }
                Int32 dummy2 = br.ReadInt32();
                byte[] bytes = br.ReadBytes((int)size);

                if (bytes.Length >= 10 && ZlibHelper.IsValidZlibHeader(bytes[8], bytes[9]))
                {
                    return new XAttribute
                    {
                        XAttributeHandler = xAttributeHandler,
                        AttributeId = attributeId,
                        Size = size,
                        Bytes = bytes,
                        Dummy2 = dummy2,
                        Data = Decode(bytes)
                    };
                }
                else
                {
                    return new XAttribute
                    {
                        XAttributeHandler = xAttributeHandler,
                        AttributeId = attributeId,
                        Size = size,
                        Bytes = bytes,
                        Dummy2 = dummy2,
                        Data = Encoding.Unicode.GetString(bytes, 0, bytes.Length).Replace("\x00", "")
                    };
                }
            }
            catch
            {
                return new XAttribute
                {
                    XAttributeHandler = 0,
                    AttributeId = 0,
                    Size = 0,
                    Bytes = Array.Empty<byte>(),
                    Dummy2 = 0,
                    Data = "<read-failed>"
                };
            }
        }

        private static string Decode(byte[] bytes)
        {
            for (int i = 0; i < bytes.Length - 1; i++)
            {
                if (ZlibHelper.IsValidZlibHeader(bytes[i], bytes[i + 1]))
                {
                    byte[] compressed = new byte[bytes.Length - i];
                    Array.Copy(bytes, i, compressed, 0, bytes.Length - i);
                    byte[] decompressed = ZlibStream.UncompressBuffer(compressed);
                    return Encoding.UTF8.GetString(decompressed, 0, decompressed.Length);
                }
            }

            return "???";
        }

        public static void V8LoadModels(ref DgnFileObj dgnFileObj)
        {
            int maxModelNum = -1;
            string mn, pattern;

            pattern = "Dgn-Md@#??????@Dgn~Mh";
            string[] fileNames = Directory.GetFiles(".", pattern);
            int currModelNum;
            foreach (var fileName in fileNames)
            {
                mn = fileName.Substring(10, 6);
                currModelNum = V8Htol(mn);
                if (currModelNum > maxModelNum)
                {
                    maxModelNum = currModelNum;
                }
            }

            dgnFileObj.NumModels = maxModelNum + 1;
            Array.Resize(ref dgnFileObj.Models, dgnFileObj.NumModels);
            Array.Resize(ref dgnFileObj.Caches, dgnFileObj.NumModels);
            foreach (var fileName in fileNames)
            {
                mn = fileName.Substring(10, 6);
                currModelNum = V8Htol(mn);
                V8LoadModel(dgnFileObj, fileName, currModelNum);
            }
        }

        private static int V8Htol(string str)
        {
            int nn = 0;

            for (int i = 0; i < str.Length; i++)
            {
                nn *= 16;
                if ((str[i] >= '0') && (str[i] <= '9'))
                    nn += str[i] - '0';
                if ((str[i] >= 'a') && (str[i] <= 'f'))
                    nn += (str[i] - 'a' + 10);
                if ((str[i] >= 'A') && (str[i] <= 'F'))
                    nn += (str[i] - 'A' + 10);
            }

            return nn;
        }

        private static void V8LoadModel(DgnFileObj dgnFileObj, string fileName, int modelNum)
        {
            dgnFileObj.Caches[modelNum].DgnFileObj = dgnFileObj;
            dgnFileObj.Caches[modelNum].ModelCache.Size = (int)(new FileInfo(fileName).Length);
            var cacheBytes = File.ReadAllBytes(fileName);
            if (cacheBytes.Length >= 2 && ZlibHelper.IsValidZlibHeader(cacheBytes[0], cacheBytes[1]))
            {
                try { cacheBytes = Ionic.Zlib.ZlibStream.UncompressBuffer(cacheBytes); }
                catch { /* keep raw if decompression fails */ }
            }
            dgnFileObj.Caches[modelNum].ModelCache.Size = cacheBytes.Length;
            dgnFileObj.Caches[modelNum].ModelCache.Bytes = cacheBytes;

            dgnFileObj.Caches[modelNum].ModelName =
                V8GetModelNameFromModelCache(modelNum, dgnFileObj.Caches[modelNum].ModelCache);
            V8LoadControlCaches(ref dgnFileObj.Caches[modelNum], modelNum);
            V8LoadGraphicCaches(ref dgnFileObj.Caches[modelNum], modelNum);
            V8LoadControlAttributesCaches(ref dgnFileObj.Caches[modelNum], modelNum);
            V8LoadGraphicAttributesCaches(ref dgnFileObj.Caches[modelNum], modelNum);
            dgnFileObj.Caches[modelNum].Valid = true;
            dgnFileObj.Caches[modelNum].ModelNum = modelNum;
        }

        private static void V8LoadGraphicAttributesCaches(ref DgnCache dgnCache, int modelNum)
        {
            string prefix = $"Dgn-Md@#{modelNum:X6}@Dgn_GA@";
            dgnCache.NumGraphicAttributesCaches = FindNumCaches(prefix);
            Array.Resize(ref dgnCache.GraphicAttributesCaches, dgnCache.NumGraphicAttributesCaches);

            int num = 1;
            foreach (var cache in FindCaches(prefix))
            {
                V8LoadGraphicAttributeCache(ref dgnCache, cache.FullName, num);
                num++;
            }
        }

        private static void V8LoadGraphicAttributeCache(ref DgnCache dgnCache, string fileName, int cacheNum)
        {
            var rawBytes = File.ReadAllBytes(fileName);
            byte[] cacheBytes = rawBytes;
            // Attribute cache streams have a 16-byte header followed by zlib-compressed
            if (rawBytes.Length >= 0x12 && ZlibHelper.IsValidZlibHeader(rawBytes[0x10], rawBytes[0x11]))
            {
                try
                {
                    var zlibData = new byte[rawBytes.Length - 0x10];
                    Array.Copy(rawBytes, 0x10, zlibData, 0, zlibData.Length);
                    cacheBytes = Ionic.Zlib.ZlibStream.UncompressBuffer(zlibData);
                }
                catch { cacheBytes = rawBytes; }
            }
            else if (rawBytes.Length >= 2 && ZlibHelper.IsValidZlibHeader(rawBytes[0], rawBytes[1]))
            {
                try { cacheBytes = Ionic.Zlib.ZlibStream.UncompressBuffer(rawBytes); }
                catch { cacheBytes = rawBytes; }
            }
            dgnCache.GraphicAttributesCaches[cacheNum - 1].Size = cacheBytes.Length;
            dgnCache.GraphicAttributesCaches[cacheNum - 1].Bytes = cacheBytes;
        }

        private static void V8LoadControlAttributesCaches(ref DgnCache dgnCache, int modelNum)
        {
            string prefix = $"Dgn-Md@#{modelNum:X6}@Dgn_CA@";
            dgnCache.NumControlAttributesCaches = FindNumCaches(prefix);
            Array.Resize(ref dgnCache.ControlAttributesCaches, dgnCache.NumControlAttributesCaches);

            int num = 1;
            foreach (var cache in FindCaches(prefix))
            {
                V8LoadControlAttributeCache(ref dgnCache, cache.FullName, num);
                num++;
            }
        }

        private static void V8LoadControlAttributeCache(ref DgnCache dgnCache, string fileName, int cacheNum)
        {
            var rawBytes = File.ReadAllBytes(fileName);
            byte[] cacheBytes = rawBytes;
            // Attribute cache streams have a 16-byte header followed by zlib-compressed
            if (rawBytes.Length >= 0x12 && ZlibHelper.IsValidZlibHeader(rawBytes[0x10], rawBytes[0x11]))
            {
                try
                {
                    var zlibData = new byte[rawBytes.Length - 0x10];
                    Array.Copy(rawBytes, 0x10, zlibData, 0, zlibData.Length);
                    cacheBytes = Ionic.Zlib.ZlibStream.UncompressBuffer(zlibData);
                }
                catch { cacheBytes = rawBytes; }
            }
            else if (rawBytes.Length >= 2 && ZlibHelper.IsValidZlibHeader(rawBytes[0], rawBytes[1]))
            {
                try { cacheBytes = Ionic.Zlib.ZlibStream.UncompressBuffer(rawBytes); }
                catch { cacheBytes = rawBytes; }
            }
            dgnCache.ControlAttributesCaches[cacheNum - 1].Size = cacheBytes.Length;
            dgnCache.ControlAttributesCaches[cacheNum - 1].Bytes = cacheBytes;
        }

        private static void V8LoadGraphicCaches(ref DgnCache dgnCache, int modelNum)
        {
            string prefix = $"Dgn-Md@#{modelNum:X6}@Dgn_G@";
            dgnCache.NumGraphicCaches = FindNumCaches(prefix);
            Array.Resize(ref dgnCache.GraphicCaches, dgnCache.NumGraphicCaches);

            int num = 1;
            foreach (var cache in FindCaches(prefix))
            {
                V8LoadGraphicCache(ref dgnCache, cache.FullName, num);
                num++;
            }
        }

        private static void V8LoadGraphicCache(ref DgnCache dgnCache, string fileName, int cacheNum)
        {
            var rawBytes = File.ReadAllBytes(fileName);
            byte[] cacheBytes = rawBytes;
            // Graphic cache streams have a 16-byte header followed by zlib-compressed
            if (rawBytes.Length >= 0x12 && ZlibHelper.IsValidZlibHeader(rawBytes[0x10], rawBytes[0x11]))
            {
                try
                {
                    var zlibData = new byte[rawBytes.Length - 0x10];
                    Array.Copy(rawBytes, 0x10, zlibData, 0, zlibData.Length);
                    cacheBytes = Ionic.Zlib.ZlibStream.UncompressBuffer(zlibData);
                }
                catch { cacheBytes = rawBytes; }
            }
            else if (rawBytes.Length >= 2 && ZlibHelper.IsValidZlibHeader(rawBytes[0], rawBytes[1]))
            {
                try { cacheBytes = Ionic.Zlib.ZlibStream.UncompressBuffer(rawBytes); }
                catch { cacheBytes = rawBytes; }
            }
            dgnCache.GraphicCaches[cacheNum - 1].Size = cacheBytes.Length;
            dgnCache.GraphicCaches[cacheNum - 1].Bytes = cacheBytes;
        }

        private static void V8LoadControlCaches(ref DgnCache dgnCache, int modelNum)
        {
            string prefix = $"Dgn-Md@#{modelNum:X6}@Dgn_C@";
            dgnCache.NumControlCaches = FindNumCaches(prefix);
            Array.Resize(ref dgnCache.ControlCaches, dgnCache.NumControlCaches);

            int num = 1;
            foreach (var cache in FindCaches(prefix))
            {
                V8LoadControlCache(ref dgnCache, cache.FullName, num);
                num++;
            }
        }

        private static void V8LoadControlCache(ref DgnCache dgnCache, string fileName, int cacheNum)
        {
            dgnCache.ControlCaches[cacheNum - 1].Size = (int)(new FileInfo(fileName).Length);
            dgnCache.ControlCaches[cacheNum - 1].Bytes = File.ReadAllBytes(fileName);
        }

        private static string V8GetModelNameFromModelCache(int modelNum, Cache modelCache)
        {
            try
            {
                using MemoryStream ms = new(modelCache.Bytes);
                using BinaryReader br = new(ms);
                if (ms.Length < 0x1004 + 32)
                    return string.Empty;
                ms.Seek(0x1004, SeekOrigin.Begin);
                var modelHeaderElm = new ModelHeaderElm().Read(br);
                string modelName = V8Linkages.V8GetStringLinkage(modelHeaderElm.Linkages, LinkageKeyValuesString.STRING_LINKAGE_KEY_Name);
                return modelName;
            }
            catch
            {
                return string.Empty;
            }
        }

        public static void V8LoadNonModels(ref DgnFileObj dgnFileObj)
        {
            V8LoadNonModelCaches(ref dgnFileObj);
            V8LoadNonModelAttributesCaches(ref dgnFileObj);
        }

        private static void V8LoadNonModelAttributesCaches(ref DgnFileObj dgnFileObj)
        {
            string prefix = "Dgn_NmA@";
            dgnFileObj.NumNonModelAttributesCaches = FindNumCaches(prefix);
            Array.Resize(ref dgnFileObj.NonModelAttributesCaches, dgnFileObj.NumNonModelAttributesCaches);

            int num = 1;
            foreach (var cache in FindCaches(prefix))
            {
                V8LoadNonModelAttributesCache(ref dgnFileObj, cache.FullName, num);
                num++;
            }
        }

        private static void V8LoadNonModelAttributesCache(ref DgnFileObj dgnFileObj, string fileName, int cacheNum)
        {
            dgnFileObj.NonModelAttributesCaches[cacheNum - 1].Size = (int)(new FileInfo(fileName).Length);
            dgnFileObj.NonModelAttributesCaches[cacheNum - 1].Bytes = File.ReadAllBytes(fileName);
        }

        private static void V8LoadNonModelCaches(ref DgnFileObj dgnFileObj)
        {
            string prefix = "Dgn_Nm@";
            dgnFileObj.NumNonModelCaches = FindNumCaches(prefix);
            Array.Resize(ref dgnFileObj.NonModelCaches, dgnFileObj.NumNonModelCaches);

            int num = 1;
            foreach (var cache in FindCaches(prefix))
            {
                V8LoadNonModelCache(ref dgnFileObj, cache.FullName, num);
                num++;
            }
        }

        private static void V8LoadNonModelCache(ref DgnFileObj dgnFileObj, string fileName, int cacheNum)
        {
            dgnFileObj.NonModelCaches[cacheNum - 1].Size = (int)(new FileInfo(fileName).Length);
            dgnFileObj.NonModelCaches[cacheNum - 1].Bytes = File.ReadAllBytes(fileName);
        }

    }
}

// dotnet 'C:\temp\v8file.net\DumpV8File.net\bin\Debug\net8.0-windows\DumpV8File.net.dll' -f 'N:\drive n\harry\dgns\last\121-E-17985_7.dgn' -o 'C:\Users\mirce\AppData\Local\Temp\opencode\v8probe\out' -d 'dump1.out'