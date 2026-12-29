"""Order the published movie discrepancies by game, field and actor pool."""
import argparse
from collections import Counter, defaultdict
import csv
from dataclasses import dataclass
from pathlib import Path

PARITY = Path(__file__).resolve().parents[2] / "docs/parity"
SOURCE = PARITY / "handoff-2026-12-27"
OUTPUT = PARITY / "cloud-reviews/movie-followup.md"
RESET_STATES = 7601  # Only the separate reset recording in movies.md.
SIX = {"position", "velocity", "camera", "controllerFamily", "image", "imageTimer"}
COMBINED = "motionCameraHealthRng"
POOLS = {
    "X1": set("enemy shot child item effect event".split()),
    "X2": set("pool0AE8 pool0B48 pool0CC8 enemy weapon projectile stage effect event".split()),
}
POOLS["X3"] = POOLS["X2"]
LINKS = ("matched", "unlinked", "ambiguous", "unmappedSelector", "selectorMismatch")
NEXT = {
    "X1": (
        "A [verificação posterior de Penguin](../x1-penguin-end-boundary.md#continuous-ending) cobre "
        "as 839 amostras do final da fase, inclusive a pausa em 286 e a troca de checkpoint em 810. "
        "Dois percursos contínuos conferem movimento, câmera, vida, checkpoint, contadores e RNG em "
        "3.830 e 5.413 amostras. A cápsula tem um teste separado com 662 entradas reconstruídas. "
        "Os [testes da arma](../x1-penguin-end-boundary.md#buster-and-blink-clocks) conferem os "
        "contadores e a paleta nas 10.853 amostras desses três percursos, inclusive na entrada da "
        "Ride Armor, no gelo e durante a proteção após o dano. Ainda faltam registros de atores, "
        "efeitos e a comparação visual. Os números da tabela continuam sendo os da medição de 27 de dezembro.\n\n"
        "O [teste de Kuwanger](x1-port-replay.md) confirma a câmera e os limites em Iceless e no "
        "percurso das paredes com três inimigos já derrotados. As duas entradas da cápsula também "
        "preservam os quatro limites em 5.312 amostras. A rota isolada da cápsula identifica todas as 9.916 ocupações "
        "e confere 65.336 campos dos objetos. Após a saída, o teste segue o mesmo endereço até a vitória. "
        "A reserva da Ride Armor completa os 11.262 registros ocupados do grupo de inimigos. "
        "O temporizador de invencibilidade coincide nas 3.689 amostras comparáveis, inclusive ao desembarcar. "
        "A propriedade de Shotgun Ice e o brilho coincidem até a última amostra da vitória. "
        "As 210 diferenças globais restantes nesse percurso são do estado próprio de X na armadura. "
        "As [duas portas](x1-port-replay.md#eventos-das-portas) preservam os controles de câmera e as reservas de gráficos. "
        "Os 6.569 registros de eventos e os 32.122 campos comparáveis coincidem. "
        "As [portas e os itens](x1-port-replay.md#portas-no-grupo-de-itens) têm 2.825 ocupações identificadas, com 19.319 campos iguais. "
        "Conferir a alavanca de Penguin, os projéteis e os efeitos."
    ),
    "X2": "Comparar a primeira mudança de imagem de Burner com Neon. Inspecionar as outras entradas de Moth e a primeira chamada de Stag com os mesmos controles de pausa, fila e câmera.",
    "X3": (
        "O [teste de Frost Shield](../x3-frost-shield-boundary.md#two-shots-with-the-camera-and-actors-running) "
        "confere a câmera e os dois disparos até 733. O controle com os atores da sala ainda adianta "
        "o segundo tiro em 734. A plataforma de Gravity Well ocupa o primeiro espaço de inimigo mesmo "
        "fora da tela. O leitor agora compara sua posição e velocidade. As tabelas mantêm a contagem "
        "histórica anterior a essa mudança.\n\n"
        "Comparar as interrupções na abertura e na subida de Catfish com Frost Shield. Verificar a ação "
        "bruta separadamente quando os seis campos já coincidem."
    ),
}


