using System;
using System.Runtime.InteropServices;
using Assimp.Unmanaged;
using NUnit.Framework;

namespace Assimp.Test
{
    // Generated from an MSVC layout dump of the assimp master 3c9628a9 headers. Each case is a struct AssimpNet marshals, its native size, and the native offset of every field it maps. A struct that drifts from the native layout reads every element after the first from the wrong address, or hands assimp a block it overruns.
    [TestFixture]
    public class StructLayoutTestFixture
    {
        private static readonly object[] s_layouts =
        {
            new object[] { typeof(AiAnimMesh), 1200, new (string, int)[] { ("Name", 0), ("Vertices", 1032), ("Normals", 1040), ("Tangents", 1048), ("BiTangents", 1056), ("Colors", 1064), ("TextureCoords", 1128), ("NumVertices", 1192), ("Weight", 1196) } }, // aiAnimMesh
            new object[] { typeof(AiAnimation), 1104, new (string, int)[] { ("Name", 0), ("Duration", 1032), ("TicksPerSecond", 1040), ("NumChannels", 1048), ("Channels", 1056), ("NumMeshChannels", 1064), ("MeshChannels", 1072), ("NumMeshMorphChannels", 1080), ("MeshMorphChannels", 1088), ("Metadata", 1096) } }, // aiAnimation
            new object[] { typeof(AiBone), 1120, new (string, int)[] { ("Name", 0), ("NumWeights", 1028), ("Armature", 1032), ("Node", 1040), ("Weights", 1048), ("OffsetMatrix", 1056) } }, // aiBone
            new object[] { typeof(AiCamera), 1084, new (string, int)[] { ("Name", 0), ("Position", 1028), ("Up", 1040), ("LookAt", 1052), ("HorizontalFOV", 1064), ("ClipPlaneNear", 1068), ("ClipPlaneFar", 1072), ("Aspect", 1076), ("OrthographicWidth", 1080) } }, // aiCamera
            new object[] { typeof(AiExportDataBlob), 1056, new (string, int)[] { ("Size", 0), ("Data", 8), ("Name", 16), ("NextBlob", 1048) } }, // aiExportDataBlob
            new object[] { typeof(AiExportFormatDesc), 24, new (string, int)[] { ("FormatId", 0), ("Description", 8), ("FileExtension", 16) } }, // aiExportFormatDesc
            new object[] { typeof(AiFace), 16, new (string, int)[] { ("NumIndices", 0), ("Indices", 8) } }, // aiFace
            new object[] { typeof(AiFile), 56, new (string, int)[] { ("ReadProc", 0), ("WriteProc", 8), ("TellProc", 16), ("FileSizeProc", 24), ("SeekProc", 32), ("FlushProc", 40), ("UserData", 48) } }, // aiFile
            new object[] { typeof(AiFileIO), 24, new (string, int)[] { ("OpenProc", 0), ("CloseProc", 8), ("UserData", 16) } }, // aiFileIO
            new object[] { typeof(AiImporterDesc), 64, new (string, int)[] { ("Name", 0), ("Author", 8), ("Maintainer", 16), ("Comments", 24), ("Flags", 32), ("MinMajor", 36), ("MinMinor", 40), ("MaxMajor", 44), ("MaxMinor", 48), ("FileExtensions", 56) } }, // aiImporterDesc
            new object[] { typeof(AiLight), 1132, new (string, int)[] { ("Name", 0), ("Type", 1028), ("Position", 1032), ("Direction", 1044), ("Up", 1056), ("AttenuationConstant", 1068), ("AttenuationLinear", 1072), ("AttenuationQuadratic", 1076), ("ColorDiffuse", 1080), ("ColorSpecular", 1092), ("ColorAmbient", 1104), ("AngleInnerCone", 1116), ("AngleOuterCone", 1120), ("AreaSize", 1124) } }, // aiLight
            new object[] { typeof(AiLogStream), 16, new (string, int)[] { ("Callback", 0), ("UserData", 8) } }, // aiLogStream
            new object[] { typeof(AiMaterial), 16, new (string, int)[] { ("Properties", 0), ("NumProperties", 8), ("NumAllocated", 12) } }, // aiMaterial
            new object[] { typeof(AiMaterialProperty), 1056, new (string, int)[] { ("Key", 0), ("Semantic", 1028), ("Index", 1032), ("DataLength", 1036), ("Type", 1040), ("Data", 1048) } }, // aiMaterialProperty
            new object[] { typeof(AiMemoryInfo), 32, new (string, int)[] { ("Textures", 0), ("Materials", 4), ("Meshes", 8), ("Nodes", 12), ("Animations", 16), ("Cameras", 20), ("Lights", 24), ("Total", 28) } }, // aiMemoryInfo
            new object[] { typeof(AiMesh), 1360, new (string, int)[] { ("PrimitiveTypes", 0), ("NumVertices", 4), ("NumFaces", 8), ("Vertices", 16), ("Normals", 24), ("Tangents", 32), ("BiTangents", 40), ("Colors", 48), ("TextureCoords", 112), ("NumUVComponents", 176), ("Faces", 208), ("NumBones", 216), ("Bones", 224), ("MaterialIndex", 232), ("Name", 236), ("NumAnimMeshes", 1264), ("AnimMeshes", 1272), ("MorphMethod", 1280), ("AABB", 1284), ("TextureCoordsNames", 1312), ("GaussianDC", 1320), ("GaussianRest", 1328), ("GaussianScal", 1336), ("GaussianRot", 1344), ("GaussianOpacity", 1352) } }, // aiMesh
            new object[] { typeof(AiMeshAnim), 1040, new (string, int)[] { ("Name", 0), ("NumKeys", 1028), ("Keys", 1032) } }, // aiMeshAnim
            new object[] { typeof(AiMeshMorphAnim), 1040, new (string, int)[] { ("Name", 0), ("NumKeys", 1028), ("Keys", 1032) } }, // aiMeshMorphAnim
            new object[] { typeof(AiMeshMorphKey), 32, new (string, int)[] { ("Time", 0), ("Values", 8), ("Weights", 16), ("NumValuesAndWeights", 24) } }, // aiMeshMorphKey
            new object[] { typeof(AiMetadata), 24, new (string, int)[] { ("NumProperties", 0), ("keys", 8), ("Values", 16) } }, // aiMetadata
            new object[] { typeof(AiMetadataEntry), 16, new (string, int)[] { ("DataType", 0), ("Data", 8) } }, // aiMetadataEntry
            new object[] { typeof(AiNode), 1144, new (string, int)[] { ("Name", 0), ("Transformation", 1028), ("Parent", 1096), ("NumChildren", 1104), ("Children", 1112), ("NumMeshes", 1120), ("Meshes", 1128), ("MetaData", 1136) } }, // aiNode
            new object[] { typeof(AiNodeAnim), 1080, new (string, int)[] { ("NodeName", 0), ("NumPositionKeys", 1028), ("PositionKeys", 1032), ("NumRotationKeys", 1040), ("RotationKeys", 1048), ("NumScalingKeys", 1056), ("ScalingKeys", 1064), ("Prestate", 1072), ("PostState", 1076) } }, // aiNodeAnim
            new object[] { typeof(AiScene), 1168, new (string, int)[] { ("Flags", 0), ("RootNode", 8), ("NumMeshes", 16), ("Meshes", 24), ("NumMaterials", 32), ("Materials", 40), ("NumAnimations", 48), ("Animations", 56), ("NumTextures", 64), ("Textures", 72), ("NumLights", 80), ("Lights", 88), ("NumCameras", 96), ("Cameras", 104), ("Metadata", 112), ("Name", 120), ("NumSkeletons", 1148), ("Skeletons", 1152), ("Private", 1160) } }, // aiScene
            new object[] { typeof(AiString), 1028, new (string, int)[] { ("Length", 0), ("Data", 4) } }, // aiString
            new object[] { typeof(AiTexture), 1064, new (string, int)[] { ("Width", 0), ("Height", 4), ("FormatHint", 8), ("Data", 24), ("Filename", 32) } }, // aiTexture
            new object[] { typeof(BoundingBox), 24, new (string, int)[] { ("Min", 0), ("Max", 12) } }, // aiAABB
            new object[] { typeof(Color3D), 12, new (string, int)[] { ("R", 0), ("G", 4), ("B", 8) } }, // aiColor3D
            new object[] { typeof(Color4D), 16, new (string, int)[] { ("R", 0), ("G", 4), ("B", 8), ("A", 12) } }, // aiColor4t<float>
            new object[] { typeof(Matrix4x4), 64, new (string, int)[] { ("A1", 0), ("A2", 4), ("A3", 8), ("A4", 12), ("B1", 16), ("B2", 20), ("B3", 24), ("B4", 28), ("C1", 32), ("C2", 36), ("C3", 40), ("C4", 44), ("D1", 48), ("D2", 52), ("D3", 56), ("D4", 60) } }, // aiMatrix4x4t<float>
            new object[] { typeof(MeshKey), 16, new (string, int)[] { ("Time", 0), ("Value", 8) } }, // aiMeshKey
            new object[] { typeof(Plane), 16, new (string, int)[] { ("A", 0), ("B", 4), ("C", 8), ("D", 12) } }, // aiPlane
            new object[] { typeof(Quaternion), 16, new (string, int)[] { ("W", 0), ("X", 4), ("Y", 8), ("Z", 12) } }, // aiQuaterniont<float>
            new object[] { typeof(QuaternionKey), 32, new (string, int)[] { ("Time", 0), ("Value", 8), ("Interpolation", 24) } }, // aiQuatKey
            new object[] { typeof(Ray), 24, new (string, int)[] { ("Position", 0), ("Direction", 12) } }, // aiRay
            new object[] { typeof(Texel), 4, new (string, int)[] { ("B", 0), ("G", 1), ("R", 2), ("A", 3) } }, // aiTexel
            new object[] { typeof(UVTransform), 20, new (string, int)[] { ("Translation", 0), ("Scaling", 8), ("Rotation", 16) } }, // aiUVTransform
            new object[] { typeof(Vector2D), 8, new (string, int)[] { ("X", 0), ("Y", 4) } }, // aiVector2t<float>
            new object[] { typeof(Vector3D), 12, new (string, int)[] { ("X", 0), ("Y", 4), ("Z", 8) } }, // aiVector3t<float>
            new object[] { typeof(VectorKey), 24, new (string, int)[] { ("Time", 0), ("Value", 8), ("Interpolation", 20) } }, // aiVectorKey
            new object[] { typeof(VertexWeight), 8, new (string, int)[] { ("VertexID", 0), ("Weight", 4) } }, // aiVertexWeight
        };

        [TestCaseSource(nameof(s_layouts))]
        public void TestStructMatchesNativeLayout(Type managedType, int nativeSize, (string Field, int Offset)[] nativeOffsets)
        {
            foreach((string field, int offset) in nativeOffsets)
                Assert.AreEqual(offset, Marshal.OffsetOf(managedType, field).ToInt32(), $"{managedType.Name}.{field}");

            Assert.AreEqual(nativeSize, Marshal.SizeOf(managedType), $"size of {managedType.Name}");
        }
    }
}
