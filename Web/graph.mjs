export function buildGraph(answer, dictionary) {
    const kana = Array.from(answer);
    const outgoing = Array.from({ length: kana.length + 1 }, () => []);
    const edges = [];
    for (let from = kana.length - 1; from >= 0; from--) {
        for (let to = from + 1; to <= kana.length; to++) {
            if (to !== kana.length && outgoing[to].length === 0) continue;
            const segment = kana.slice(from, to).join("");
            const words = Object.hasOwn(dictionary, segment) ? dictionary[segment] : [];
            if (!words.length) continue;
            const edge = { id: edges.length, from, to, segment, words };
            edges.push(edge);
            outgoing[from].push(edge);
        }
    }
    if (!outgoing[0].length) throw new Error("このお題はローマ字に変換できません");
    return { kana, outgoing, edges, end: kana.length };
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
