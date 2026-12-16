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
      72.0,
      72.0,
      1080.0,
      736.0
    ],
    "openinpresentation": 1,
    "autosave": 0,
    "boxes": [
      {
        "box": {
          "maxclass": "comment",
          "text": "MEJA    /    Audio Lab     ·     32 频段对照",
          "fontsize": 21.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1192,
            570,
            36
          ],
          "id": "title",
          "presentation": 1,
          "presentation_rect": [
            26,
            12,
            570,
            36
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "同一段声音    /    同一组频点    /    同一显示刻度",
          "fontsize": 14.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            628,
            1200,
            426,
            24
          ],
          "id": "note",
          "presentation": 1,
          "presentation_rect": [
            628,
            20,
            426,
            24
          ]
        }
      },
      {
        "box": {
          "id": "dsp",
          "maxclass": "ezdac~",
          "numinlets": 2,
          "numoutlets": 0,
          "patching_rect": [
            60,
            648,
            42,
            42
          ],
          "presentation": 1,
          "presentation_rect": [
            26,
            57,
            40,
            40
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "① DSP",
          "fontsize": 14.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            74,
            1246,
            71,
            24
          ],
          "id": "step1",
          "presentation": 1,
          "presentation_rect": [
            74,
            66,
            71,
            24
          ]
        }
      },
      {
        "box": {
          "id": "power",
          "maxclass": "toggle",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            664,
            25,
            30,
            30
          ],
          "outlettype": [
            "int"
          ],
          "presentation": 1,
          "presentation_rect": [
            153,
            62,
            30,
            30
          ],
          "parameter_enable": 0
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "② 刷新",
          "fontsize": 14.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            191,
            1246,
            78,
            24
          ],
          "id": "step2",
          "presentation": 1,
          "presentation_rect": [
            191,
            66,
            78,
            24
          ]
        }
      },
      {
        "box": {
          "id": "displayFs",
          "maxclass": "number",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            328,
            134,
            90,
            26
          ],
          "outlettype": [
            "int",
            "bang"
          ],
          "presentation": 1,
          "presentation_rect": [
            278,
            63,
            82,
            27
          ],
          "ignoreclick": 1,
          "fontsize": 15.0
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "Hz",
          "fontsize": 14.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            366,
            1247,
            35,
            24
          ],
          "id": "units",
          "presentation": 1,
          "presentation_rect": [
            366,
            67,
            35,
            24
          ]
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
            420,
            63,
            57,
            28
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
            490,
            63,
            49,
            28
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
            549,
            63,
            49,
            28
          ],
          "fontsize": 14.0
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "选 WAV   /   1 播放   /   0 停止",
          "fontsize": 13.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            607,
            1247,
            232,
            24
          ],
          "id": "ops",
          "presentation": 1,
          "presentation_rect": [
            607,
            67,
            232,
            24
          ]
        }
      },
      {
        "box": {
          "id": "monitor",
          "maxclass": "toggle",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            38,
            150,
            28,
            28
          ],
          "outlettype": [
            "int"
          ],
          "presentation": 1,
          "presentation_rect": [
            866,
            62,
            30,
            30
          ],
          "parameter_enable": 0
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "监听（默认关）",
          "fontsize": 14.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            905,
            1246,
            154,
            24
          ],
          "id": "monitor-label",
          "presentation": 1,
          "presentation_rect": [
            905,
            66,
            154,
            24
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "开启 DSP 和刷新，点 open 选择 Glass_30-36s.wav，再点 1 播放。",
          "fontsize": 15.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            551,
            779,
            855,
            28
          ],
          "id": "status",
          "presentation": 1,
          "presentation_rect": [
            26,
            115,
            1028,
            27
          ]
        }
      },
      {
        "box": {
          "id": "rate",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            458,
            139,
            97,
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
            541,
            61,
            39,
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
          "id": "dspstate",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 4,
          "patching_rect": [
            274,
            80,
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
          "id": "tick",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            664,
            85,
            80,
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
          "id": "live",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            664,
            143,
            355,
            22
          ],
          "outlettype": [
            "jit_matrix",
            ""
          ],
          "text": "jit.matrix meja_compare_live 2 float32 1024"
        }
      },
      {
        "box": {
          "id": "copy",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            664,
            202,
            322,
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
          "id": "tagList",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            966,
            264,
            255,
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
          "id": "ampList",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            664,
            264,
            244,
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
          "id": "file",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 3,
          "patching_rect": [
            64,
            390,
            85,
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
            338,
            441,
            46,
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
            338,
            501,
            74,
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
          "id": "fft",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            338,
            566,
            224,
            22
          ],
          "text": "pfft~ meja_compare_fft 2048 4"
        }
      },
      {
        "box": {
          "maxclass": "newobj",
          "text": "v8 meja_compare.js",
          "patching_rect": [
            680,
            355,
            248,
            22
          ],
          "numinlets": 2,
          "numoutlets": 5,
          "outlettype": [
            "",
            "",
            "",
            "",
            ""
          ],
          "id": "script"
        }
      },
      {
        "box": {
          "maxclass": "newobj",
          "text": "t b",
          "patching_rect": [
            277,
            327,
            47,
            22
          ],
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": [
            "bang"
          ],
          "id": "clear"
        }
      },
      {
        "box": {
          "maxclass": "message",
          "text": "reset",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [
            ""
          ],
          "patching_rect": [
            277,
            367,
            56,
            22
          ],
          "id": "reset"
        }
      },
      {
        "box": {
          "maxclass": "newobj",
          "text": "pack 0. 15",
          "patching_rect": [
            38,
            207,
            105,
            22
          ],
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [
            ""
          ],
          "id": "ramp"
        }
      },
      {
        "box": {
          "maxclass": "newobj",
          "text": "line~ 0.",
          "patching_rect": [
            38,
            260,
            91,
            22
          ],
          "numinlets": 2,
          "numoutlets": 2,
          "outlettype": [
            "signal",
            "bang"
          ],
          "id": "volume"
        }
      },
      {
        "box": {
          "maxclass": "newobj",
          "text": "*~",
          "patching_rect": [
            55,
            551,
            54,
            22
          ],
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [
            "signal"
          ],
          "id": "left"
        }
      },
      {
        "box": {
          "maxclass": "newobj",
          "text": "*~",
          "patching_rect": [
            170,
            551,
            54,
            22
          ],
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [
            "signal"
          ],
          "id": "right"
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "A    已选方案",
          "fontsize": 16.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1341,
            159,
            30
          ],
          "id": "label0",
          "presentation": 1,
          "presentation_rect": [
            26,
            161,
            159,
            30
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "峰值    /    上升 25 ms    /    下降 180 ms",
          "fontsize": 13.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            189,
            1343,
            341,
            24
          ],
          "id": "description0",
          "presentation": 1,
          "presentation_rect": [
            189,
            163,
            341,
            24
          ]
        }
      },
      {
        "box": {
          "id": "bars0",
          "maxclass": "multislider",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            555,
            462,
            330,
            110
          ],
          "outlettype": [
            "",
            ""
          ],
          "presentation": 1,
          "presentation_rect": [
            26,
            198,
            504,
            177
          ],
          "size": 32,
          "setminmax": [
            0.0,
            1.0
          ],
          "setstyle": 1,
          "settype": 1,
          "ignoreclick": 1,
          "parameter_enable": 0,
          "slidercolor": [
            0.53,
            0.78,
            0.93,
            1.0
          ],
          "bgcolor": [
            0.1,
            0.12,
            0.15,
            1.0
          ],
          "spacing": 1
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "B    均方根",
          "fontsize": 16.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            550,
            1341,
            159,
            30
          ],
          "id": "label1",
          "presentation": 1,
          "presentation_rect": [
            550,
            161,
            159,
            30
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "RMS    /    上升 25 ms    /    下降 180 ms",
          "fontsize": 13.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            713,
            1343,
            341,
            24
          ],
          "id": "description1",
          "presentation": 1,
          "presentation_rect": [
            713,
            163,
            341,
            24
          ]
        }
      },
      {
        "box": {
          "id": "bars1",
          "maxclass": "multislider",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            915,
            462,
            330,
            110
          ],
          "outlettype": [
            "",
            ""
          ],
          "presentation": 1,
          "presentation_rect": [
            550,
            198,
            504,
            177
          ],
          "size": 32,
          "setminmax": [
            0.0,
            1.0
          ],
          "setstyle": 1,
          "settype": 1,
          "ignoreclick": 1,
          "parameter_enable": 0,
          "slidercolor": [
            0.53,
            0.78,
            0.93,
            1.0
          ],
          "bgcolor": [
            0.1,
            0.12,
            0.15,
            1.0
          ],
          "spacing": 1
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "C    快速响应",
          "fontsize": 16.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1583,
            159,
            30
          ],
          "id": "label2",
          "presentation": 1,
          "presentation_rect": [
            26,
            403,
            159,
            30
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "峰值    /    上升 12 ms    /    下降 90 ms",
          "fontsize": 13.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            189,
            1585,
            341,
            24
          ],
          "id": "description2",
          "presentation": 1,
          "presentation_rect": [
            189,
            405,
            341,
            24
          ]
        }
      },
      {
        "box": {
          "id": "bars2",
          "maxclass": "multislider",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            555,
            607,
            330,
            110
          ],
          "outlettype": [
            "",
            ""
          ],
          "presentation": 1,
          "presentation_rect": [
            26,
            440,
            504,
            177
          ],
          "size": 32,
          "setminmax": [
            0.0,
            1.0
          ],
          "setstyle": 1,
          "settype": 1,
          "ignoreclick": 1,
          "parameter_enable": 0,
          "slidercolor": [
            0.53,
            0.78,
            0.93,
            1.0
          ],
          "bgcolor": [
            0.1,
            0.12,
            0.15,
            1.0
          ],
          "spacing": 1
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "D    缓慢响应",
          "fontsize": 16.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            550,
            1583,
            159,
            30
          ],
          "id": "label3",
          "presentation": 1,
          "presentation_rect": [
            550,
            403,
            159,
            30
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "峰值    /    上升 45 ms    /    下降 300 ms",
          "fontsize": 13.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            713,
            1585,
            341,
            24
          ],
          "id": "description3",
          "presentation": 1,
          "presentation_rect": [
            713,
            405,
            341,
            24
          ]
        }
      },
      {
        "box": {
          "id": "bars3",
          "maxclass": "multislider",
          "numinlets": 1,
          "numoutlets": 2,
          "patching_rect": [
            915,
            607,
            330,
            110
          ],
          "outlettype": [
            "",
            ""
          ],
          "presentation": 1,
          "presentation_rect": [
            550,
            440,
            504,
            177
          ],
          "size": 32,
          "setminmax": [
            0.0,
            1.0
          ],
          "setstyle": 1,
          "settype": 1,
          "ignoreclick": 1,
          "parameter_enable": 0,
          "slidercolor": [
            0.53,
            0.78,
            0.93,
            1.0
          ],
          "bgcolor": [
            0.1,
            0.12,
            0.15,
            1.0
          ],
          "spacing": 1
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "125 Hz    →    16 kHz      ·      每图 32 段      ·      相同的 −72 至 −12 dB 显示范围      ·      约每 33 ms 更新",
          "fontsize": 14.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1827,
            1028,
            25
          ],
          "id": "legend",
          "presentation": 1,
          "presentation_rect": [
            26,
            647,
            1028,
            25
          ]
        }
      },
      {
        "box": {
          "maxclass": "comment",
          "text": "先看 A 与 B 的窄峰，再比 A、C、D 在 2.7 秒的起伏和声音停止后的回落。再次点 1，从头重播。",
          "fontsize": 14.0,
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            26,
            1863,
            1028,
            27
          ],
          "id": "tip",
          "presentation": 1,
          "presentation_rect": [
            26,
            683,
            1028,
            27
          ]
        }
      }
    ],
    "lines": [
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
            "clear",
            0
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "clear",
            0
          ],
          "destination": [
            "reset",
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
            "file",
            0
          ],
          "destination": [
            "stereo",
            0
          ],
          "order": 0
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
          ],
          "order": 0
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
            "fft",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "monitor",
            0
          ],
          "destination": [
            "ramp",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "ramp",
            0
          ],
          "destination": [
            "volume",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "volume",
            0
          ],
          "destination": [
            "left",
            1
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "file",
            0
          ],
          "destination": [
            "left",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "left",
            0
          ],
          "destination": [
            "dsp",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "volume",
            0
          ],
          "destination": [
            "right",
            1
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "file",
            1
          ],
          "destination": [
            "right",
            0
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "right",
            0
          ],
          "destination": [
            "dsp",
            1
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
            "script",
            4
          ],
          "destination": [
            "status",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "script",
            0
          ],
          "destination": [
            "bars0",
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
            "bars1",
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
            "bars2",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "script",
            3
          ],
          "destination": [
            "bars3",
            0
          ]
        }
      }
    ]
  }
}
