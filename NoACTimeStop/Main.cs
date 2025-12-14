using BepInEx;
using BepInEx.Configuration;
using RoR2;
using RoR2.ContentManagement;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace NoACTimeStop
{
  [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
  public class Main : BaseUnityPlugin
  {
    public const string PluginGUID = PluginAuthor + "." + PluginName;
    public const string PluginAuthor = "Nuxlar";
    public const string PluginName = "NoACTimeStop";
    public const string PluginVersion = "1.0.0";

    internal static Main Instance { get; private set; }
    public static string PluginDirectory { get; private set; }

    public static ConfigEntry<bool> stopHauntTimer;
    public static ConfigEntry<bool> stopWebTimer;
    private static ConfigFile NTSConfig { get; set; }

    public void Awake()
    {
      Instance = this;

      Log.Init(Logger);

      NTSConfig = new ConfigFile(Paths.ConfigPath + "\\com.Nuxlar.NoACTimeStop.cfg", true);
      stopHauntTimer = NTSConfig.Bind<bool>("General", "Stop Solutional Haunt Timer", true, "stop Solus Wing's stage timer");
      stopWebTimer = NTSConfig.Bind<bool>("General", "Stop Solus Web Timer", true, "stop Solus Heart's stage timer");

      LoadAssets();
    }

    private static void LoadAssets()
    {
      AssetReferenceT<SceneDef> stage1Ref = new AssetReferenceT<SceneDef>(RoR2BepInExPack.GameAssetPaths.Version_1_39_0.RoR2_DLC3_solutionalhaunt.solutionalhaunt_asset);
      AssetAsyncReferenceManager<SceneDef>.LoadAsset(stage1Ref).Completed += (x) =>
      {
        SceneDef def = x.Result;
        if (stopHauntTimer.Value)
          def.sceneType = SceneType.Stage; // Intermission originally
      };
      AssetReferenceT<SceneDef> stage2Ref = new AssetReferenceT<SceneDef>(RoR2BepInExPack.GameAssetPaths.Version_1_39_0.RoR2_DLC3_solusweb.solusweb_asset);
      AssetAsyncReferenceManager<SceneDef>.LoadAsset(stage2Ref).Completed += (x) =>
      {
        SceneDef def = x.Result;
        if (stopWebTimer.Value)
          def.sceneType = SceneType.Stage; // Intermission originally
      };
    }
  }
}