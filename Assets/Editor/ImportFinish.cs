using UnityEditor;
class ImportFinish : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/"))return;
        if(!assetPath.EndsWith("Finish.png")&&!assetPath.EndsWith("Coat.jpg"))return;
        var t=(TextureImporter)assetImporter;
        t.sRGBTexture=assetPath.EndsWith("Coat.jpg");
        t.alphaIsTransparency=false;
        t.mipmapEnabled=true;
        t.textureCompression=TextureImporterCompression.CompressedHQ;
        t.isReadable=false;
    }
}
