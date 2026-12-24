export function buildGraph(answer, dictionary, mode = "multi") {
    const kana = Array.from(answer);
    const end = kana.length;
    const nodes = Array.from({ length: end + 1 }, (_, offset) => ({ offset, depth: 0 }));
    const outgoing = nodes.map(() => []);
    const edges = [];
    const intermediates = new Map();

    function addEdge(from, to, segment, words) {
        const edge = { id: edges.length, from, to, segment, words };
        edges.push(edge);
        outgoing[from].push(edge);
    }

    function addPath(from, to, segment, word) {
        let current = from;
        for (let index = 0; index < word.length - 1; index++) {
            const key = word[index];
            const transition = current + ":" + key;
            let next = intermediates.get(transition);
            if (next === undefined) {
                next = nodes.length;
                nodes.push({ offset: from, depth: index + 1 });
                outgoing.push([]);
                addEdge(current, next, "", [key]);
                if (mode === "shared") intermediates.set(transition, next);
            }
            current = next;
        }
        addEdge(current, to, segment, [word.at(-1)]);
    }

    for (let from = end - 1; from >= 0; from--) {
        for (let to = from + 1; to <= end; to++) {
            if (to !== end && outgoing[to].length === 0) continue;
            const segment = kana.slice(from, to).join("");
            const words = Object.hasOwn(dictionary, segment) ? dictionary[segment].filter(Boolean) : [];
            if (!words.length) continue;
            if (mode === "multi") {
                addEdge(from, to, segment, words);
            } else {
                for (const word of words) addPath(from, to, segment, word);
            }
        }
    }

    if (!outgoing[0].length) throw new Error("このお題はローマ字に変換できません");
    return { kana, nodes, outgoing, edges, end };
}

export class TypingSearch {
    constructor(graph) {
        this.graph = graph;
        this.pending = this.candidatesAt(0, new Set());
        this.finished = false;
    }

    candidatesAt(node, passed) {
        return this.graph.outgoing[node].flatMap(edge =>
            edge.words.map(word => ({ edge, word, index: 0, passed })));
    }

    input(key) {
        if (this.finished) return "completed";
        const next = new Map();
        const completed = new Set();
        for (const state of this.pending) {
            if (state.word[state.index] !== key) continue;
            const index = state.index + 1;
            if (index < state.word.length) {
                addCandidate(next, { ...state, index });
                continue;
            }
            const passed = new Set([...state.passed, state.edge.id]);
            if (state.edge.to === this.graph.end) {
                for (const id of passed) completed.add(id);
                continue;
            }
            for (const candidate of this.candidatesAt(state.edge.to, passed))
                addCandidate(next, candidate);
        }
        if (completed.size > 0) {
            this.finished = true;
            this.completed = completed;
            this.pending = [];
            return "completed";
        }
        if (!next.size) return "miss";
        this.pending = [...next.values()];
        return "accepted";
    }

    snapshot() {
        const passed = new Set(this.completed);
        const current = new Map();
        const ahead = new Set();
        const visited = new Set();
        const visit = (node) => {
            if (visited.has(node)) return;
            visited.add(node);
            for (const edge of this.graph.outgoing[node]) {
                ahead.add(edge.id);
                visit(edge.to);
            }
        };
        for (const state of this.pending) {
            for (const id of state.passed) passed.add(id);
            if (!current.has(state.edge.id)) current.set(state.edge.id, new Set());
            current.get(state.edge.id).add(state.word);
            visit(state.edge.to);
        }
        return { passed, current, ahead };
    }
}

function addCandidate(candidates, candidate) {
    const key = JSON.stringify([candidate.edge.id, candidate.word, candidate.index]);
    if (!candidates.has(key)) {
        candidates.set(key, candidate);
        return;
    }
    const previous = candidates.get(key);
    previous.passed = new Set([...previous.passed, ...candidate.passed]);
}