def read(name):
    with (SOURCE / (name + ".csv")).open(encoding="utf-8", newline="") as source:
        return list(csv.DictReader(source))


@dataclass
class Scene:
    stage: str
    checkpoint: int
    states: int
    six: bool
    prefix: int
    difference: tuple | None
    gap: tuple | None
    pools: dict

    @property
    def matched(self):
        return sum(r["matched"] for r in self.pools.values())

    @property
    def occupied(self):
        return sum(r["occupied"] for r in self.pools.values())


def first(events):
    if not events:
        return None
    frame = min(events)
    return frame, tuple(sorted(events[frame]))


def review(metrics, actors):
    """One record per measured start. No per-frame simulation is implied."""
    groups = {}
    for table, column in ((metrics, "field"), (actors, "pool")):
        for row in table:
            movie, key = row["movie"], row[column]
            scope = (row["stage"], int(row["checkpoint"]), int(row["states"]))
            identity, fields, pools = groups.setdefault(movie, (scope, {}, {}))
            dest = fields if column == "field" else pools
            if identity != scope or not key or key in dest or scope[2] <= 0:
                raise ValueError(f"Inconsistent or duplicate {column} in {movie} ({key})")
            dest[key] = row
    results = {}
    schemas = {}
    for name, ((stage, checkpoint, size), fields, pools) in groups.items():
        game = stage[:2]
        if (game not in POOLS or pools.keys() != POOLS[game] or not SIX <= fields.keys()
                or len(fields) != (52 if game == "X1" else 44)
                or schemas.setdefault(game, set(fields)) != fields.keys()):
            raise ValueError(f"Incomplete fields or actor pools in {name}")
        different, gaps = defaultdict(list), defaultdict(list)
        prefix = size
        for field, r in fields.items():
            counts = [int(r[k]) for k in ("equal", "different", "unavailable")]
            if min(counts) < 0 or sum(counts) != size:
                raise ValueError(f"Observation count mismatch in {name}, {field}")
            starts = set()
            for total, key, events in ((counts[1], "first_difference", different),
                                       (counts[2], "first_unavailable", gaps)):
                if bool(total) != bool(r[key]) or total and not 0 <= int(r[key]) <= size - total:
                    raise ValueError(f"Invalid {key} in {name}, {field}")
                if not total:
                    continue
                start = int(r[key])
                if start in starts:
                    raise ValueError(f"Conflicting observations in {name}, {field}")
                starts.add(start)
                if field in SIX:
                    prefix = min(prefix, start)
                # The summary combines other fields. A field unavailable
                # for every observation cannot date a change in coverage.
                if field != COMBINED and (events is different or total < size):
                    events[start].append(field)
            if starts and min(starts) > counts[0]:
                raise ValueError(f"Insufficient equal observations in {name}, {field}")
        counts = {}
        for pool, row in pools.items():
            labels = ("matchedHidden", "matchedLogical", "matchedPending")
            c = {k: int(row[k]) for k in (*LINKS, *labels, "occupied", "emptyLinked")}
            if (min(c.values()) < 0 or sum(c[k] for k in LINKS) != c["occupied"]
                    or any(c[k] > c["matched"] for k in labels)):
                raise ValueError(f"Broken correspondence counts in {name}, {pool}")
            counts[pool] = c
        complete = all(int(fields[f]["equal"]) == size for f in SIX)
        results[name] = Scene(stage, checkpoint, size, complete, prefix, first(different), first(gaps), counts)
    if len(results) != 38 or sum(s.states for s in results.values()) != 75425:
        raise ValueError("Unexpected December movie inventory")
    return results


