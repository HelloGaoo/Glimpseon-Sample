// Glimpseon
// Copyright (C) 2026 HelloGaoo
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

// 示例插件
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Layout;
using Glimpseon.Core;

namespace PluginSample;

public class SamplePlugin : GlimpseonPlugin
{
    private TextBlock? _statusText;

    public override void OnLoad()
    {
        Context.LogInfo("已加载");

        var config = Context.ReadConfig();
        var greet = config["greeting"]?.GetValue<string>() ?? "Hello Plugin";
        config["greeting"] = greet;
        Context.WriteConfig(config);

        Context.RegisterComponent(new ComponentDefinition
        {
            Id = "sample_hello",
            DisplayName = "示例组件",
            Category = "Tools",
            Icon = "Puzzle",
            DefaultWidthPx = 400,
            DefaultHeightPx = 200,
        }, _ =>
        {
            _statusText = new TextBlock
            {
                Text = greet,
                FontSize = 20,
                FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
            };
            return _statusText;
        });

        Context.RegisterScheduleProvider("示例课表", () =>
        {
            var now = Context.GetNow();
            // IsCurrent 须自行计算
            return
            [
                new ScheduleRow("自习", "", now.ToString("HH:mm"), now.AddMinutes(40).ToString("HH:mm"), 1, true, false, ""),
            ];
        });

        Context.SubscribeTimeTick(now =>
        {
            if (_statusText is { } text)
            {
                var course = Context.GetCurrentCourse();
                text.Text = course is null
                    ? $"{greet}\n当前无课 {now:HH:mm:ss}"
                    : $"{greet}\n当前: {course.Subject} {course.StartTime}-{course.EndTime}";
            }
        });

        Context.SubscribeClassStateChanged(state =>
        {
            var text = state.Phase switch
            {
                PluginClassPhase.Class => $"上课了: {state.Current?.Subject}",
                PluginClassPhase.Break => $"课间 {state.BreakRemainingSeconds / 60 + 1} 分钟后上 {state.Next?.Subject ?? "自习"}",
                _ => state.Next is null ? "已放学" : $"未上课 下一节 {state.Next.Subject} {state.Next.StartTime}",
            };
            Context.LogInfo($"时段变化: {text}");
            Context.ShowNotification(text);
        });

        Context.SubscribeAppClosing(() => Context.LogInfo("应用即将退出 保存状态"));

        Context.PushAnnouncement("示例插件已加载");
    }

    public override void OnUnload()
    {
        Context.LogInfo("已卸载");
    }
}
