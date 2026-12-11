from multiprocessing import shared_memory
import sys
import time
import numpy as np

if __name__ != "__main__":
    from .utils.Util import log, padFrame, subprocess_popen_without_terminal
else:
    def log(message):
        print(message)




def convertTime(remaining_time):
    """
    Converts seconds to hours, minutes and seconds
    """
    hours = remaining_time // 3600
    remaining_time -= 3600 * hours
    minutes = remaining_time // 60
    remaining_time -= minutes * 60
    seconds = remaining_time
    if minutes < 10:
        minutes = str(f"0{minutes}")
    if seconds < 10:
        seconds = str(f"0{seconds}")
    return hours, minutes, seconds


class PauseManager:
    def __init__(self, paused_shared_memory_id):
        self.isPaused = False
        self.prevState = None
        self.paused_shared_memory_id = paused_shared_memory_id
        if self.paused_shared_memory_id is not None:
            try:
                self.pausedSharedMemory = shared_memory.SharedMemory(
                    name=self.paused_shared_memory_id
                )
            except FileNotFoundError:
                log(f"FileNotFoundError! Creating new paused shared memory: {self.paused_shared_memory_id}")
                self.pausedSharedMemory = shared_memory.SharedMemory(
                    name=self.paused_shared_memory_id, create=True, size=1
                )
    def pause_manager(self):
        if self.paused_shared_memory_id is not None:
            return self.pausedSharedMemory.buf[0] == 1

class InformationWriteOut:
    def __init__(
        self,
        sharedMemoryID,  # image memory id
        sharedMemoryChunkSize,  # size of the image memory
        paused_shared_memory_id,
        outputWidth,
        outputHeight,
        croppedOutputWidth,
        croppedOutputHeight,
        totalOutputFrames,
        border_detect: bool = False,
        hdr_mode: bool = False,
    ):
        self.startTime = time.monotonic()
        self.sharedMemoryID = sharedMemoryID
        self.paused_shared_memory_id = paused_shared_memory_id
        self.width = outputWidth
        self.height = outputHeight
        self.croppedOutputWidth = croppedOutputWidth
        self.croppedOututHeight = croppedOutputHeight
        self.totalOutputFrames = totalOutputFrames
        self.border_detect = border_detect
        self.previewFrame = None
        self.last_length = 0
        self.framesRendered = 0
        self.hdr_mode = hdr_mode
        self.sharedMemoryChunkSize = sharedMemoryChunkSize

        if self.sharedMemoryID is not None:
            while True:
                try:
                    self.shm = shared_memory.SharedMemory(
                        name=self.sharedMemoryID
                    )
                    break
                except FileNotFoundError:
                    log(f"Waiting for shared memory to be created: {self.sharedMemoryID}")
                    time.sleep(0.5)
            
        self.pausedManager = PauseManager(paused_shared_memory_id)
        self.isPaused = False
        self.stop = False

    def realTimePrint(self, data):
        data = str(data)
        # Clear the last line
        sys.stdout.write("\r" + " " * self.last_length)
        sys.stdout.flush()

        # Write the new line
        sys.stdout.write("\r" + data)
        sys.stdout.flush()

        # Update the length of the last printed line
        self.last_length = len(data)

    def get_is_paused(self):
        return self.isPaused

    def calculateETA(self, framesRendered):
        """
        Calculates ETA

        Gets the time for every frame rendered by taking the
        elapsed time / completed iterations (files)
        remaining time = remaining iterations (files) * time per iteration

        """

        # Estimate the remaining time
        elapsed_time = time.monotonic() - self.startTime
        time_per_iteration = elapsed_time / framesRendered
        remaining_iterations = self.totalOutputFrames - framesRendered
        remaining_time = remaining_iterations * time_per_iteration
        remaining_time = int(remaining_time)
        # convert to hours, minutes, and seconds
        hours, minutes, seconds = convertTime(remaining_time)
        return f"{hours}:{minutes}:{seconds}"

    def setPreviewFrame(self, frame):
        # 编码帧不可变；只为已连接的预览保留最新一帧，在显示线程按刷新频率转换。
        if self.sharedMemoryID is not None:
            self.previewFrame = frame

    def setFramesRendered(self, framesRendered: int):
        self.framesRendered = framesRendered

    def stopWriting(self):
        self.stop = True

    def writeOutInformation(self):
        """
        fcs = framechunksize
        """
        # Create a shared memory block
        if self.sharedMemoryID is not None:
            log(f"Shared memory name: {self.shm.name}")
        i = 0
        pause_started = None
        while not self.stop:
            # 首帧和预览都可能尚未到达，暂停信号必须独立采样。
            self.isPaused = bool(self.pausedManager.pause_manager())
            now = time.monotonic()
            if self.isPaused:
                if pause_started is None:
                    pause_started = now
            elif pause_started is not None:
                self.startTime += now - pause_started
                pause_started = None

            if not self.isPaused and self.framesRendered > 0:
                # print out data to stdout
                elapsed = now - self.startTime
                fps = round(self.framesRendered / elapsed) if elapsed > 0 else 0
                eta = self.calculateETA(framesRendered=self.framesRendered)
                message = f"FPS: {fps} Current Frame: {self.framesRendered} ETA: {eta}"
                if i == 0:
                    print("\n", file=sys.stderr)
                    i = 1
                self.realTimePrint(message)
                frame = self.previewFrame
                if frame is not None:
                    if not self.hdr_mode:
                        frame = np.rint(np.frombuffer(frame, dtype=np.uint16).astype(np.float32) / 257.0).astype(np.uint8).tobytes()
                    # Update the shared array
                    if self.border_detect:
                        padded_frame = padFrame(
                            frame,
                            self.width,
                            self.height,
                            self.croppedOutputWidth,
                            self.croppedOututHeight,
                        )
                        try:
                            self.shm.buf[:self.sharedMemoryChunkSize] = bytes(padded_frame)
                        except Exception:
                            pass
                    else:
                        try:
                            self.shm.buf[:self.sharedMemoryChunkSize] = bytes(frame)
                        except Exception:
                            pass
            time.sleep(0.5) # setting this to a higher value will reduce the cpu usage, and increase fps