def render(records):
    lines = [
        "# Próximas comparações por gravação", "",
        "A medição de [27 de dezembro](../handoff-2026-12-27/movies.md) cobre 75.425 dos 83.026 estados previstos. "
        "Duas execuções de [Chop Register Floor Travel With CSG desde o reset](../x2-opening-entry.md#power-on-reference-on-linux-29-december) "
        "confirmaram as 7.601 amostras de memória e os 43 sinais de lag no BSNES. Falta conectar esse início ao XSharp. "
        "As tabelas preservam os resultados de `d3ac06b8`.", "",
        "O primeiro desvio inclui todos os campos individuais empatados no menor índice de diferença. "
        "A primeira lacuna considera apenas campos com pelo menos uma observação disponível. "
        "O índice zero representa o estado inicial. Um traço indica ausência de ocorrência nessa categoria.", "",
        "A coluna **Seis campos** conta os estados consecutivos desde o início com posição, velocidade, câmera, "
        "família da ação, imagem e contador de imagem iguais. A contagem para na primeira diferença ou leitura "
        "indisponível. O denominador é o total de estados da gravação. Outros campos de "
        "[metrics.csv](../handoff-2026-12-27/metrics.csv) podem divergir mesmo com esses seis completos. "
        "Nenhum resultado desta tabela certifica a cena inteira.", "",
        "A última coluna identifica o grupo com mais registros ocupados sem correspondência única do tipo "
        "esperado em [actors.csv](../handoff-2026-12-27/actors.csv). Cada registro é contado por quadro. "
        "Os vínculos ocultos, lógicos e pendentes já participam dos totais. Os vínculos com posições vazias "
        "ficam separados. Um vínculo ainda requer a comparação das propriedades do ator.", "",
    ]

    def event(pair):
        return "—" if not pair else f"{pair[0]} ({', '.join(pair[1])})"

    for game in POOLS:
        group = {k: v for k, v in records.items() if v.stage.startswith(game)}
        lines.extend([f"## {game}", "", NEXT[game], "",
                      f"Os seis campos coincidem em {sum(s.six for s in group.values())} de {len(group)} gravações.", "",
                      "| Gravação | Fase e ponto | Seis campos | Primeiro desvio | Primeira lacuna | Grupo a verificar |",
                      "| --- | --- | --- | --- | --- | --- |"])
        totals = defaultdict(Counter)
        gaps = []
        for name, scene in sorted(group.items()):
            for pool, c in scene.pools.items():
                totals[pool].update(c)
            missing = {k: c["occupied"] - c["matched"] for k, c in scene.pools.items()}
            peak = max(missing.values())
            pools = ", ".join(sorted(k for k, n in missing.items() if n == peak))
            focus = f"{pools} ({peak})" if peak else "—"
            label = name.removesuffix(".bk2")
            gap = "—"
            if scene.gap:
                gap = str(scene.gap[0])
                gaps.append(f"- **{label}** — {event(scene.gap)}")
            lines.append(f"| {label} | {scene.stage}, {scene.checkpoint} | "
                         f"{scene.prefix}/{scene.states} | {event(scene.difference)} | {gap} | {focus} |")
        lines.extend(["", "<details>", "<summary>Campos ausentes na primeira lacuna de cada gravação</summary>",
                      "", *gaps, "", "</details>"])
        lines.extend(["", "| Grupo | Ocupados | Vinculados | Sem vínculo | Ambíguos | Sem definição | Tipo distinto | Vazios com vínculo |",
                      "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"])
        for name, values in sorted(totals.items(), key=lambda e: (e[1]["matched"] - e[1]["occupied"], e[0])):
            lines.append(f"| {name} | " + " | ".join(str(values[key]) for key in ("occupied", *LINKS, "emptyLinked")) + " |")
        lines.append("")
    lines.extend(["Confira com `python3 -B tools/parity/movie_followup.py`. Use `--write` para regenerar a partir das duas tabelas históricas.", ""])
    return "\n".join(lines)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    report = render(review(read("metrics"), read("actors")))
    if args.write:
        OUTPUT.write_text(report, encoding="utf-8", newline="\n")
    elif OUTPUT.read_text(encoding="utf-8") != report:
        raise SystemExit("Stale movie follow-up report")
