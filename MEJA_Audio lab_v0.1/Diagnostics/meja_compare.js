// MEJA Audio Lab · Max 9 v8。四个视图使用同一帧、同一刻度和同一时间间隔。
// 右入口先收同一快照的帧标记，左入口再接收 1024 个 FFT 振幅。
inlets = 2;
outlets = 5;

var profiles = [
    { rms: false, attack: 25, release: 180 },
    { rms: true,  attack: 25, release: 180 },
    { rms: false, attack: 12, release: 90  },
    { rms: false, attack: 45, release: 300 }
];
var sampleRate = 0, edges = [], state = [], tags = [];
var lastId = -1, lastTime = 0, mixed = 0, total = 0;
var peakValue = 0, peakBin = 0;
var maxByBand = Array(32).fill(0), rmsByBand = Array(32).fill(0);

function status(message) { outlet(4, "set", message); }

// 重播时一起清掉四个视图的历史，避免上次的尾音影响比较。
function reset() {
    lastId = -1;
    lastTime = mixed = total = peakBin = peakValue = 0;
    tags = [];
    state = profiles.map(function() { return Array(32).fill(0); });
    for (var i = 0; i < state.length; i++) outlet(i, state[i]);
    status("等待读取音频");
}
function loadbang() { reset(); }

// 按 Bin 中心频率划分 32 段，边界和旧检查补丁一致。
function rate(value) {
    sampleRate = Number(value);
    edges = [];
    if (sampleRate >= 32000) {
        for (var i = 0; i <= 32; i++) {
            var hz = 125 * Math.pow(16000 / 125, i / 32);
            edges.push(Math.min(1024, Math.ceil(hz * 2048 / sampleRate)));
        }
    }
    reset();
}

// 均方根按段内频点数取平均，不对单独的图做自动增益。
function aggregate(values) {
    for (var i = 0; i < 32; i++) {
        var sum = 0, maximum = 0;
        for (var k = edges[i]; k < edges[i + 1]; k++) {
            sum += values[k] * values[k];
            maximum = Math.max(maximum, values[k]);
        }
        maxByBand[i] = maximum;
        rmsByBand[i] = Math.sqrt(sum / Math.max(1, edges[i + 1] - edges[i]));
    }
}

// 与 MEJA_Check 的 C 图保持同一显示标尺。只改变频段读数，不处理监听信号。
function renderViews(dt) {
    for (var p = 0; p < profiles.length; p++) {
        var profile = profiles[p];
        var input = profile.rms ? rmsByBand : maxByBand;
        var bars = state[p];
        for (var b = 0; b < 32; b++) {
            var db = 20 * Math.log10(Math.max(1e-9, input[b] / 512));
            var target = Math.max(0, Math.min(1, (db + 72) / 60));
            var tau = target > bars[b] ? profile.attack : profile.release;
            bars[b] += (target - bars[b]) * (1 - Math.exp(-dt / tau));
        }
        outlet(p, bars);
    }
}

function list() {
    var values = arrayfromargs(arguments);
    if (inlet === 1) { tags = values; return; }
    var stamp = tags;
    tags = [];
    if (sampleRate !== 44100 && sampleRate !== 48000) {
        status("请确认已开启 DSP，并使用 44100 或 48000 Hz 进行本次对照");
        return;
    }
    if (stamp.length !== 1024 || values.length !== 1024) {
        status("快照长度异常，请检查两个 jit.spill 的输出"); return;
    }
    var id = stamp[0], bin = 0;
    if (!Number.isFinite(id) || id <= 0) { status("等待 DSP 首帧"); return; }
    for (var k = 0; k < 1024; k++) {
        if (stamp[k] !== id) {
            mixed++;
            total++;
            status("本次标签不一致，四图均保留前一帧。混帧迹象 " + mixed + " / " + total);
            return;
        }
        if (!Number.isFinite(values[k]) || values[k] < 0) {
            status("无效的频谱数值，频点 " + k); return;
        }
        if (values[k] > values[bin]) bin = k;
    }
    if (id === lastId) return;
    total++;
    lastId = id;
    var now = Date.now();
    var dt = lastTime ? Math.max(0, now - lastTime) : 33;
    lastTime = now;
    aggregate(values);
    renderViews(dt);
    if (values[bin] > peakValue) { peakValue = values[bin]; peakBin = bin; }
    var hold = peakValue > 0 ? peakValue.toFixed(2) + "   ·   " +
        Math.round(peakBin * sampleRate / 2048) + " Hz" : "等待播放";
    status("当前原始峰值  " + values[bin].toFixed(2) + "        本轮最高  " + hold +
        "        混帧迹象  " + mixed + " / " + total);
}
