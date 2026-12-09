using System;
using System.Reflection;
using System.Threading;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]
[assembly: AssemblyTitle("Leave Containers Open")]
[assembly: AssemblyCompany("SakurabaMio")]

namespace LeaveContainersOpen
{
    [BepInPlugin(Id, "Leave Containers Open", "1.1.0")]
    [BepInProcess("EscapeFromTarkov.exe")]
    public sealed class Plugin : BaseUnityPlugin
    {
        internal const string Id = "com.mio.spt.leavecontainersopen";

        internal static ConfigEntry<string> Language;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<bool> RestorePoseAfterLooting;
        internal static ConfigEntry<bool> ExcludeAirdrops;

        private static ManualLogSource _logger;

        private Harmony _harmony;
        private int _languageDirty;
        private string _lastLanguage;

        private void Awake()
        {
            _logger = Logger;
            Configure();

            _harmony = new Harmony(Id);
            try
            {
                Patches.Install(_harmony);
                Config.SettingChanged += OnSettingChanged;
                Logger.LogInfo("Leave Containers Open loaded.");
            }
            catch (Exception ex)
            {
                _harmony.UnpatchSelf();
                _harmony = null;
                Logger.LogError("Failed to install patches: " + ex);
            }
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
                "Prevent lootable containers from automatically closing when exiting the loot inventory screen. You can still close them manually via the Close interaction.",
                null,
                90,
                "常规", "General", "Основные",
                "启用容器保持打开", "Enable Leave Containers Open", "Оставлять контейнеры открытыми",
                "搜刮容器并关闭背包界面后，阻止原版自动关闭容器，使其保持打开状态（仍可通过交互菜单的“关闭”按钮手动关上）。",
                "Prevent lootable containers from automatically closing when exiting the loot inventory screen. You can still close them manually via the Close interaction.",
                "Не закрывать контейнеры с лутом автоматически при выходе из экрана инвентаря. Вы по-прежнему можете закрыть их вручную через меню взаимодействия «Закрыть».");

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
                "Keep vanilla auto-close behavior for airdrop crates instead of leaving them open. Helps prevent interaction issues with airdrops in co-op or without SearchOpenContainers.",
                null,
                70,
                "常规", "General", "Основные",
                "排除空投箱", "Exclude Airdrop Crates", "Исключить аирдропы",
                "不对空投箱阻止自动关闭，使其保持原版搜完自动关闭的行为。可避免联机或未安装 SearchOpenContainers 时空投无法再次交互的问题。",
                "Keep vanilla auto-close behavior for airdrop crates instead of leaving them open. Helps prevent interaction issues with airdrops in co-op or without SearchOpenContainers.",
                "Сохранить стандартное автозакрытие для аирдропов вместо того, чтобы оставлять их открытыми. Помогает избежать проблем со взаимодействием в коопе или без SearchOpenContainers.");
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

        private void Update()
        {
            Patches.TickStuckRecovery();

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

        private void OnDestroy()
        {
            Config.SettingChanged -= OnSettingChanged;
            Patches.ResetState();

            if (_harmony != null)
            {
                _harmony.UnpatchSelf();
                _harmony = null;
            }

            Localization.Clear();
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
