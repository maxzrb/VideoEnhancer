# SPDX-License-Identifier: AGPL-3.0-only
"""RVE 的补帧工厂。按已读取的网络结构区分 GIMM-F 和通用 RIFE。"""

from .InterpolateArchs.DetectInterpolateArch import ArchDetect


class InterpolateFactory:
    @staticmethod
    def build_interpolation_method(interpolate_model_path, backend, drba=False):
        detector = ArchDetect(interpolate_model_path)
        # 旧版 RIFE46 没有必需键，FlowFormer 也能通过它的排除列表。
        if "memory_decoder.flow_token_encoder.0.weight" in detector.key_shape_pair:
            from .InterpolateGimmVideo import InterpolateGimmVideo
            return InterpolateGimmVideo

        architecture = detector.getArchBase()
        if architecture == "gimm":
            from .InterpolateGimmVideo import InterpolateGimmVideo
            return InterpolateGimmVideo
        if architecture == "rife":
            from .InterpolateRIFE import InterpolateRifeTorch, InterpolateRIFEDRBA
            return InterpolateRIFEDRBA if drba else InterpolateRifeTorch
        if architecture == "gmfss":
            from .InterpolateGMFSS import InterpolateGMFSSTorch
            return InterpolateGMFSSTorch
        if architecture == "ifrnet":
            from .InterpolateIFRNET import InterpolateIFRNetTorch
            return InterpolateIFRNetTorch
        raise ValueError(f"无法识别补帧模型结构：{architecture}")
