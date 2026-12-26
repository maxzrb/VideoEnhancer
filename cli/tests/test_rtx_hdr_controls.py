import os
import re
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[2]
PLUGIN = ROOT / "VideoEnhancerPlugin"
CLI = ROOT / "cli"


def read_plugin_panel_sources():
    paths = [PLUGIN / "PluginPanel.vb"]
    paths.extend(sorted((PLUGIN / "Pages").glob("PluginPanel.*Page.vb")))
    return "\n".join(path.read_text(encoding="utf-8-sig") for path in paths)


class RtxHdrAndQueueCompatibilityTests(unittest.TestCase):
    def test_hdr_config_defaults_and_clamp_contract(self):
        config = (PLUGIN / "PluginConfig.vb").read_text(encoding="utf-8-sig")
        self.assertRegex(config, r"Property RtxHdrFastMode As Boolean = False")
        expected = {
            "RtxHdrContrast": "100",
            "RtxHdrSaturation": "100",
            "RtxHdrMiddleGray": "50",
            "RtxHdrMaxLuminance": "650",
        }
        for name, default in expected.items():
            self.assertRegex(config, rf"Property {name} As Integer = {default}")
        self.assertIn("ClampRtxHdrContrast", config)
        self.assertIn("ClampRtxHdrSaturation", config)
        self.assertIn("ClampRtxHdrMiddleGray", config)
        self.assertIn("ClampRtxHdrMaxLuminance", config)

    def test_hdr_ui_uses_editable_integer_numeric_controls_and_layout(self):
        panel = read_plugin_panel_sources()
        self.assertEqual(4, panel.count("New RtxHdrNumericUpDown()"))
        self.assertIn("Inherits ModernNumericUpDown", panel)
        self.assertIn("Protected Overrides Sub OnMouseWheel", panel)
        self.assertIn("Case Keys.Up, Keys.Down, Keys.PageUp, Keys.PageDown", panel)
        self.assertIn("Protected Overrides Sub OnSizeChanged", panel)
        self.assertIn("ResetViewportDuringLayout", panel)
        self.assertGreaterEqual(panel.count("ConfigureRtxHdrNumeric("), 4)
        self.assertIn("control.DecimalPlaces = 0", panel)
        self.assertIn("control.Editable = True", panel)
        self.assertIn("control.Size = New Size(320, UiControlHeight)", panel)
        self.assertIn("control.ButtonAreaWidth = 1", panel)
        self.assertIn("control.DividerSize = 0", panel)
        self.assertIn("control.Padding = New Padding(10, 0, 10, 0)", panel)
        self.assertIn("_config.Enabled AndAlso _config.RtxHdrEnabled", panel)
        self.assertIn("Private ReadOnly _switchRtxHdrFastMode As New LakeUI.BooleanSwitch()", panel)
        self.assertIn("trailingSwitch:=_switchRtxHdrFastMode", panel)
        self.assertIn("trailingLabel:=_lblRtxHdrFastMode", panel)
        self.assertIn("_lblRtxHdrFastMode.InfoIconPosition = HtmlColorLabel.InfoIconPositionEnum.End", panel)
        self.assertIn("_lblRtxHdrFastMode.ToolTipText =", panel)
        self.assertIn("输出编码器为 HEVC NVENC 或 AV1 NVENC", panel)
        self.assertIn("自动回退当前通用帧管道", panel)
        self.assertIn("_switchRtxHdrFastMode.Enabled = hdrParametersEnabled", panel)
        self.assertIn("_numRtxHdrContrast, Nothing", panel)
        self.assertIn("_numRtxHdrMaxLuminance, Nothing", panel)
        self.assertIn("AddWorkbenchStack(_pageHdr,", panel)
        self.assertIn("contrastRow,", panel)
        self.assertIn("saturationRow,", panel)
        self.assertIn("middleGrayRow,", panel)
        self.assertIn("maxLuminanceRow)", panel)

    def test_cli_validates_all_hdr_ranges_and_serializes_json_fields(self):
        program = (CLI / "Program.cs").read_text(encoding="utf-8-sig") + (
            CLI / "CliArgumentParser.cs"
        ).read_text(encoding="utf-8-sig")
        client = (CLI / "RtxVideoBackendClient.cs").read_text(encoding="utf-8-sig")
        ranges = {
            "rtxHdrContrast": "0 or > 200",
            "rtxHdrSaturation": "0 or > 200",
            "rtxHdrMiddleGray": "10 or > 100",
            "rtxHdrMaxLuminance": "400 or > 2000",
        }
        for variable, bound in ranges.items():
            self.assertIn(f"{variable} is < {bound}", program)
        for option in (
            "--rtx-hdr-fast-mode",
            "--rtx-hdr-contrast",
            "--rtx-hdr-saturation",
            "--rtx-hdr-middle-gray",
            "--rtx-hdr-max-luminance",
        ):
            self.assertIn(option, program)
        for field in ("contrast", "saturation", "middleGray", "maxLuminance"):
            self.assertRegex(client, rf'WriteNumber\("{field}", hdr')

    def test_fast_mode_is_opt_in_and_falls_back_when_plan_does_not_qualify(self):
        program = (CLI / "Program.cs").read_text(encoding="utf-8-sig")
        builder = (PLUGIN / "QueueCommandBuilder.vb").read_text(encoding="utf-8-sig")
        option_spec = (CLI / "FfmpegOptionSpec.cs").read_text(encoding="utf-8-sig")
        self.assertIn("rtxHdrFastMode &&", program)
        self.assertIn("快速模式条件不满足，已自动回退", program)
        self.assertIn("FfmpegOptionSpec.TryParse", program)
        self.assertIn('"-b:v:0", "b", "v", "0"', (CLI / "tests/ModelMetadata/Program.cs").read_text(encoding="utf-8-sig"))
        self.assertIn("InlineValue", option_spec)
        self.assertIn("directNvencEncoderOptions", (CLI / "RtxVideoBackendClient.cs").read_text(encoding="utf-8-sig"))
        self.assertIn('"b_ref_mode"', program)
        self.assertIn('"qmin"', program)
        self.assertIn("快速模式严格按预设执行", program)
        self.assertIn("关闭“NVENC 快速模式”", program)
        self.assertIn('"color_primaries"', program)
        self.assertIn('If rtxHdrFastMode Then sb.Append(" -rtx-hdr-fast-mode")', builder)

    def test_rtx_hdr_keeps_cuda_pixel_format_conversion_on_gpu(self):
        program = (CLI / "Program.cs").read_text(encoding="utf-8-sig")
        self.assertIn("NormalizeRtxHostEncoder(customEncoder)", program)
        self.assertIn('"scale_cuda=format=p010le"', program)
        self.assertIn('filters.Insert(scaleIndex, "hwupload_cuda")', program)
        self.assertIn('tokens[i + 1] = string.Join(",", filters)', program)
        self.assertNotIn("tokens.RemoveAt(i + 1)", program)

    def test_queue_access_does_not_bind_old_list_getter(self):
        sources = [
            path.read_text(encoding="utf-8-sig")
            for path in PLUGIN.rglob("*.vb")
            if "bin" not in path.parts and "obj" not in path.parts
        ]
        joined = "\n".join(sources)
        self.assertNotIn("编码队列_v6.队列", joined)
        adapter = (PLUGIN / "HostQueueAccess.vb").read_text(encoding="utf-8-sig")
        self.assertIn('"获取队列快照"', adapter)
        self.assertIn('"根据ID获取任务"', adapter)
        self.assertIn('GetProperty("队列"', adapter)

    def test_update_download_prefers_modelscope_and_keeps_github_manifest_priority(self):
        updater = (PLUGIN / "PluginUpdater.vb").read_text(encoding="utf-8-sig")
        manifest = updater.split(
            "Public Shared Async Function FetchLatestManifestAsync", 1
        )[1].split("Private Shared Async Function FetchGithubManifestAsync", 1)[0]
        self.assertLess(
            manifest.index("Return Await FetchGithubManifestAsync"),
            manifest.index("Return Await FetchModelScopeManifestAsync"),
        )
        download = updater.split(
            "Public Shared Async Function DownloadPackageAsync", 1
        )[1].split("Public Shared Sub StartUpdate", 1)[0]
        self.assertLess(
            download.index("DownloadToFileAsync(BuildResolveUrl(manifest.Package.Path)"),
            download.index("DownloadToFileAsync(githubUrl"),
        )
        self.assertIn("更新包优先走 ModelScope", download)

    def test_update_uses_runtime_and_portable_installer_requires_host(self):
        updater = (PLUGIN / "PluginUpdater.vb").read_text(encoding="utf-8-sig")
        installer = (CLI / "InstallerManager.cs").read_text(
            encoding="utf-8-sig"
        )
        program = (CLI / "Program.cs").read_text(encoding="utf-8-sig")
        self.assertIn("Return remoteVersion > installedVersion", updater)
        self.assertIn('startInfo.ArgumentList.Add("--apply-update")', updater)
        self.assertIn('SelfUpdateManager.Apply(args)', program)
        self.assertNotIn("VideoEnhancerInstaller.exe", updater)
        self.assertIn("HostInstallation.IsHostRoot(root)", installer)
        bundle = (ROOT / "installer/Bundle/Bundle.wxs").read_text(encoding="utf-8")
        theme = (ROOT / "installer/Bundle/VideoEnhancerTheme.xml").read_text(encoding="utf-8")
        self.assertIn('<ExePackage Id="PortablePlugin"', bundle)
        self.assertNotIn("--show-errors", bundle)
        self.assertNotIn("<MsiPackage", bundle)
        self.assertIn('VisibleCondition="InstallFolder"', theme)
        self.assertIn('Name="InstallUnavailableButton"', theme)

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供便携 CLI 和真实动漫片段")
    def test_rve_stop_finalizes_mp4_and_preserves_existing_movie(self):
        import hashlib
        import mmap
        import subprocess
        import tempfile
        import time
        import uuid

        root = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"]).resolve()
        runtime = root / "runtime"
        ffmpeg = runtime / "bin/ffmpeg/ffmpeg.exe"
        probe = ffmpeg.with_name("ffprobe.exe")
        with tempfile.TemporaryDirectory(dir=root) as folder:
            source = Path(folder) / "动漫循环.mp4"
            subprocess.run([ffmpeg, "-v", "error", "-stream_loop", "7", "-i", root / "inputs/sample3.mp4",
                            "-vf", "scale=640:384", "-frames:v", "112", "-c:v", "libx264",
                            "-preset", "ultrafast", "-an", source], timeout=60, check=True)
            target = Path(folder) / "保留已完成部分.mp4"
            neighbor = Path(str(target) + ".videoenhancer-stop-ok")
            neighbor.write_bytes(b"sidecar")
            for exists in (False, True):
                with self.subTest(existing=exists):
                    if exists:
                        target.write_bytes(b"original")
                    token = "ve_test_stop_" + uuid.uuid4().hex
                    marker = runtime / ".work" / (hashlib.sha256(token.encode()).hexdigest().upper()
                                                  + ".videoenhancer-stop-ok")
                    settings = f'-c:v libx264 -pix_fmt yuv420p10le -preset ultrafast -tune zerolatency -an "{target}" -y'
                    args = [runtime / "videoenhancer.exe", "-i", source, "-backend", "ncnn", "-no-upscale",
                            "-interp-model", "RIFE/rife-v4.6", "-interp-backend", "ncnn", "-interp-factor", "2",
                            "-stop-shm", token, "--ffmpeg-path", ffmpeg, "--ffprobe-path", probe,
                            "-ffmpeg-settings", settings]
                    log = Path(folder) / "stop.log"
                    try:
                        with mmap.mmap(-1, 1, tagname=token) as signal, log.open("wb") as stream:
                            proc = subprocess.Popen(args, stdout=stream, stderr=subprocess.STDOUT)
                            try:
                                deadline = time.monotonic() + 120
                                while proc.poll() is None and time.monotonic() < deadline:
                                    text = log.read_text("utf-8", errors="replace")
                                    if any(int(x) >= 4 for x in re.findall(r"Current Frame:\s*(\d+)", text)):
                                        signal[0] = 1
                                        break
                                    time.sleep(0.05)
                                code = proc.wait(timeout=15)
                            finally:
                                if proc.poll() is None:
                                    proc.kill()
                                    proc.wait()
                        self.assertEqual(code, 130, log.read_text("utf-8", errors="replace")[-700:])
                        self.assertEqual(neighbor.read_bytes(), b"sidecar")
                        if exists:
                            self.assertEqual(target.read_bytes(), b"original")
                            self.assertFalse(marker.exists())
                        else:
                            count = subprocess.check_output([probe, "-v", "error", "-select_streams", "V:0",
                                "-count_frames", "-show_entries", "stream=nb_read_frames", "-of", "csv=p=0", target])
                            self.assertTrue(0 < int(count) < 223, count)
                            self.assertEqual(marker.read_text("utf-8"), "complete")
                    finally:
                        marker.unlink(missing_ok=True)

    def test_stop_graceful_then_force_contract(self):
        stop = (PLUGIN / "StopControl.vb").read_text(encoding="utf-8-sig")
        cli = (CLI / "Program.cs").read_text(encoding="utf-8-sig")
        self.assertIn("GracefulStopTimeoutSeconds As Double = 12.0", stop)
        self.assertIn('"停止任务"', stop)
        self.assertIn("task.手动停止 = True", stop)
        self.assertIn("OutputMarkerSuffix", stop)
        self.assertIn("CleanupInvalidStoppedOutput", stop)
        self.assertIn("WaitForExit(8000)", cli)
        self.assertIn("WriteGracefulStopMarker", cli)
        self.assertIn("finalOutputCompleted = true", cli)

    def test_rtx_host_encoder_failure_cancels_stalled_sidecar(self):
        program = (CLI / "Program.cs").read_text(encoding="utf-8-sig")
        client = (CLI / "RtxVideoBackendClient.cs").read_text(encoding="utf-8-sig")
        self.assertIn("HostEncoderFailed", program)
        self.assertIn("3FUI FFmpeg 编码失败（宿主进程提前退出）", program)
        self.assertIn("Func<bool>? hostEncoderFailed", client)
        self.assertIn("3FUI FFmpeg 宿主进程提前退出", client)


if __name__ == "__main__":
    unittest.main()
