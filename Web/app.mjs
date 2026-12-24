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
const graphSize = document.querySelector("#graph-size");
const descriptions = {
    multi: "かなの区間ごとに、ローマ字候補を1本のエッジに載せます",
    single: "ローマ字候補ごとに、1キーずつ進む経路を作ります",
    shared: "同じノードから始まるローマ字候補の共通部分を、先頭から1本の経路にまとめます",
};
const requestedMode = new URLSearchParams(location.search).get("mode");
const mode = Object.hasOwn(descriptions, requestedMode) ? requestedMode : "multi";

document.querySelector(`[data-mode="${mode}"]`).setAttribute("aria-current", "page");
document.querySelector("#mode-description").textContent = descriptions[mode];
document.querySelector("#graph-description").textContent = mode === "multi"
    ? "大きな丸はかなの境界、矢印はその区間のローマ字候補"
    : "大きな丸はかなの境界、小さな丸はローマ字候補の途中";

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

function prepareGraph(graph, width, height) {
    svg.setAttribute("viewBox", `0 0 ${width} ${height}`);
    svg.style.minWidth = `${width}px`;
    svg.style.height = "auto";
    svg.setAttribute("aria-label", `「${graph.kana.join("")}」の入力経路`);
    svg.replaceChildren();
    edgeViews = new Map();
    graphSize.textContent = `ノード ${graph.nodes.length} ・ エッジ ${graph.edges.length}`;
}

function drawEdge(edge, path, arrow, labelX, labelY, showKana) {
    const group = element("g", { class: "ahead" });
    const title = [edge.segment, edge.words.join(", ")].filter(Boolean).join(" / ");
    group.append(
        element("title", {}, title),
        element("path", { d: path, class: "edge-stroke" }),
        element("polygon", { points: arrow, class: "edge-arrow" }),
    );
    if (showKana) {
        group.append(element("text", {
            x: labelX, y: labelY - 17, "text-anchor": "middle", class: "edge-text kana-label",
        }, edge.segment));
    }
    const candidates = element("text", {
        x: labelX, y: labelY, "text-anchor": "middle", class: "edge-text romaji-label",
    });
    group.append(candidates);
    svg.append(group);
    edgeViews.set(edge.id, { group, candidates });
}

function drawBoundary(index, end, x, y) {
    svg.append(
        element("circle", { cx: x, cy: y, r: 11, class: "node-circle" }),
        element("text", { x, y: y + 33, "text-anchor": "middle", class: "node-index" },
            index === 0 ? "0 · 先頭" : index === end ? `${index} · 末尾` : index),
    );
}

function drawMultiGraph(graph) {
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
    prepareGraph(graph, viewWidth, height);

    for (const edge of graph.edges) {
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

        drawEdge(edge, edgePath, arrow, middle, labelY + 17, true);
    }

    for (let i = 0; i <= graph.end; i++) drawBoundary(i, graph.end, x(i), baseline);
}

function drawCharacterGraph(graph) {
    const columnWidth = 78;
    const rowHeight = 47;
    const baseline = 106;
    const maxDepth = Array(graph.end + 1).fill(0);
    const positions = [];
    for (const { offset, depth } of graph.nodes)
        maxDepth[offset] = Math.max(maxDepth[offset], depth);

    let nextX = 62;
    for (let offset = 0; offset <= graph.end; offset++) {
        positions[offset] = { x: nextX, y: baseline };
        nextX += (maxDepth[offset] + 1) * columnWidth;
    }

    // Assign each branch a row and center its shared nodes over their children.
    let bottom = baseline;
    let rowY = baseline;
    function place(node) {
        const children = graph.outgoing[node].filter(edge => graph.nodes[edge.to].depth > 0);
        if (children.length === 0) rowY += rowHeight;
        const childRows = children.map(edge => place(edge.to));
        const y = childRows.length ? (childRows[0] + childRows.at(-1)) / 2 : rowY;
        const { offset, depth } = graph.nodes[node];
        positions[node] = { x: positions[offset].x + depth * columnWidth, y };
        return y;
    }
    for (let offset = 0; offset < graph.end; offset++) {
        rowY = baseline + 10;
        for (const edge of graph.outgoing[offset]) {
            if (graph.nodes[edge.to].depth > 0) place(edge.to);
        }
        bottom = Math.max(bottom, rowY);
    }

    prepareGraph(graph, Math.max(480, nextX - 16), bottom + 42);
    const directRoutes = new Map();
    for (const edge of graph.edges) {
        const from = positions[edge.from];
        const to = positions[edge.to];
        const startX = from.x + (edge.from <= graph.end ? 12 : 5);
        const endX = to.x - (edge.to <= graph.end ? 13 : 6);
        const middle = (startX + endX) / 2;
        let startY = from.y;
        let endY = to.y;
        let bendY = (startY + endY) / 2;
        let labelX = middle;
        let labelY = bendY - 7;
        let path = `M ${startX} ${startY} C ${middle} ${startY}, ${middle} ${endY}, ${endX} ${endY}`;
        let arrow = `${endX},${endY} ${endX - 8},${endY - 4} ${endX - 8},${endY + 4}`;

        if (edge.from <= graph.end && edge.to <= graph.end) {
            const route = edge.from + ":" + edge.to;
            const lane = directRoutes.get(route) ?? 0;
            directRoutes.set(route, lane + 1);
            startY -= 5;
            endY -= 5;
            // Parallel one-key candidates take separate arcs.
            bendY = Math.max(15, startY - 30 - lane * 22);
            path = `M ${startX} ${startY} Q ${middle} ${bendY}, ${endX} ${endY}`;
            const angle = Math.atan2(endY - bendY, endX - middle);
            const backX = endX - Math.cos(angle) * 8;
            const backY = endY - Math.sin(angle) * 8;
            const sideX = Math.sin(angle) * 4;
            const sideY = Math.cos(angle) * 4;
            arrow = `${endX},${endY} ${backX + sideX},${backY - sideY} ${backX - sideX},${backY + sideY}`;
            labelY = (startY + bendY) / 2 - 7;
        } else if (edge.to <= graph.end) {
            // Keep the key near its branch when the edge spans multiple columns.
            labelX = startX + 22;
            labelY = startY - 8;
        }
        drawEdge(edge, path, arrow, labelX, labelY, false);
    }

    for (let index = 0; index < positions.length; index++) {
        const { x, y } = positions[index];
        if (index <= graph.end) drawBoundary(index, graph.end, x, y);
        else svg.append(element("circle", { cx: x, cy: y, r: 4, class: "intermediate-node" }));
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
        const graph = buildGraph(answer.value.trim(), dictionary, mode);
        game = new TypingSearch(graph);
        typed = "";
        missCount = 0;
        status.textContent = "入力待ち";
        status.removeAttribute("data-result");
        error.hidden = true;
        answer.removeAttribute("aria-invalid");
        input.readOnly = false;
        if (mode === "multi") drawMultiGraph(graph);
        else drawCharacterGraph(graph);
        svg.parentElement.scrollTo(0, 0);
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
