#!/bin/bash
# 在独立副本中运行测试，避免占用或更改正在编辑的 Unity 工程。
set -euo pipefail

test_directory="$(cd "$(dirname "$0")" && pwd)"
unity_directory="$(cd "$test_directory/../.." && pwd)"
project_directory="$unity_directory/MelodyInAJar"
unity_editor="${UNITY_EDITOR:-/Applications/Unity/Unity-6000.3.28f1/Unity.app/Contents/MacOS/Unity}"
mode="${1:---quick}"

if [[ "$mode" != "--quick" && "$mode" != "--full" ]]; then
  echo "用法：$0 [--quick|--full]" >&2
  exit 2
fi
if [[ ! -x "$unity_editor" ]]; then
  echo "未找到 Unity 编辑器。请通过 UNITY_EDITOR 指定编辑器可执行文件。" >&2
  exit 2
fi

temporary_project="$(mktemp -d "${TMPDIR:-/tmp}/meja-v03-tests.XXXXXXXX")"
result_directory="$unity_directory/test-results/v03-$(date +%Y%m%d-%H%M%S)"
mkdir -p "$result_directory"
trap 'rm -rf "$temporary_project"' EXIT
echo "正在准备隔离测试工程，日志：$result_directory"
rsync -a "$project_directory/Assets" "$project_directory/Packages" "$project_directory/ProjectSettings" "$temporary_project/"
cp "$test_directory"/*Check.cs "$temporary_project/Assets/MEJA/Scripts/Editor/"

run_check() {
  local name="$1" method="$2" marker="$3"
  local log="$result_directory/$name.log"
  echo "正在运行：$name"
  if ! "$unity_editor" -batchmode -nographics -projectPath "$temporary_project" -executeMethod "$method" -logFile "$log"; then
    echo "测试失败，请查看 $log" >&2
    exit 1
  fi
  if ! grep -Fq "$marker" "$log"; then
    echo "未找到测试通过标记，请查看 $log" >&2
    exit 1
  fi
  echo "通过：$name"
}

run_check config MEJA.Editor.V03SelfCheck.RunBatch MEJA_V03_SELF_CHECK_PASSED
run_check structure GrayboxBatchCheck.Structure MEJA_V03_MENU_VERIFIED
if [[ "$mode" == "--full" ]]; then
  run_check profile-a GrayboxProfileACheck.Run MEJA_V03_PROFILE_A_VERIFIED
  run_check spectrum-curve GrayboxBatchCheck.Curve MEJA_V03_SPECTRUM_CURVE_VERIFIED
  run_check idle GrayboxBatchCheck.Idle MEJA_V03_IDLE_VERIFIED
  run_check physics GrayboxBatchCheck.Physics MEJA_V03_PHYSICS_VERIFIED
  run_check timbre GrayboxBatchCheck.Timbre MEJA_V03_TIMBRE_SIGNAL_VERIFIED
  run_check mute GrayboxBatchCheck.Mute MEJA_V03_MUTE_VOLUME_SPECTRUM_VERIFIED
  run_check keyboard GrayboxBatchCheck.Keyboard MEJA_KEYBOARD_INPUT_VERIFIED
  run_check late-cue GrayboxBatchCheck.LateCue MEJA_V03_LATE_CUE_VERIFIED
  run_check return-route GrayboxBatchCheck.ReturnRoute MEJA_V03_RETURN_ROUTE_VERIFIED
  run_check late-switch-route GrayboxBatchCheck.LateSwitchRoute MEJA_V03_LATE_SWITCH_ROUTE_VERIFIED
  run_check three-rounds GrayboxBatchCheck.ThreeRounds MEJA_V03_THREE_ROUNDS_VERIFIED
fi
echo "全部所选测试已通过。日志：$result_directory"
