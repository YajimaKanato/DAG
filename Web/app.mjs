import dictionary from "./dictionary.mjs";
import { buildGraph, TypingSearch } from "./graph.mjs";

const form = document.querySelector("#question-form");
const answer = document.querySelector("#answer");
const input = document.querySelector("#typing");
const status = document.querySelector("#status");
const error = document.querySelector("#error");
const misses = document.querySelector("#misses");
const candidateOutput = document.querySelector("#candidates");
const svg = document.querySelector("#graph");

let game;
let typed = "";
let missCount = 0;
let edgeViews = new Map();

function element(tag, attributes, content) {
    const node = document.createElementNS("http://www.w3.org/2000/svg", tag);
    for (const [name, value] of Object.entries(attributes)) node.setAttribute(name, value);
    if (content !== undefined) node.textContent = content;
    return node;
}

function drawGraph(graph) {
    const spacing = graph.end <= 4 ? 134 : 168;
    const viewWidth = Math.max(480, graph.end * spacing + 104);
    const startX = (viewWidth - graph.end * spacing) / 2;
    const x = index => startX + index * spacing;
    const lanes = [];
    const shortcuts = graph.edges.filter(edge => edge.to - edge.from > 1)
        .sort((a, b) => (a.to - a.from) - (b.to - b.from));
    const laneById = new Map();
    for (const edge of shortcuts) {
        let lane = lanes.findIndex(used => used.every(other =>
            edge.to <= other.from || edge.from >= other.to));
        if (lane < 0) lane = lanes.push([]) - 1;
        lanes[lane].push(edge);
        laneById.set(edge.id, lane);
    }

    const baseline = 150 + Math.max(0, lanes.length - 1) * 56;
    const height = baseline + 63;
    svg.setAttribute("viewBox", `0 0 ${viewWidth} ${height}`);
    svg.style.minWidth = `${viewWidth}px`;
    svg.style.height = "auto";
    svg.setAttribute("aria-label", `「${graph.kana.join("")}」の入力経路`);
    svg.replaceChildren();
    edgeViews = new Map();

    for (const edge of graph.edges) {
        const group = element("g", { class: "ahead" });
        const startX = x(edge.from) + 13;
        const endX = x(edge.to) - 15;
        const middle = (startX + endX) / 2;
        let edgePath = `M ${startX} ${baseline} H ${endX}`;
        let arrow = `${endX},${baseline} ${endX - 10},${baseline - 5} ${endX - 10},${baseline + 5}`;
        let labelY = baseline - 26;

        if (laneById.has(edge.id)) {
            const rise = 84 + laneById.get(edge.id) * 74;
            const y = baseline - 11;
            const left = x(edge.from) + 7;
            const right = x(edge.to) - 7;
            edgePath = `M ${left} ${y} C ${left + 20} ${y - rise}, ${right - 20} ${y - rise}, ${right} ${y}`;
            arrow = `${right},${y} ${right - 7},${y - 9} ${right + 3},${y - 11}`;
            labelY = y - rise * 0.75 - 23;
        }

        const kana = element("text", { x: middle, y: labelY, "text-anchor": "middle", class: "edge-text kana-label" }, edge.segment);
        const candidates = element("text", { x: middle, y: labelY + 17, "text-anchor": "middle", class: "edge-text romaji-label" });
        group.append(
            element("title", {}, `${edge.segment} / ${edge.words.join(", ")}`),
            element("path", { d: edgePath, class: "edge-stroke" }),
            element("polygon", { points: arrow, class: "edge-arrow" }),
            kana, candidates,
        );
        svg.append(group);
        edgeViews.set(edge.id, { group, candidates });
    }

    for (let i = 0; i <= graph.end; i++) {
        svg.append(
            element("circle", { cx: x(i), cy: baseline, r: 11, class: "node-circle" }),
            element("text", { x: x(i), y: baseline + 33, "text-anchor": "middle", class: "node-index" },
                i === 0 ? "0 · 先頭" : i === graph.end ? `${i} · 末尾` : i),
        );
    }
}

function refresh() {
    const { passed, current, ahead } = game.snapshot();
    const allCandidates = new Set();
    for (const edge of game.graph.edges) {
        const { group, candidates } = edgeViews.get(edge.id);
        const activeWords = current.get(edge.id);
        group.setAttribute("class", passed.has(edge.id) ? "passed"
            : activeWords ? "current" : ahead.has(edge.id) ? "ahead" : "dropped");
        const words = activeWords ? [...activeWords] : edge.words;
        candidates.textContent = words.join(" / ");
        if (activeWords) for (const word of activeWords) allCandidates.add(word);
    }
    candidateOutput.textContent = allCandidates.size ? [...allCandidates].join(" / ") : "";
    input.value = typed;
    misses.value = missCount;
}

function start(focus = true) {
    try {
        const graph = buildGraph(answer.value.trim(), dictionary);
        game = new TypingSearch(graph);
        typed = "";
        missCount = 0;
        status.textContent = "入力待ち";
        status.removeAttribute("data-result");
        error.hidden = true;
        answer.removeAttribute("aria-invalid");
        input.readOnly = false;
        drawGraph(graph);
        refresh();
        if (focus) input.focus();
    } catch (exception) {
        error.textContent = exception.message;
        error.hidden = false;
        answer.setAttribute("aria-invalid", "true");
    }
}

function enter(keys) {
    if (!game || game.finished) return;
    for (const key of keys.toLowerCase()) {
        const result = game.input(key);
        status.dataset.result = result;
        if (result === "miss") {
            missCount++;
            status.textContent = `${key} はミス`;
            continue;
        }
        typed += key;
        status.textContent = result === "completed" ? "入力完了" : "入力中";
        if (result === "completed") {
            input.readOnly = true;
            break;
        }
    }
    refresh();
}

form.addEventListener("submit", event => {
    event.preventDefault();
    start();
});
document.querySelector("#reset").addEventListener("click", () => {
    answer.value = game.graph.kana.join("");
    start();
});
for (const button of document.querySelectorAll("[data-answer]")) {
    button.addEventListener("click", () => {
        answer.value = button.dataset.answer;
        start();
    });
}

input.addEventListener("keydown", event => {
    if (event.isComposing || event.ctrlKey || event.metaKey || event.altKey) return;
    if (event.key === "Backspace" || event.key === "Delete") {
        event.preventDefault();
    } else if (event.key.length === 1) {
        event.preventDefault();
        enter(event.key);
    }
});
input.addEventListener("input", event => {
    if (event.isComposing) return;
    const keys = event.data ?? (input.value.startsWith(typed) ? input.value.slice(typed.length) : "");
    if (keys) enter(keys);
    input.value = typed;
});
start(false);
