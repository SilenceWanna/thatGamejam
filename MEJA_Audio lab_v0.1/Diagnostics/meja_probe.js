// Max 9 v8. 入口 1 先接收同一快照的帧标签，入口 0 再接收原始振幅。
// 帧标签是一条并行的观测信号，不具备音频线程与图形线程间的互斥语义。
inlets = 2;
outlets = 3;
var tags = [], fs = 0, source = 1, gain = 0.05;
var edges = [], previous = [], previousTime = 0, lastTag = -1;
var total = 0, mixed = 0, valid = 0, unstable = 0, minPeak = [], maxPeak = [];

function reset() {
    tags = [];
    previous = Array(32).fill(0);
    previousTime = 0;
    lastTag = -1;
    total = mixed = valid = unstable = 0;
    minPeak = [Infinity, Infinity];
    maxPeak = [0, 0];
    outlet(2, previous);
    outlet(1, "set", "等待新快照");
    outlet(0, "set", "等待 DSP 和刷新");
}

// 暂用 125 Hz 到 16 kHz，44.1/48 kHz 下每段至少有一个独立 Bin。
function rate(value) {
    fs = Number(value);
    edges = [];
    for (var i = 0; i <= 32; i++) {
        var hz = 125 * Math.pow(Math.min(16000, fs/2) / 125, i/32);
        edges.push(fs > 250 ? Math.min(1024, Math.ceil(hz * 2048 / fs)) : 0);
    }
    reset();
}
function mode(value) { source = Number(value); reset(); }
function level(value) { gain = Number(value); reset(); }

function peak(data, hz) {
    var center = Math.round(hz * 2048 / fs);
    var best = Math.max(0, center - 2);
    for (var k = best + 1; k <= Math.min(1023, center + 2); k++) {
        if (data[k] > data[best]) best = k;
    }
    return best;
}

// 限于显示的试验映射。512 为 2048 点周期 Hann 窗整 Bin 满幅正弦的理论幅度。
function preview(data, now) {
    var dt = previousTime ? Math.max(0, now - previousTime) : 33;
    previousTime = now;
    for (var b = 0; b < 32; b++) {
        var max = 0;
        for (var k = edges[b]; k < edges[b+1]; k++) max = Math.max(max, data[k]);
        var db = 20 * Math.log10(Math.max(1e-9, max / 512));
        var target = Math.max(0, Math.min(1, (db + 72) / 60));
        var tau = target > previous[b] ? 25 : 180;
        previous[b] += (target - previous[b]) * (1 - Math.exp(-dt / tau));
    }
    outlet(2, previous);
}

// 同一 UI 轮询内按固定顺序收齐两份列表。标签不一致时仅保留原图作为异常证据。
function list() {
    var values = arrayfromargs(arguments);
    if (inlet === 1) { tags = values; return; }
    var stamps = tags;
    tags = [];
    if (values.length !== 1024 || stamps.length !== 1024) {
        outlet(0, "set", "长度异常  幅度 " + values.length + "  标签 " + stamps.length);
        return;
    }
    if (fs <= 16000) { outlet(0, "set", "请打开 DSP 并确认采样率高于 16 kHz"); return; }
    var id = stamps[0], match = true;
    for (var i = 0; i < 1024; i++) {
        if (!Number.isFinite(values[i]) || values[i] < 0 || !Number.isFinite(stamps[i])) {
            outlet(0, "set", "数值异常  Bin " + i); return;
        }
        if (stamps[i] !== id) match = false;
    }
    if (!id) { outlet(0, "set", "等待首帧，请检查 DSP"); return; }
    total++;
    if (!match) mixed++;
    var fresh = match && id !== lastTag;
    if (fresh) {
        valid++;
        lastTag = id;
        preview(values, Date.now());
    }
    var status = match ? (fresh ? "一致" : "重复") : "混帧迹象";
    if (source === 1) {
        var a = peak(values, 1000), b = peak(values, 8000);
        if (fresh && valid > 4) {
            var pair = [values[a], values[b]];
            for (var j = 0; j < 2; j++) {
                minPeak[j] = Math.min(minPeak[j], pair[j]);
                maxPeak[j] = Math.max(maxPeak[j], pair[j]);
            }
            if (a !== Math.round(1000*2048/fs) || b !== Math.round(8000*2048/fs) ||
                Math.min(pair[0],pair[1]) < gain * 512 * 0.70) unstable++;
        }
        var range = valid > 4 ? "    8k 范围 " + minPeak[1].toFixed(2) + "–" + maxPeak[1].toFixed(2) : "";
        outlet(0, "set", "1k  Bin " + a + "  /  " + values[a].toFixed(2) +
            "       8k  Bin " + b + "  /  " + values[b].toFixed(2) + range);
    } else {
        var bin = 0;
        for (var k = 1; k < 1024; k++) if (values[k] > values[bin]) bin = k;
        outlet(0, "set", "WAV  最强 Bin " + bin + "   /   " + Math.round(bin*fs/2048) +
            " Hz     原始峰值 " + values[bin].toFixed(2) + (values[bin] > 60 ? "   超出原图量程" : ""));
    }
    outlet(1, "set", "标签 " + id + "  " + status + "     混帧迹象 " + mixed + " / " + total +
        "     新快照 " + valid + (source === 1 ? "     双峰异常 " + unstable : ""));
}
function loadbang() { reset(); }
