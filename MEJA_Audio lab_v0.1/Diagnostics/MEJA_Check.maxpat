{
  "patcher": {
    "fileversion": 1,
    "appversion": {
      "major": 9,
      "minor": 2,
      "revision": 2,
      "architecture": "x64",
      "modernui": 1
    },
    "classnamespace": "box",
    "rect": [
      64.0,
      68.0,
      1080.0,
      768.0
    ],
    "openinpresentation": 1,
    "autosave": 0,
    "boxes": [
      {
        "box": {
          "id": "title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1112,
            684,
            31
          ],
          "text": "MEJA     /     Audio Lab     ·     双峰与帧同步检查",
          "presentation": 1,
          "presentation_rect": [
            26,
            12,
            684,
            31
          ],
          "fontsize": 20.0
        }
      },
      {
        "box": {
          "id": "topnote",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            734,
            1120,
            325,
            24
          ],
          "text": "仅分析，默认静音。运行时保持补丁锁定。",
          "presentation": 1,
          "presentation_rect": [
            734,
            20,
            325,
            24
          ],
          "fontsize": 13.0
        }
      },
      {
        "box": {
          "id": "dsp",
          "maxclass": "ezdac~",
          "numinlets": 2,
          "numoutlets": 0,
          "patching_rect": [
            20,
            90,
            42,
            42
          ],
          "presentation": 1,
          "presentation_rect": [
            26,
            58,
            42,
            42
          ]
        }
      },
      {
        "box": {
          "id": "step1",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            78,
            1165,
            112,
            24
          ],
          "text": "① 打开 DSP",
          "presentation": 1,
          "presentation_rect": [
            78,
            65,
            112,
            24
          ],
          "fontsize": 15.0
        }
      },
      {
        "box": {
          "id": "power",
          "maxclass": "toggle",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            595,
            54,
            26,
            26
          ],
          "outlettype": [
            "int"
          ],
          "presentation": 1,
          "presentation_rect": [
            197,
            65,
            30,
            30
          ],
          "parameter_enable": 0
        }
      },
      {
        "box": {
          "id": "step2",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            238,
            1165,
            88,
            24
          ],
          "text": "② 刷新",
          "presentation": 1,
          "presentation_rect": [
            238,
            65,
            88,
            24
          ],
          "fontsize": 15.0
        }
      },
      {
        "box": {
          "id": "dspstate",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 4,
          "patching_rect": [
            23,
            158,
            95,
            22
          ],
          "outlettype": [
            "int",
            "float",
            "int",
            "int"
          ],
          "text": "dspstate~"
        }
      },
      {
        "box": {
          "id": "rate-title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            347,
            1168,
            94,
            24
          ],
          "text": "采样率 (Hz)",
          "presentation": 1,
          "presentation_rect": [
            347,
            68,
            94,
            24
          ],
          "fontsize": 13.0
        }
      },
      {
        "box": {
          "id": "displayFs",
          "maxclass": "number",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            25,
            220,
            93,
            24
          ],
          "outlettype": [
            "int",
            "bang"
          ],
          "presentation": 1,
          "presentation_rect": [
            448,
            65,
            90,
            26
          ],
          "ignoreclick": 1,
          "fontsize": 15.0
        }
      },
      {
        "box": {
          "id": "rate",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            125,
            220,
            94,
            22
          ],
          "outlettype": [
            ""
          ],
          "text": "prepend rate"
        }
      },
      {
        "box": {
          "id": "report",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            439,
            78,
            40,
            22
          ],
          "outlettype": [
            "bang"
          ],
          "text": "t b"
        }
      },
      {
        "box": {
          "id": "tick",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            595,
            118,
            88,
            22
          ],
          "outlettype": [
            "bang"
          ],
          "text": "qmetro 33"
        }
      },
      {
        "box": {
          "id": "reset",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            1075,
            280,
            70,
            25
          ],
          "outlettype": [
            ""
          ],
          "text": "reset",
          "presentation": 1,
          "presentation_rect": [
            920,
            65,
            70,
            26
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "resetlabel",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            870,
            1168,
            48,
            24
          ],
          "text": "清零",
          "presentation": 1,
          "presentation_rect": [
            870,
            68,
            48,
            24
          ],
          "fontsize": 13.0
        }
      },
      {
        "box": {
          "id": "double",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1219,
            47,
            24
          ],
          "text": "双频",
          "presentation": 1,
          "presentation_rect": [
            26,
            119,
            47,
            24
          ],
          "fontsize": 13.0
        }
      },
      {
        "box": {
          "id": "tones",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            205,
            20,
            48,
            25
          ],
          "outlettype": [
            ""
          ],
          "text": "1",
          "presentation": 1,
          "presentation_rect": [
            73,
            115,
            42,
            26
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "amp-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            130,
            1219,
            47,
            24
          ],
          "text": "振幅",
          "presentation": 1,
          "presentation_rect": [
            130,
            119,
            47,
            24
          ],
          "fontsize": 13.0
        }
      },
      {
        "box": {
          "id": "low",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            255,
            65,
            57,
            25
          ],
          "outlettype": [
            ""
          ],
          "text": "0.05",
          "presentation": 1,
          "presentation_rect": [
            178,
            115,
            57,
            26
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "high",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            322,
            65,
            57,
            25
          ],
          "outlettype": [
            ""
          ],
          "text": "0.10",
          "presentation": 1,
          "presentation_rect": [
            242,
            115,
            57,
            26
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "osc1",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            242,
            142,
            96,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "cycle~ 1000"
        }
      },
      {
        "box": {
          "id": "osc8",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            360,
            142,
            96,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "cycle~ 8000"
        }
      },
      {
        "box": {
          "id": "add",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            275,
            191,
            56,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "+~"
        }
      },
      {
        "box": {
          "id": "gain",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            275,
            244,
            74,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "*~ 0.05"
        }
      },
      {
        "box": {
          "id": "level",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            445,
            205,
            105,
            22
          ],
          "outlettype": [
            ""
          ],
          "text": "prepend level"
        }
      },
      {
        "box": {
          "id": "wave",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            360,
            1219,
            45,
            24
          ],
          "text": "WAV",
          "presentation": 1,
          "presentation_rect": [
            360,
            119,
            45,
            24
          ],
          "fontsize": 13.0
        }
      },
      {
        "box": {
          "id": "open",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            64,
            328,
            65,
            25
          ],
          "outlettype": [
            ""
          ],
          "text": "open",
          "presentation": 1,
          "presentation_rect": [
            413,
            115,
            65,
            26
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "play",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            138,
            328,
            48,
            25
          ],
          "outlettype": [
            ""
          ],
          "text": "1",
          "presentation": 1,
          "presentation_rect": [
            488,
            115,
            40,
            26
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "stop",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            192,
            328,
            48,
            25
          ],
          "outlettype": [
            ""
          ],
          "text": "0",
          "presentation": 1,
          "presentation_rect": [
            540,
            115,
            40,
            26
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "wav-steps",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            594,
            1219,
            464,
            24
          ],
          "text": "选择文件 → 1 播放并切到 WAV → 0 停止。左侧 1 回到双频。",
          "presentation": 1,
          "presentation_rect": [
            594,
            119,
            464,
            24
          ],
          "fontsize": 13.0
        }
      },
      {
        "box": {
          "id": "file",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 3,
          "patching_rect": [
            64,
            394,
            89,
            22
          ],
          "outlettype": [
            "signal",
            "signal",
            "bang"
          ],
          "text": "sfplay~ 2"
        }
      },
      {
        "box": {
          "id": "stereo",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            64,
            448,
            42,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "+~"
        }
      },
      {
        "box": {
          "id": "mid",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            64,
            497,
            60,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "*~ 0.5"
        }
      },
      {
        "box": {
          "id": "usefile",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            198,
            406,
            46,
            22
          ],
          "outlettype": [
            ""
          ],
          "text": "2"
        }
      },
      {
        "box": {
          "id": "choose",
          "maxclass": "newobj",
          "numinlets": 3,
          "numoutlets": 1,
          "patching_rect": [
            270,
            537,
            112,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "selector~ 2 1"
        }
      },
      {
        "box": {
          "id": "mode",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            420,
            519,
            112,
            22
          ],
          "outlettype": [
            ""
          ],
          "text": "prepend mode"
        }
      },
      {
        "box": {
          "id": "fft",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            270,
            600,
            220,
            22
          ],
          "text": "pfft~ meja_probe_fft 2048 4"
        }
      },
      {
        "box": {
          "id": "live",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            595,
            177,
            285,
            22
          ],
          "outlettype": [
            "jit_matrix",
            ""
          ],
          "text": "jit.matrix meja_probe_live 2 float32 1024"
        }
      },
      {
        "box": {
          "id": "copy",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            595,
            236,
            293,
            22
          ],
          "outlettype": [
            "jit_matrix",
            ""
          ],
          "text": "jit.matrix 2 float32 1024 @adapt 0 @thru 1"
        }
      },
      {
        "box": {
          "id": "ampList",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            790,
            343,
            233,
            22
          ],
          "outlettype": [
            "list",
            ""
          ],
          "text": "jit.spill @plane 0 @listlength 1024"
        }
      },
      {
        "box": {
          "id": "tagList",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            1050,
            343,
            233,
            22
          ],
          "outlettype": [
            "list",
            ""
          ],
          "text": "jit.spill @plane 1 @listlength 1024"
        }
      },
      {
        "box": {
          "id": "unpack",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 3,
          "patching_rect": [
            590,
            345,
            102,
            22
          ],
          "outlettype": [
            "jit_matrix",
            "jit_matrix",
            ""
          ],
          "text": "jit.unpack 2"
        }
      },
      {
        "box": {
          "id": "draw",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            530,
            440,
            397,
            22
          ],
          "outlettype": [
            "jit_matrix",
            ""
          ],
          "text": "jit.graph @height 192 @rangelo 0. @rangehi 60. @mode 1"
        }
      },
      {
        "box": {
          "id": "script",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 3,
          "patching_rect": [
            968,
            527,
            159,
            22
          ],
          "outlettype": [
            "",
            "",
            ""
          ],
          "text": "v8 meja_probe.js"
        }
      },
      {
        "box": {
          "id": "original",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1263,
            780,
            24
          ],
          "text": "A     原宽频谱    ·    1024 个频点，纵轴 0–60，双峰应靠左出现",
          "presentation": 1,
          "presentation_rect": [
            26,
            163,
            780,
            24
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "full",
          "maxclass": "jit.pwindow",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            525,
            830,
            1024,
            192
          ],
          "outlettype": [
            "jit_matrix",
            ""
          ],
          "presentation": 1,
          "presentation_rect": [
            26,
            193,
            1024,
            192
          ],
          "sync": 1,
          "border": 0,
          "interp": 0
        }
      },
      {
        "box": {
          "id": "small",
          "maxclass": "jit.pwindow",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            565,
            597,
            349,
            192
          ],
          "outlettype": [
            "jit_matrix",
            ""
          ],
          "presentation": 1,
          "presentation_rect": [
            26,
            520,
            349,
            192
          ],
          "sync": 1,
          "border": 0,
          "interp": 0
        }
      },
      {
        "box": {
          "id": "readout",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            960,
            600,
            650,
            27
          ],
          "text": "等待音频",
          "presentation": 1,
          "presentation_rect": [
            26,
            396,
            1024,
            28
          ],
          "fontsize": 15.0
        }
      },
      {
        "box": {
          "id": "counter",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            960,
            644,
            650,
            27
          ],
          "text": "等待快照",
          "presentation": 1,
          "presentation_rect": [
            26,
            428,
            1024,
            28
          ],
          "fontsize": 15.0
        }
      },
      {
        "box": {
          "id": "compare",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1583,
            357,
            24
          ],
          "text": "B     同一张图缩小到 349 像素",
          "presentation": 1,
          "presentation_rect": [
            26,
            483,
            357,
            24
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "bands-title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            410,
            1583,
            641,
            24
          ],
          "text": "C     方案 A 预览    ·    32 段    /    125 Hz – 16 kHz    /    Peak    /    25 ms ↑   180 ms ↓",
          "presentation": 1,
          "presentation_rect": [
            410,
            483,
            641,
            24
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "id": "bands",
          "maxclass": "multislider",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            990,
            711,
            548,
            100
          ],
          "outlettype": [
            "",
            ""
          ],
          "presentation": 1,
          "presentation_rect": [
            411,
            520,
            639,
            192
          ],
          "size": 32,
          "setminmax": [
            0.0,
            1.0
          ],
          "setstyle": 1,
          "settype": 1,
          "ignoreclick": 1,
          "parameter_enable": 0
        }
      },
      {
        "box": {
          "id": "tip",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1827,
            1024,
            24
          ],
          "text": "观察 30 秒，记录采样率、两峰 Bin、8k 范围、混帧迹象和双峰异常。若只有 B 断裂，先检查显示缩放。",
          "presentation": 1,
          "presentation_rect": [
            26,
            727,
            1024,
            24
          ],
          "fontsize": 13.0
        }
      }
    ],
    "lines": [
      {
        "patchline": {
          "source": [
            "dspstate",
            1
          ],
          "destination": [
            "rate",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "dspstate",
            1
          ],
          "destination": [
            "displayFs",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "power",
            0
          ],
          "destination": [
            "report",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "report",
            0
          ],
          "destination": [
            "dspstate",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "power",
            0
          ],
          "destination": [
            "tick",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "low",
            0
          ],
          "destination": [
            "gain",
            1
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "low",
            0
          ],
          "destination": [
            "level",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "high",
            0
          ],
          "destination": [
            "gain",
            1
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "high",
            0
          ],
          "destination": [
            "level",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "osc1",
            0
          ],
          "destination": [
            "add",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "osc8",
            0
          ],
          "destination": [
            "add",
            1
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "add",
            0
          ],
          "destination": [
            "gain",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "open",
            0
          ],
          "destination": [
            "file",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "play",
            0
          ],
          "destination": [
            "usefile",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "play",
            0
          ],
          "destination": [
            "file",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "stop",
            0
          ],
          "destination": [
            "file",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "tones",
            0
          ],
          "destination": [
            "choose",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "tones",
            0
          ],
          "destination": [
            "mode",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "usefile",
            0
          ],
          "destination": [
            "choose",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "usefile",
            0
          ],
          "destination": [
            "mode",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "file",
            0
          ],
          "destination": [
            "stereo",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "file",
            1
          ],
          "destination": [
            "stereo",
            1
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "stereo",
            0
          ],
          "destination": [
            "mid",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "mid",
            0
          ],
          "destination": [
            "choose",
            2
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "gain",
            0
          ],
          "destination": [
            "choose",
            1
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "choose",
            0
          ],
          "destination": [
            "fft",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "tick",
            0
          ],
          "destination": [
            "live",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "live",
            0
          ],
          "destination": [
            "copy",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "copy",
            0
          ],
          "destination": [
            "tagList",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "copy",
            0
          ],
          "destination": [
            "ampList",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "copy",
            0
          ],
          "destination": [
            "unpack",
            0
          ],
          "order": 2
        }
      },
      {
        "patchline": {
          "source": [
            "tagList",
            0
          ],
          "destination": [
            "script",
            1
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "ampList",
            0
          ],
          "destination": [
            "script",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "mode",
            0
          ],
          "destination": [
            "script",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "rate",
            0
          ],
          "destination": [
            "script",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "level",
            0
          ],
          "destination": [
            "script",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "reset",
            0
          ],
          "destination": [
            "script",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "unpack",
            0
          ],
          "destination": [
            "draw",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "draw",
            0
          ],
          "destination": [
            "full",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "draw",
            0
          ],
          "destination": [
            "small",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "script",
            0
          ],
          "destination": [
            "readout",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "script",
            1
          ],
          "destination": [
            "counter",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "script",
            2
          ],
          "destination": [
            "bands",
            0
          ]
        }
      }
    ]
  }
}
