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
      800.0,
      440.0
    ],
    "openinpresentation": 0,
    "autosave": 0,
    "boxes": [
      {
        "box": {
          "id": "input",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 3,
          "patching_rect": [
            50,
            65,
            70,
            22
          ],
          "outlettype": [
            "signal",
            "signal",
            "signal"
          ],
          "text": "fftin~ 1"
        }
      },
      {
        "box": {
          "id": "polar",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 2,
          "patching_rect": [
            50,
            145,
            90,
            22
          ],
          "outlettype": [
            "signal",
            "signal"
          ],
          "text": "cartopol~"
        }
      },
      {
        "box": {
          "id": "amp",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            50,
            320,
            215,
            22
          ],
          "outlettype": [
            ""
          ],
          "text": "jit.poke~ meja_compare_live 1 0"
        }
      },
      {
        "box": {
          "id": "samples",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            450,
            65,
            180,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "count~ 0 16777216 1 1"
        }
      },
      {
        "box": {
          "id": "divide",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            450,
            120,
            80,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "/~ 1024."
        }
      },
      {
        "box": {
          "id": "integer",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "patching_rect": [
            450,
            175,
            75,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "trunc~"
        }
      },
      {
        "box": {
          "id": "tag",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            450,
            230,
            65,
            22
          ],
          "outlettype": [
            "signal"
          ],
          "text": "+~ 1."
        }
      },
      {
        "box": {
          "id": "stamp",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "patching_rect": [
            450,
            320,
            215,
            22
          ],
          "outlettype": [
            ""
          ],
          "text": "jit.poke~ meja_compare_live 1 1"
        }
      },
      {
        "box": {
          "id": "note",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [
            20,
            15,
            745,
            22
          ],
          "text": "每 1024 个频点换一个编号。平面 0 写振幅，平面 1 写观测标签，二者共用 fftin~ 的索引。"
        }
      }
    ],
    "lines": [
      {
        "patchline": {
          "source": [
            "input",
            0
          ],
          "destination": [
            "polar",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "input",
            1
          ],
          "destination": [
            "polar",
            1
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "input",
            2
          ],
          "destination": [
            "amp",
            1
          ],
          "order": 0
        }
      },
      {
        "patchline": {
          "source": [
            "input",
            2
          ],
          "destination": [
            "stamp",
            1
          ],
          "order": 1
        }
      },
      {
        "patchline": {
          "source": [
            "polar",
            0
          ],
          "destination": [
            "amp",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "samples",
            0
          ],
          "destination": [
            "divide",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "divide",
            0
          ],
          "destination": [
            "integer",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "integer",
            0
          ],
          "destination": [
            "tag",
            0
          ]
        }
      },
      {
        "patchline": {
          "source": [
            "tag",
            0
          ],
          "destination": [
            "stamp",
            0
          ]
        }
      }
    ]
  }
}
