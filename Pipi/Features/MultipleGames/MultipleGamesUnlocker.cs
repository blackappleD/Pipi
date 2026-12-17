// Ported from the Daily Routines "AutoAllowMultipleGames" module (author: Fragile), licensed under the GNU AGPL v3.
// The upstream DailyRoutines.ModulesPublic repository is no longer public; this port follows the published module.
// Modified for Pipi by blackappleD, 2026-12-18: standalone static class instead of a Daily Routines module;
// handles as nint; counts closed handles for the settings window; logs failures instead of throwing.
// SPDX-License-Identifier: AGPL-3.0-only

using System.Runtime.InteropServices;
using System.Text;

namespace Pipi.Features.MultipleGames;

/// <summary>
/// 游戏启动时会占用命名互斥体 <c>6AA83AB5-…_ffxiv_game00</c> / <c>_ffxiv_game01</c>，两个都被占用时新客户端拒绝启动，
/// 所以默认最多同时开两个。关闭本进程持有的这些互斥体句柄后，本客户端就不再占名额。
/// </summary>
internal static unsafe class MultipleGamesUnlocker
{
    private const string MutexNamePrefix = "6AA83AB5-BAC4-4a36-9F66-A309770760CB_ffxiv_game0";
    private const int ProcessHandleInformationClass = 51;
    private const int ObjectNameInformationClass = 1;
    private const int ObjectTypeInformationClass = 2;
    private const int StatusInfoLengthMismatch = unchecked((int)0xC0000004);
    private static readonly nint CurrentProcess = -1;

    /// <summary>本次插件加载以来关闭的互斥体句柄总数。</summary>
    public static int ClosedCount { get; private set; }

    /// <summary>是否执行过（无论是否找到互斥体）。</summary>
    public static bool HasRun { get; private set; }

    public static string? LastError { get; private set; }

    /// <summary>关闭本进程持有的多开限制互斥体，返回本次关闭的数量。</summary>
    public static int Unlock()
    {
        var closed = 0;
        try
        {
            foreach (var handle in EnumHandles())
            {
                // 先查类型：只有 Mutant 才查名字，避免对同步管道等句柄查名字时卡住。
                if (QueryObjectString(handle, ObjectTypeInformationClass) != "Mutant")
                    continue;
                if (!QueryObjectString(handle, ObjectNameInformationClass).Contains(MutexNamePrefix, StringComparison.Ordinal))
                    continue;
                if (CloseHandle(handle))
                    closed++;
            }

            LastError = null;
            Plugin.Log.Information($"[MultipleGames] 已关闭 {closed} 个多开限制互斥体句柄");
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            Plugin.Log.Error(ex, "[MultipleGames] 解除多开限制失败");
        }

        HasRun = true;
        ClosedCount += closed;
        return closed;
    }

    private static List<nint> EnumHandles()
    {
        var handles = new List<nint>();
        var size = 0x8000u;
        while (true)
        {
            var buffer = new byte[size];
            fixed (byte* ptr = buffer)
            {
                uint needed = 0;
                var status = NtQueryInformationProcess(CurrentProcess, ProcessHandleInformationClass, ptr, size, &needed);
                if (status == StatusInfoLengthMismatch)
                {
                    // 两次调用之间句柄数可能增长，多留一点余量。
                    size = Math.Max(needed, size) + 0x1000;
                    continue;
                }

                if (status < 0)
                    throw new InvalidOperationException($"NtQueryInformationProcess 失败：0x{status:X8}");

                var snapshot = (ProcessHandleSnapshotInformation*)ptr;
                var entries = (ProcessHandleTableEntryInfo*)(snapshot + 1);
                for (ulong i = 0; i < snapshot->NumberOfHandles; i++)
                    handles.Add(entries[i].HandleValue);
            }

            return handles;
        }
    }

    /// <summary>
    /// 读取对象名或类型名。OBJECT_NAME_INFORMATION 和 OBJECT_TYPE_INFORMATION 都以 UNICODE_STRING 开头。
    /// </summary>
    private static string QueryObjectString(nint handle, int infoClass)
    {
        const uint size = 1024;
        var buffer = stackalloc byte[(int)size];
        uint needed = 0;
        if (NtQueryObject(handle, infoClass, buffer, size, &needed) < 0)
            return string.Empty;

        var str = (UnicodeString*)buffer;
        return str->Buffer == null ? string.Empty : Encoding.Unicode.GetString(str->Buffer, str->Length);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessHandleSnapshotInformation
    {
        public ulong NumberOfHandles;
        public ulong Reserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessHandleTableEntryInfo
    {
        public nint HandleValue;
        public ulong HandleCount;
        public ulong PointerCount;
        public uint GrantedAccess;
        public uint ObjectTypeIndex;
        public uint HandleAttributes;
        public uint Reserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct UnicodeString
    {
        public ushort Length;
        public ushort MaximumLength;
        public byte* Buffer;
    }

    [DllImport("ntdll.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int NtQueryInformationProcess(
        nint processHandle, int processInformationClass, void* processInformation, uint processInformationLength, uint* returnLength);

    [DllImport("ntdll.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int NtQueryObject(
        nint handle, int objectInformationClass, void* objectInformation, uint objectInformationLength, uint* returnLength);

    [DllImport("kernel32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseHandle(nint handle);
}
