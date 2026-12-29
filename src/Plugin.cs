using System;
using System.Threading;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;

namespace LeaveContainersOpen
{
    [BepInPlugin(Id, "Leave Containers Open", "2.1.0")]
    [BepInDependency("com.sptushonka.core")]
    [BepInDependency(OrbitId, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInProcess("EscapeFromTarkov.exe")]
    public sealed class Plugin : BasePlugin
    {
        internal const string Id = "com.mio.spt.leavecontainersopen";
        private const string OrbitId = "com.chazut.orbit";

        internal static ConfigEntry<string> Language;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<bool> KeepBotContainersOpen;
        internal static ConfigEntry<bool> RestorePoseAfterLooting;
        internal static ConfigEntry<bool> ExcludeAirdrops;

        private static ManualLogSource _logger;
        private static int _languageDirty;
        private static string _lastLanguage;

        private ContainerOpenPatch _containerOpenPatch;
        private ContainerMenuPatch _containerMenuPatch;
        private BotLootPatch _botLootPatch;
        private OrbitLootPatch _orbitLootPatch;
        private RuntimeBehaviour _runtimeBehaviour;

        public override void Load()
        {
            _logger = Log;
            Configure();

            _containerOpenPatch = new ContainerOpenPatch();
            _containerMenuPatch = new ContainerMenuPatch();

            try
            {
                _containerOpenPatch.Enable();
                _containerMenuPatch.Enable();
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to enable patches: " + ex);
            }

            try
            {
                _botLootPatch = new BotLootPatch();
                _botLootPatch.Enable();
            }
            catch (Exception ex)
            {
                LogWarning("Could not patch BotLootOpener.Interact: " + ex);
            }

            if (IL2CPPChainloader.Instance.Plugins.TryGetValue(OrbitId, out PluginInfo orbit) && orbit.Instance != null)
            {
                try
                {
                    _orbitLootPatch = new OrbitLootPatch(orbit.Instance.GetType().Assembly);
                    _orbitLootPatch.Enable();
                }
                catch (Exception ex)
                {
                    LogWarning("Could not patch ORBIT container closing: " + ex);
                }
            }

            ModulePatch.Summarise("Leave Containers Open");
            Config.SettingChanged += OnSettingChanged;
            _runtimeBehaviour = AddComponent<RuntimeBehaviour>();
            _logger.LogInfo("Leave Containers Open 2.1.0 loaded.");
        }

        public override bool Unload()
        {
            Config.SettingChanged -= OnSettingChanged;
            ContainerMenuPatch.ResetState();

            if (_runtimeBehaviour != null)
            {
                UnityEngine.Object.Destroy(_runtimeBehaviour);
                _runtimeBehaviour = null;
            }

            foreach (ModulePatch patch in new ModulePatch[] { _orbitLootPatch, _botLootPatch, _containerMenuPatch, _containerOpenPatch })
            {
                try
                {
                    patch?.Disable();
                }
                catch (Exception ex)
                {
                    LogWarning("Error disabling patch during unload: " + ex.Message);
                }
            }

            Localization.Clear();
            return base.Unload();
        }

        private void Configure()
        {
            Localization.Clear();

            Language = BindSetting(
                "General",
                "Language",
                Localization.LangEn,
                "Switch F12 configuration menu language (English / 中文 / Русский).",
                new AcceptableValueList<string>(Localization.LangEn, Localization.LangZh, Localization.LangRu),
                100,
                "常规", "General", "Основные",
                "语言 / Language", "Language / 语言 / Язык", "Язык / Language",
                "切换 F12 配置菜单的语言（English / 中文 / Русский）。",
                "Switch F12 configuration menu language (English / 中文 / Русский).",
                "Переключить язык меню настроек F12 (English / 中文 / Русский).");

            _lastLanguage = Language.Value;
            Localization.ApplyAll();

            Enabled = BindSetting(
                "General",
                "Enabled",
                true,
                "Keep lootable containers open after exiting the loot inventory screen, and allow directly searching already-open containers without closing them first.",
                null,
                90,
                "常规", "General", "Основные",
                "启用容器保持打开", "Enable Leave Containers Open", "Оставлять контейнеры открытыми",
                "搜刮容器并关闭背包界面后保持打开状态，并允许直接搜索已打开的容器（无需先手动关闭；仍可通过交互菜单的“关闭”按钮手动关上）。",
                "Keep lootable containers open after exiting the loot inventory screen, and allow directly searching already-open containers without closing them first. Manual Close still works.",
                "Оставлять контейнеры открытыми после выхода из экрана инвентаря и разрешить повторный обыск уже открытых контейнеров без закрытия. Ручное закрытие по-прежнему работает.");

            KeepBotContainersOpen = BindSetting(
                "General",
                "KeepBotContainersOpen",
                true,
                "Keep containers open after bots loot them. Applies to AI Scavs and PMCs, including ORBIT bots.",
                null,
                85,
                "常规", "General", "Основные",
                "人机搜刮后保持容器打开", "Keep Containers Open After Bot Looting", "Оставлять контейнеры открытыми после ботов",
                "AI Scav 和 AI PMC 搜刮后会留下打开的容器。支持 ORBIT，遵循排除空投箱设置。",
                "AI Scavs and PMCs leave containers open after looting. Supports ORBIT and respects Exclude Airdrop Crates.",
                "Дикие и ЧВК под управлением ИИ оставляют контейнеры открытыми после обыска. Поддерживает ORBIT и учитывает настройку исключения аирдропов.");

            RestorePoseAfterLooting = BindSetting(
                "General",
                "RestorePoseAfterLooting",
                true,
                "Restore your pre-interaction stance height after exiting the loot screen when looting low containers (matches vanilla behavior). Disable to remain crouched after looting.",
                null,
                80,
                "常规", "General", "Основные",
                "搜刮结束后恢复姿态", "Restore Pose After Looting", "Восстанавливать стойку после лута",
                "搜刮较低容器（如旅行包、地埋箱）时角色会自动蹲下；关闭背包界面后自动恢复开箱前的站/蹲姿态高度（与原版行为一致）。取消勾选则在搜刮结束后保持蹲姿。",
                "Restore your pre-interaction stance height after exiting the loot screen when looting low containers (matches vanilla behavior). Disable to remain crouched after looting.",
                "Восстанавливать исходную высоту стойки после закрытия экрана лута, если персонаж присел для обыска низкого контейнера (как в оригинальной игре). Отключите, чтобы оставаться в приседе.");

            ExcludeAirdrops = BindSetting(
                "General",
                "ExcludeAirdrops",
                true,
                "Leave airdrop crates completely vanilla (auto-close after looting and do not inject Search on open airdrops).",
                null,
                70,
                "常规", "General", "Основные",
                "排除空投箱", "Exclude Airdrop Crates", "Исключить аирдропы",
                "不对空投箱进行干预（保持原版搜完自动关闭，也不对已打开的空投注入“搜索”按钮），避免联机或空投交互异常。",
                "Leave airdrop crates completely vanilla (auto-close after looting and do not inject Search on open airdrops). Helps prevent interaction issues with airdrops.",
                "Оставить аирдропы полностью стандартными (автозакрытие после лута и без добавления кнопки «Обыскать» для открытых аирдропов). Помогает избежать проблем со взаимодействием.");
        }

        private ConfigEntry<T> BindSetting<T>(
            string section,
            string key,
            T defaultValue,
            string baseDescription,
            AcceptableValueBase acceptableValues,
            int order,
            string categoryZh, string categoryEn, string categoryRu,
            string nameZh, string nameEn, string nameRu,
            string descZh, string descEn, string descRu)
        {
            ConfigurationManagerAttributes attr = Localization.Register(
                order,
                categoryZh, categoryEn, categoryRu,
                nameZh, nameEn, nameRu,
                descZh, descEn, descRu);

            ConfigEntry<T> entry = Config.Bind(
                section,
                key,
                defaultValue,
                new ConfigDescription(baseDescription, acceptableValues, attr));

            Localization.BindEntry(entry, attr);
            return entry;
        }

        private void OnSettingChanged(object sender, SettingChangedEventArgs e)
        {
            if (e != null && e.ChangedSetting == Language)
            {
                Interlocked.Exchange(ref _languageDirty, 1);
            }
        }

        internal static void ProcessPendingLanguageRefresh()
        {
            if (Interlocked.Exchange(ref _languageDirty, 0) == 0)
                return;

            string currentLang = Language != null ? Language.Value : Localization.LangEn;
            if (!string.Equals(currentLang, _lastLanguage, StringComparison.Ordinal))
            {
                _lastLanguage = currentLang;
                Localization.ApplyAll();
                Localization.RefreshConfigurationManager();
            }
        }

        internal static void LogInfo(string msg)
        {
            if (_logger != null) _logger.LogInfo(msg);
        }

        internal static void LogWarning(string msg)
        {
            if (_logger != null) _logger.LogWarning(msg);
        }

        internal static void LogError(string msg)
        {
            if (_logger != null) _logger.LogError(msg);
        }
    }
}
