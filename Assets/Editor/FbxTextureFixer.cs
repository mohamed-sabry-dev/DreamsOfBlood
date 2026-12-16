#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DreamsOfBlood.EditorTools
{
    [InitializeOnLoad]
    public static class FbxTextureFixer
    {
        private const string FbxTextureDir = "Assets/Textures/FBX";

        static FbxTextureFixer()
        {
            EditorApplication.delayCall += () =>
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode && !Directory.Exists(FbxTextureDir))
                {
                    FixAllFbxTextures();
                }
            };
        }

        [MenuItem("Tools/DreamsOfBlood/Fix FBX Textures & Materials")]
        public static void FixAllFbxTextures()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.isPlaying = false;
                EditorApplication.delayCall += FixAllFbxTextures;
                return;
            }

            if (!Directory.Exists(FbxTextureDir))
            {
                Directory.CreateDirectory(FbxTextureDir);
            }

            string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Models" });
            int fixedModels = 0;

            for (int i = 0; i < modelGuids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(modelGuids[i]);
                if (!path.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase)) continue;

                ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null) continue;

                importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
                importer.materialLocation = ModelImporterMaterialLocation.External;
                importer.materialSearch = ModelImporterMaterialSearch.Everywhere;
                importer.ExtractTextures(FbxTextureDir);
                importer.SaveAndReimport();
                fixedModels++;
            }

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            int upgradedMats = 0;
            if (urpLit != null)
            {
                string[] matGuids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Models", "Assets/Textures" });
                for (int i = 0; i < matGuids.Length; i++)
                {
                    string matPath = AssetDatabase.GUIDToAssetPath(matGuids[i]);
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                    if (mat == null || mat.shader == urpLit) continue;

                    Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                    Color baseCol = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
                    mat.shader = urpLit;
                    if (mainTex != null) mat.SetTexture("_BaseMap", mainTex);
                    mat.SetColor("_BaseColor", baseCol);
                    EditorUtility.SetDirty(mat);
                    upgradedMats++;
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[FbxTextureFixer] Processed {fixedModels} FBX models, extracted textures to {FbxTextureDir}, upgraded {upgradedMats} materials to URP Lit.");
        }
    }
}
#endif
