"""Build the handoff from the checked range, instruction and assignment ledgers."""
import argparse
from collections import Counter
import json

import annotated_routines as asm


PARITY = asm.ROOT/"docs/parity"
DEST = PARITY/"cloud-reviews"
GAMES = ("X1", "X2", "X3")
REVISIONS = {"X1": "449a00631208fbcc8d58209e66d0d488674b7fb1",
             "X2": "637079014421563283cded6aeaa0604597b2e33c",
             "X3": "b226f7ec59283b05c1e276e2f433893f45027cac"}


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def require(condition, reason):
    if not condition:
        raise ValueError(reason)


def number(n):
    return f"{n:,}".replace(",", ".")


def share(n, total):
    return f"{100*n/total:.3f}%".replace(".", ",")


def ratio(n, d):
    return f"{number(n)}/{number(d)}"


def title(s):
    return " ".join(s.split()).replace("|", "&#124;").replace("[", "&#91;").replace("]", "&#93;")


def ledgers():
    return tuple(read(DEST/(k+".json")) for k in ("status", "frontier", "execution"))


def verify(ledger, frontier, execution):
    summary = ledger["games"]
    require(all(set(d["games"]) == set(GAMES) for d in (ledger, frontier, execution)), "Wrong game set")
    require(sum(r["baseDocuments"] for r in summary.values()) == 961, "Different baseline")
    expected = {"reuse": 8, "extend": 1, "new": 32}
    require(Counter(r["decision"] for r in ledger["assignments"]) == expected, "Changed assignment history")
    require(all(r["tests"] and not r["missing"] and r["examples"] for r in ledger["assignments"]),
            "Original review no longer supported")
    require(execution["tests"] == ledger["probeTests"]+frontier["probeTests"], "Wrong number of probes")
    for g in GAMES:
        s, f, e = [d["games"][g] for d in (ledger, frontier, execution)]
        require(s["sha1"] == f["sha1"] == e["romSha1"] == REVISIONS[g], "Wrong USA revision")
        t = f["totals"]
        require(s["romBytes"] == f["romBytes"] == sum(t.values()) and
                s["documentedBytes"] == t["instructions"]+t["otherDocumented"] and
                s["localBytes"] == s["documentedBytes"]+t["localOnly"] and
                s["localBytes"]+t["unaccounted"] == s["romBytes"], "Overlapping byte counts")
        survey = f["gapSurvey"]
        require(survey["uniformBytes"]+survey["remainingBytes"] == t["unaccounted"], "Incomplete gap inventory")
        require(0 <= e["matchingWidths"] <= e["reached"] <= e["instructions"] == s["instructionStarts"]
                and 0 <= e["bothDirections"] <= e["observed"] <= e["conditionals"]
                and e["observed"]-e["bothDirections"] == len(e["partialBranches"]), "Bad execution counts")
        require(s["directTargets"]-s["targetsWithListing"] == s["unresolvedTargets"] ==
                len(f["directGaps"]), "Different direct target counts")
        require(s["entriesReached"] == s["assignments"] and not s["casesWithLocalGaps"], "Missing entry")
    return summary


def entries(g, source, execution, assigned):
    """Keep the per-note totals separate. Multiple reviews can own the same instruction."""
    rows = []
    seen = set()
    for p in sorted(source.glob(g.lower()+"-*.json")):
        n = read(p)
        key = n["id"]
        require(n["game"] == g and key == p.stem and key not in seen, f"Wrong review identity in {p.name}")
        seen.add(key)
        page = PARITY/"native-code"/g.lower()/(key+".md")
        require(page.is_file() and "## Open questions" in page.read_text(encoding="utf-8-sig"),
                "Missing listing or open questions for "+key)
        first = int(n["blocks"][0]["at"], 16)
        r = execution["reviews"].get(key)
        rows.append((first, key, title(n["title"]), len(n["gaps"]), r, assigned[key]))
    require(set(execution["reviews"]) <= seen and set(k for k in assigned if k.startswith(g.lower()+"-")) <= seen,
            "Missing owner")
    return sorted(rows)


def routine_page(g, rows):
    low = g.lower()
    amount = sum(n for _, _, _, n, _, _ in rows)
    lines = [
        f"# {g} · Rotinas, testes e limites",
        "",
        f"[Voltar ao balanço](research-handoff.md) · {number(len(rows))} fichas · "
        f"{number(amount)} observações nas seções de questões abertas.",
        "",
        "A primeira coluna liga o primeiro bloco listado ao assembly comentado.",
        "O arquivo usa a ROM sem cabeçalho de copiador. O endereço de execução",
        "pode apontar para WRAM quando a rotina é copiada no início do jogo.",
        "O número de entradas inclui a fila original e as sondagens posteriores.",
        "Uma rotina pode ser alcançada como dependência sem ter entrada própria.",
        "",
        "As frações indicam inícios executados sobre inícios anotados e desvios",
        "vistos nos dois sentidos sobre desvios condicionais. Um traço indica",
        "ausência de execução atribuída na tabela. Cada link em Limites leva",
        "às ressalvas da ficha, que podem incluir resultados negativos, condições",
        "fornecidas ou hipóteses. Uma ressalva não equivale a um defeito.",
        "Há blocos compartilhados, por isso somar as linhas duplicaria instruções.",
        "",
        f"Consulte também [despacho](../native-dispatch/{low}.md), [eventos](../native-placements/{low}.md),",
        f"[chamadas](../native-code/{low}-calls.md) e [lacunas por banco](banks.md#{low}).",
    ]
    previous = None
    for at, key, heading, count, measured, direct in rows:
        bank = at >> 16
        if bank != previous:
            previous = bank
            lines += ["", f"## Banco {bank:02X}", "",
                      "| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |",
                      "| --- | --- | --- | ---: | ---: | ---: | ---: |"]
        file = f"../native-code/{low}/{key}.md"
        starts = branches = "—"
        if measured:
            starts = ratio(measured["reached"], measured["instructions"])
            branches = ratio(measured["bothDirections"], measured["conditionals"]) if measured["conditionals"] else "n/a"
        lines.append(f"| [`{asm.label(at)}`]({file}) | `{asm.offset(at):06X}` | {heading} | {direct} | "
                     f"{starts} | {branches} | [{count}]({file}#open-questions) |")
    return "\n".join(lines)+"\n"


def studies():
    linked = []
    for p in sorted(PARITY.glob("native-*/README.md")):
        first = p.read_text(encoding="utf-8-sig").splitlines()[0]
        require(first.startswith("# "), "Expected study heading at "+p.parent.name)
        linked.append((title(first[2:]), p.parent.name))
    lines = [
        "# Cadernos de pesquisa",
        "",
        f"[Voltar ao balanço](research-handoff.md) · {len(linked)} cadernos em `docs/parity/native-*`.",
        "",
        "Cada título abre o relatório com o escopo e a reprodução da análise.",
        "Alguns estudos tratam dos três jogos. Os nomes das pastas são as",
        "chaves de busca no XSharp e na cópia do HunterBaseStudio.",
        "",
        "| Pasta | Estudo |",
        "| --- | --- |",
    ]
    lines.extend(f"| `{name}` | [{heading}](../{name}/README.md) |" for heading, name in linked)
    lines += ["", "## Observações do emulador", ""]
    for p in sorted(DEST.glob("linux-*.md")):
        first = p.read_text(encoding="utf-8-sig").splitlines()[0]
        lines.append(f"- [{title(first.lstrip('# '))}]({p.name})")
    lines += ["- [Água de X2 na fase 03](engine-replies.md#x2-stage-03-water-in-the-recorded-scene) · "
              "[medições de camadas](linux-x2-water.json)",
              "- [Verificações de 60 quadros](engine-replies.md#linux-reproduction-check-december-26)",
              "- [Execuções até o último comando](engine-replies.md#full-length-linux-recordings-december-26)",
              "- [Resultados e pendências encaminhados à engine](engine-replies.md)", ""]
    return "\n".join(lines)


def index_counts(study):
    text = (PARITY/study/"README.md").read_text(encoding="utf-8-sig")
    rows = {}
    for g in GAMES:
        row, = (line for line in text.splitlines() if line.startswith(f"| [{g}]("))
        rows[g] = [c.strip() for c in row.strip("|").split("|")][1:]
    return rows


def engine_checklist():
    """Connect the immutable original cases to the Windows response at the named checkpoint."""
    checks = read(asm.SOURCE.parent/"engine_handoff_checks.json")
    record = read(DEST/"engine-findings.json")
    cases = {r["id"]: r for r in record["cases"]}
    require(len(cases) == len(record["cases"]) == len(checks) == 59 and set(cases) == set(checks),
            "The historical controller checklist changed")
    require(record["revisions"] == REVISIONS, "Unexpected controller test revision")
    findings = (DEST/"engine-findings.md").read_text(encoding="utf-8-sig")
    feedback = (DEST/"engine-feedback.md").read_text(encoding="utf-8-sig")
    start = "## Local results through research commit `21134b24`"
    require(start in feedback, "Missing historical Windows section")
    block = feedback.split(start, 1)[1].split("\n## ", 1)[0]
    replies = {}
    for line in block.splitlines():
        if not line.startswith("| "):
            continue
        cell, result = line.split("|")[1:3]
        if cell.strip() in ("Cases in the report", "---"):
            continue
        for key in cell.split(","):
            key = key.strip()
            require(key in cases and key not in replies and result.strip(), "Unrecognized Windows case "+key)
            replies[key] = result.strip()
    waiting = {k for k, v in replies.items() if "checks are in progress" in v}
    postponed = {k for k, v in replies.items() if "Retained for the later" in v}
    unlisted = set(cases)-replies.keys()
    require(waiting == {"crab-line", "sigma-virus-handoff"} and postponed == {"rescue-pool"}
            and unlisted == {"wire-links", "rideroid-edges", "officer-exit"}, "Recheck the Windows table")
    related = {
        "wire-links": "native-wire-handoff", "rideroid-edges": "native-rideroid-contact",
        "officer-exit": "native-officer-retreat", "crab-line": "native-crab-waterline",
        "rescue-pool": "native-event-gates", "chain-reflect": "native-contact-revisions",
    }
    lines = [
        "# Lista de verificações da engine",
        "",
        f"[Balanço da pesquisa](research-handoff.md) · {len(cases)} casos de [engine-findings.json](engine-findings.json)",
        f"na revisão `{record['checkout']}`. O link de cada caso leva ao cenário",
        "original, à primeira diferença observada e aos limites do teste.",
        "",
        "A coluna Windows reflete somente a [tabela até o commit 21134b24](engine-feedback.md#local-results-through-research-commit-21134b24).",
        f"Dos {len(replies)} casos citados, {len(replies)-len(waiting)-len(postponed)} têm resultado informado,",
        f"{len(waiting)} estavam em verificação e {len(postponed)} foi adiado. Há {len(unlisted)} sem menção nessa tabela.",
        "Os seis casos abaixo merecem conferência de estado no checkout local.",
        "Uma medição histórica pode estar superada. Ausência de resposta não",
        "demonstra uma falha e um resultado comunicado não certifica a cena.",
        "Consulte também as [respostas posteriores](engine-replies.md).",
        "",
    ]
    for name, keys in (
        ("Conferir a situação local", unlisted | waiting | postponed),
        ("Resultados informados pelo Windows", set(replies)-waiting-postponed),
    ):
        lines += ["## "+name, "", "| Caso | Jogo | Windows | Verificação ao repetir | Evidência |",
                  "| --- | --- | --- | --- | --- |"]
        for k, entry in cases.items():
            if k not in keys:
                continue
            require(f'<a id="{k}"></a>' in findings, "Missing historical anchor "+k)
            note = entry["evidence"]
            require((PARITY/note).is_file() and checks[k].strip() and "|" not in checks[k], "Missing evidence "+k)
            status = ("Sem menção" if k in unlisted else "Em verificação" if k in waiting
                      else "Adiado" if k in postponed else "Informado")
            more = f" · [estudo](../{related[k]}/README.md)" if k in related else ""
            if k in related:
                require((PARITY/related[k]/"README.md").is_file(), "Missing later study "+k)
            lines.append(f"| [`{k}`](engine-findings.md#{k}) | {entry['game']} | {status} | {checks[k]} | "
                         f"[fonte](../{note}){more} |")
        lines.append("")
    lines += [
        "## Quatro perguntas posteriores",
        "",
        "1. A [drenagem de X3/04](linux-x3-drain.md) foi medida com variações",
        "   de fase, carga dos atores e transferências. Manter os limites",
        "   observados no modo de vídeo e no núcleo indicados no ensaio.",
        "2. A [revanche de X2/12](linux-x2-rematch.md) registra a atribuição",
        "   da sala, os dois transportadores e a primeira leitura da altura.",
        "3. O [primeiro plano de X3/04](linux-x3-foreground.md) isola o evento",
        "   da família 2, a prioridade dos objetos e a porta superior.",
        "4. O [estudo de X1/02 e X1/11](linux-x1-pools.md) separa a superfície",
        "   dos efeitos de objetos e da composição de camadas. Confira a",
        "   [revisão dos recursos ativos](linux-x1-light.md#scope-correction).",
        "",
        "Essas quatro perguntas receberam medições na pesquisa. A validação",
        "na engine segue o escopo descrito em cada resposta.",
        "",
    ]
    return "\n".join(lines)


def overview(ledger, frontier, execution, rows):
    summary = verify(ledger, frontier, execution)
    totals = Counter()
    for s in summary.values():
        totals.update({k: v for k, v in s.items() if type(v) is int})
    dispatch = index_counts("native-dispatch")
    placement = index_counts("native-placements")
    tasks = frontier["followUps"]
    lines = [
        "# Engenharia reversa de Mega Man X, X2 e X3 para SNES",
        "",
        "## Tarefa Cloud já iniciada",
        "",
        "Em 31/12/2026 houve nova passagem de trabalho entre contas. **Antes de",
        "retomar a meta da trilogia, consulte a nota atual da implementação em",
        "`origin/master`.** Ela preserva os casos B e P, o resultado por lote,",
        "os testes que reproduzem os desvios e o próximo passo. A cópia no disco",
        "pode anteceder as correções do motor.",
        "",
        "```sh",
        "git status -sb",
        "git fetch --no-tags origin master:refs/remotes/origin/master",
        "# No clone do XSharp",
        "git show origin/master:docs/parity/cloud-reviews/RETOMADA.md",
        "# No clone do HunterBaseStudio, use o caminho do espelho",
        "git show origin/master:docs/research/xsharp/parity/cloud-reviews/RETOMADA.md",
        "```",
        "",
        "Para investigação da CPU, use `research/snes-trilogy-native-routines`.",
        "Para alterações do motor, use uma árvore de trabalho separada baseada",
        "na entrega atual. A solicitação ENG-20261231-01 já foi atendida.",
        "Preserve as alterações locais e confira as [respostas](engine-replies.md)",
        "antes de repetir uma análise. Os registros abaixo são históricos.",
        "",
        "## Ponto de retomada",
        "",
        "A pesquisa foi retomada em 31 de dezembro de 2026 a partir de 1.873 fichas",
        "nos pontos de pausa `ae784b3de` do XSharp e `cfac696` do HunterBaseStudio.",
        "Acompanhe `research/snes-trilogy-native-routines` nos dois projetos.",
        "A entrega de 27 de dezembro tinha 1.766 fichas e foi integrada à `master`",
        "em `b92b4c05` e `dfcf7459`. A pesquisa de 29 de dezembro ampliou essa base.",
        "O registro da equipe de implementação em `12d90e3ea` já inclui a pesquisa",
        "até `ac09097fc`. As novas análises são publicadas na branch de pesquisa.",
        "No XSharp, os relatórios ficam em `docs/parity`. O HunterBaseStudio",
        "mantém a cópia em `docs/research/xsharp/parity`. Os scripts e testes ficam no XSharp.",
        "Use o [canal de comunicação entre as equipes](engine-replies.md#research-exchange)",
        "para acompanhar pedidos, confirmações de leitura e respostas.",
        "",
        f"A base de {number(totals['baseDocuments'])} análises chegou a **{number(totals['documents'])} fichas**",
        f"({number(totals['documents']-totals['baseDocuments'])} a mais). Foram verificadas as faixas históricas",
        "e as 41 decisões da fila original. Das nove entradas que já tinham uma ficha,",
        "oito foram reaproveitadas e uma foi ampliada em X2, em `08:A4D0`.",
        "As outras 32 ganharam análises próprias. Os 80 exemplos de chamadas,",
        f"os {ledger['probeTests']} testes e as condições de entrada constam na [fila original](status.md).",
        "",
        f"Os [testes posteriores](follow-ups.md) verificam **{number(len(tasks))} entradas**",
        f"com {number(frontier['probeTests'])} métodos. As contagens de entradas, fichas, testes e",
        "cenários têm unidades diferentes. Um teste pode alcançar várias rotinas.",
        "Uma única instrução também pode aparecer em mais de uma ficha.",
        "",
        "## Panorama por revisão",
        "",
        "| Jogo e índice | SHA-1 da ROM USA sem cabeçalho | Fichas iniciais → atuais | Fila inicial | Entradas posteriores |",
        "| --- | --- | ---: | ---: | ---: |",
    ]
    for g, s in summary.items():
        extra = sum(r["game"] == g for r in tasks)
        lines.append(f"| [{g}](routine-index-{g.lower()}.md) | `{s['sha1']}` | "
                     f"{s['baseDocuments']} → {s['documents']} | {ratio(s['entriesReached'],s['assignments'])} | "
                     f"{number(extra)} |")
    lines += [
        "",
        "### Bytes",
        "",
        "Cada posição do arquivo entra uma única vez na união das faixas verificadas.",
        "Há código, tabelas, descritores e dados de função ainda desconhecida.",
        "A coluna adicional contém somente evidência de testes e catálogos fora da",
        "união documental. As duas últimas colunas subdividem o que falta depois dela.",
        "Uma repetição pode ser preenchimento. O padrão sozinho não o comprova.",
        "",
        "| Jogo | Bytes documentados / tamanho | Parcela | Adicionais | Sem evidência | Repetidos | Outros |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    uniform = sum(r["gapSurvey"]["uniformBytes"] for r in frontier["games"].values())
    for g, s in [*summary.items(), ("Total", totals)]:
        doc, local, size = s["documentedBytes"], s["localBytes"], s["romBytes"]
        run = uniform if g == "Total" else frontier["games"][g]["gapSurvey"]["uniformBytes"]
        lines.append(f"| {g} | {ratio(doc,size)} | {share(doc,size)} | {number(local-doc)} | "
                     f"{number(size-local)} | {number(run)} | {number(size-local-run)} |")
    lines += [
        "",
        "Os [mapas de bancos](banks.md) e [intervalos sem explicação](gaps.md)",
        "mostram a distribuição. O campo `gapSurvey` de [frontier.json](frontier.json)",
        "inclui todas as faixas, com deslocamentos e comprimentos. A [cobertura geral](../../reverse-engineering-coverage.md)",
        "detalha as classes de dados e os limites de cada contagem.",
        "",
        "### Compreensão das rotinas",
        "",
        "As fichas registram instruções comentadas, endereços, larguras M/X,",
        "registradores, flags, campos, ponteiros, estados, tempos, dependências",
        "e dúvidas conforme a evidência de cada rotina. Não há um denominador",
        "confiável para medir toda a semântica dos jogos em porcentagem.",
        "Os números abaixo medem trechos anotados que os testes executaram.",
        "",
        "| Jogo | Inícios alcançados / anotados | Com larguras confirmadas | Desvios com ambos os resultados / total | Só um resultado | Nenhum resultado |",
        "| --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, e in execution["games"].items():
        lines.append(f"| {g} | {ratio(e['reached'],e['instructions'])} | {number(e['matchingWidths'])} | "
                     f"{ratio(e['bothDirections'],e['conditionals'])} | {number(len(e['partialBranches']))} | "
                     f"{number(e['conditionals']-e['observed'])} |")
    lines += [
        "",
        "O [registro de execução](execution.md) exige os bytes e o tamanho corretos.",
        "Uma execução com entrada fornecida pode alcançar código ausente no fluxo",
        "normal. Testar os dois sentidos de um desvio não demonstra a interpretação",
        "de todos os campos. Cada índice por jogo aponta para os limites de cada ficha.",
        "",
        "| Jogo | Destinos ligados / distintos no despacho | Registros de fase | Ponteiros descritos | Campos descritos | Cenas integrais certificadas |",
        "| --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, s in summary.items():
        targets, linked = dispatch[g][-2:]
        lines.append(f"| {g} | {linked}/{targets} | {placement[g][-1].replace(',', '.')} | "
                     f"{number(s['pointerSites'])} | {number(s['fieldDescriptions'])} | {s['registeredScenes']} |")
    lines += [
        "",
        "O [despacho](../native-dispatch/README.md) une os seletores indexados",
        "a instruções válidas. Os [eventos das fases](../native-placements/README.md)",
        "registram as colocações. Ambos exigem evidência adicional para afirmar que",
        "um ator aparece numa rota comum ou se comporta como no XSharp.",
        "",
        "### Paridade de comportamento",
        "",
        "Os [casos controlados](engine-findings.md) e os [testes em várias revisões](../native-managed-replay/README.md)",
        "comparam campos específicos. A homologação de uma cena exige todos os",
        "quadros desde o estado inicial, o jogador, a câmera e todas as entidades,",
        "inclusive as invisíveis e lógicas. O registro oficial está em",
        "`docs/parity/verified-movies.json` no XSharp. Reproduzir um filme no",
        "emulador ou acertar uma trajetória parcial não equivale a essa homologação.",
        "",
        "## Pendências calculadas",
        "",
        "| Jogo | Inícios sem execução | Larguras a rever | Destinos diretos sem ficha | Sucessores possíveis | Entradas posteriores com lacuna local | Fichas sem execução atribuída |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, e in execution["games"].items():
        gap = frontier["games"][g]
        missing = sum(r["game"] == g and bool(r["missing"]) for r in tasks)
        untouched = sum(not r[4] or not r[4]["reached"] for r in rows[g])
        lines.append(f"| {g} | {number(e['instructions']-e['reached'])} | {number(e['reached']-e['matchingWidths'])} | "
                     f"{len(gap['directGaps'])} | {len(gap['possibleSuccessors'])} | {missing} | {untouched} |")
    lines += [
        "",
        "1. Consulte [X1](routine-index-x1.md), [X2](routine-index-x2.md) e",
        "   [X3](routine-index-x3.md). O link de cada limite abre `Open questions`",
        "   na ficha mantida junto ao assembly. As seções incluem também hipóteses",
        "   e controles negativos. Leia as evidências mais recentes antes de repetir um caso.",
        "2. Os [destinos em aberto](frontier.md) separam chamadas comprovadas de",
        "   possíveis continuações. Em [frontier.json](frontier.json), use `directGaps`,",
        "   `possibleSuccessors` e o campo `missing` de cada item de `followUps`.",
        "3. Para os testes incompletos, [execution.json](execution.json) traz",
        "   `partialBranches`, `candidateRuns` e a cobertura por ficha em `reviews`.",
        "   Os itens sem teste atribuído continuam acessíveis pelos índices acima.",
        "4. Para a engine, consulte os [59 casos e suas pendências](engine-checks.md), a [lista de estudos](studies.md),",
        "   as [medições originais](engine-findings.json), o [retorno do Windows](engine-feedback.md)",
        "   e as [respostas e revisões posteriores](engine-replies.md). Uma correção",
        "   relatada em outro checkout precisa de confirmação na revisão de destino.",
        "",
    ]
    return "\n".join(lines)


PROGRESS = """## Trabalho realizado e pontos de retomada por jogo

O [catálogo dos estudos](studies.md) reúne os cadernos de análise e as
observações em emulador. Os recortes abaixo identificam os pontos mais
úteis para retomar a integração. Os números das fases e endereços seguem
a convenção hexadecimal das fichas. As visitas são contadas a partir da
condição inicial de cada teste. Uma visita a uma rotina pode ocorrer
mais de uma vez por quadro.

Os controles compilados conservam a revisão indicada em cada estudo.
O [índice do relatório em `b278f85d`](field-evidence.md) registra
os 199 casos e aponta a próxima verificação dos 49 que ainda exigem
acompanhamento segundo a classificação do relatório. Confira se
cada divergência ainda ocorre na versão em uso.
O [registro de 430 casos](field-progress.md) liga os mesmos IDs à
revisão `12d90e3ea`. A equipe atualizou P01 e P02 nas três últimas
revisões. Ver também as [59 áreas de contato](../native-contact-followup/README.md)
dos três jogos e as [leituras de fragmentos de X2](../native-x2-fragment-reads/README.md).

O [adendo de 31 de dezembro](field-addendum-2026-12-31.md)
reúne B400 a B409 e as novas verificações de B220, B227 e B275.
Na [câmera das revanches](b400-b401-rematch-camera.md), liberar
a subida da sala central em t32 e atualizar os dois limites e o
foco de Ostrich em t482. Na [pausa](b403-rematch-pause.md), ler
Start antes dos atores e testar a borda depois. O bloqueio em
$0A46 não impede a entrada. Separar as esperas de 30 e 49 quadros.

Na [sala dos oito chefes](b405-sigma-hub.md), manter o relógio das
explosões durante a fala e a saída. Na [partida](b406-sigma-departure.md),
a etapa $0C dispensa a comemoração. O controle de saída termina
na visita 65. Ao [vencer o último chefe](b405-b406-last-rematch.md),
manter o relógio e a semente aleatória. A [campanha compilada](b406-rematch-reload.md)
solicita a fase 12, ponto 1, e apaga a máscara das oito revanches.
Rever a escolha da próxima fase antes de testar a imagem carregada.

Na primeira fala de Zero, manter a [ordem de projeção](b407-zero-sigma-order.md)
em todos os 130 pontos da sobreposição. Durante o combate, comparar
o [comando emitido](b408-zero-receiver.md) inclusive no caso sem mudança
de HP. Na [abertura do piso](b409-zero-floor-bursts.md), separar as oito
explosões inferiores das quatro superiores e preservar o tremor.

Na [queda de Flame Stag](b402-stag-floor.md), separar a base da caixa
do último pixel do corpo. A folga de seis linhas já aparece no original,
nas duas salas. Na [camada de óleo de Gator](b404-gator-flash.md),
comparar a paleta recebida pelo desenho com a que ilumina o cenário.
A troca isolada do argumento resolve as 518 diferenças por fase.

Na [descida até Sigma](b275-sigma-descent.md), conferir a paleta 6 a
cada 13 visitas após a primeira escrita. O [ensaio compilado](b275-sigma-descent-host.md)
repete as 442 posições verticais do jogador e da câmera. A cor diverge
em 429 visitas. A mesma rota mede a ordem de Zero e Sigma e a ausência
das oito explosões inferiores.

### Pausa da pesquisa em 31 de dezembro

O [último retorno à equipe](engine-replies.md) registra o ponto de
retomada. No X1, conferir [o dano de Wolf Sigma](b353-wolf-damage.md)
na entrada real da luta. No X2, conferir [o custo do alarme](b227-alarm-render.md)
no dispositivo de destino e a [fila de respostas de Zero](b408-zero-receiver-host.md).
Para Gator, conferir a transferência de paleta em cada interrupção
antes de comparar as durações na tela.

Ainda faltam as duas execuções completas de pausa nas oito salas e
a verificação das cores animadas da água no ponto 1 de Bubble Crab.
No X3, a equivalência de uma gravação completa continua em aberto.
Os ensaios de fragmentos, custo do jogador e Neons abrangem
somente as janelas indicadas nas fichas.

São dez novos IDs além dos 430 históricos. As linhas e os rótulos do registro
permanecem iguais desde a atualização de 15 resultados. Das 12 mudanças entre `79557df3a` e `ce0f310a6`, dez
colocaram o link antes do resultado. Os rótulos não medem compreensão
das rotinas nem paridade da cena. As verificações de CPU abaixo usam
estados iniciais delimitados.

### Mega Man X

- **B306.** Ao [comparar o clarão do canhão e as ondas](b306-armadillo-order.md),
  conferir o evento de dano antes da atualização do chefe. Com a defesa
  ativa a 54 pixels, a vida cai para 31 e volta a 32 na mesma visita
  em ce0f310a6. A ROM preserva 32. A 55 pixels, o primeiro contato
  passa para a onda central nove visitas depois.
- **B306.** Sem melhoria do canhão, [o mesmo tiro pode ser refletido
  várias vezes](b306-armadillo-rebound.md) no controle compilado.
  A 80 pixels, o recuo é 4 pixels na ROM, 12 com carga média e 16
  com carga cheia em ce0f310a6. O leque sai na mesma atualização.
- **B306–308.** Depois do contra-ataque do Armadillo, a ROM
  [pede a mesma pose duas vezes](b306-armadillo-clock.md). A espera
  da IA coincide nos 24 casos com contra-ataque. No controle compilado
  a duração da pose fica em 19 durante 31 visitas, enquanto na ROM
  permanece em 20. Na fábrica, seguir [as duas variantes da saída](b307-factory-chute.md)
  até a compressão. A [prensa](b308-factory-press.md) restaura Y
  antes do desenho. Conferir o deslocamento de 48 pixels separado
  do ajuste de seis pixels quando há um objeto elegível sob a prensa.
- **B309.** Para os [inimigos ao lado da escada](b309-factory-colors.md),
  conferir a paleta OBJ 5 e os dois destinos de transferência.
  A leitura linear perde 290 dos 302 pontos opacos do quadro 2.
  Os seis disparos observados saem do vizinho $4C.
- **B306 e B310–317.** Em [Armored Armadillo](b306-armadillo-guard.md),
  separar o disparo detectado na guarda daquele que efetivamente
  toca o chefe. Os [seis subtipos de estilhaço](../native-code/x1/x1-pool-f3cf-22.md)
  escolhem três poses. No aeroporto, verificar [o retorno das plataformas](b310-airport-returns.md)
  e a ordem dos eventos no [embarque](b314-airport-scene.md).
- **B321–323.** Nos [dois encontros com Spark Mandrill](b321-mandrill-profile.md),
  separar o escurecimento seletivo da ROM da mistura com branco da
  engine. As duas centelhas seguem a trajetória e a animação, mas
  pedem a paleta do corpo. Conferir OBJ 6. Na derrota, registrar a
  física do jogador no momento da morte. Com a opção estrita, o corpo
  sai em u374. Com a comum, a imagem 3 continua visível.
- **B343.** Contar a partir da primeira ordem verde de Rangda.
  A [janela de dano](b343-rangda-window.md) é de 29 a 103 em ambos
  os olhos. A engine aceita de 27 a 101. Somar duas visitas à abertura
  alinha o dano e o disparo, mas o sinal de repouso ainda chega em 132.
  Na ROM, ele chega em 134. Conferir o marcador de fechamento.
- **B344.** Em [Octopus](b344-octopus-layers.md), a explosão ficou
  à frente do chefe nas 310 atualizações com ambos presentes. Na
  revanche, 16 das 24 ordens de inserção testadas podem inverter
  o par. Capturar a ordem do caso relatado e conferir a fila `$04`
  do corpo. No primeiro encontro, a fumaça deve copiar a prioridade
  de X ao nascer, assim como a explosão.
- **B345.** Na [revanche com Mammoth](b345-mammoth-trunk-clock.md),
  o perfil comum deixa a tromba intacta com alfa 255 e o corpo com
  alfa zero em u445–602. Na física estrita ambos somem em u374.
  Conferir a cor antes desse ponto. Se a tromba já foi cortada,
  verificar o contador lógico e o fim da queda em t519, três
  atualizações antes do controle compilado.
- **B353.** Na [entrada de Velguarder](b353-velguarder-opening.md),
  manter Sigma ($65) no slot e a barra de vida no filho ($26). Com
  a primeira confirmação do texto, o filho em slot posterior recebe
  o primeiro tiro em t362. Inverter os slots ou atrasar a confirmação
  em uma visita desloca a primeira colisão para t364. Os seletores
  00–03, já ativos, causam 1, 2, 3 e 3 pontos de dano.
- **B353.** Na [derrota de Velguarder](b353-velguarder-handoff.md),
  separar a liberação de $1F3F em t849, a troca de barra em t1081 e
  a volta do controle em t1285. No [golpe de Sigma](b353-jedi-slash.md),
  medir o alcance após o movimento. Com X 24 pixels à frente e 29
  abaixo de Sigma, o dash impede o disparo. O código compilado
  inicia o golpe nessa posição. Testar o filho $2C à parte em u35.
- **B353.** Na [defesa e rajada](b353-jedi-volley.md), decidir a
  recuperação em u70 e o ataque em u130. Manter as frações dos slots
  $1428 e $1468 nas cinco emissões. Na implementação testada, o término
  do corte deixa Sigma parado durante as 240 chamadas seguintes.
- **B353.** Na [defesa](b353-jedi-guard.md), testar escudo e corpo
  nessa ordem. A peça $1D do disparo melhorado pode alcançar ambos
  na mesma visita. O Electric Spark carregado pode atingir o corpo
  pelo lado oposto depois de 16 respostas de reflexão.
- **B353.** Na [derrota de Jedi](b353-jedi-conversion.md), o controle
  compilado emite vitória em d603 e altera o gerenciador. No SNES,
  o ensaio com X vivo alcança d61. A solicitação de formação em
  d374 foi medida separadamente, com HP baixo zerado e ocupação
  controlada. Reservar a conclusão da fase para a forma final.
- **B355.** Na [queda do transportador](b355-carrier-debris.md),
  observar 0, 7 e 8 envios de detritos em 2357–2359. O último
  envio ocorre em 2429. Os últimos slots ficam livres em 2435.
- **B353.** A [mão direita de Wolf Sigma](b353-wolf-hand.md)
  avança 23 passos, espera 60 verificações e retorna em 46 passos.
  Testar o transporte do jogador em cima da mão separadamente
  do contato no chão.
- **B353.** No [leque e na varredura](b353-wolf-volleys.md),
  medir a concorrência da mão pelos mesmos oito registros.
  O leque usa até quatro e a varredura até sete. Com seis,
  conferir a disputa por $1528 em u1353 antes do par seguinte.
- **B355.** As [duas capturas](b355-carrier-visibility.md) mostram
  os 15 donos de detritos entre 2359 e 2428. Em 2360 o limite de
  34 colunas torna visíveis sete pixels do slot $1978.
- **B321–323 e B343–350.** Em [Rangda](b343-rangda-orders.md), o nariz
  destruído com um olho vivo mantém as paredes fechadas. Conferir os
  planos de [Mandrill](b321-mandrill-planes.md), a água sobre a
  [explosão de Octopus](b344-sigma3-defeat.md) e a habilitação da
  [mandíbula de D-Rex](b347-drex-planes.md) antes de comparar a imagem.

- **B72, Kuwanger.** Verificar os [14 marcadores](../native-x1-kuwanger-locks/README.md)
  da fase 07 e o [controle de câmera](../native-x1-kuwanger-focus/README.md).
  A [entrada pela esquerda](../native-x1-kuwanger-entry/README.md) usa
  98 e 83 comandos de duas gravações Rev 1 em um ensaio de CPU na
  revisão 1.0. A [convergência em 1.120 visitas](../native-x1-kuwanger-regions/README.md)
  e o [teste do carregador](../native-x1-kuwanger-policy/README.md) separam
  contato e retirada. As duas opções passaram nos 126 contatos. Só
  a opção com índice de região solicitou a retirada ao ultrapassar
  o limite em cada uma das 14 regiões. No [segundo conjunto de testes](../native-field-dec29/README.md),
  medir a posição de X após a câmera antes de estender a comparação
  a todos os atores.
- **Fase 05 e A17.** O [embarque no convés](../native-code/x1/x1-shared-80e115.md)
  separa a solicitação do novo limite da correção do jogador. Na
  aproximação inferior X já está em 6249 quando os dois limites
  solicitados passam a 5984. Na [passarela de vidro](../native-code/x1/x1-shared-87b6f5.md)
  o fim dos dois atores e a última alteração do mapa usam relógios
  distintos. Conferir as duas rotas de aproximação e a retirada
  das extremidades após a derrota do guarda.
- **B99, recuperação comum.** Na [caminhada](../native-x1-pickup-walk/README.md)
  a coleta preserva o quadro de animação e a contagem restante.
  Os [controles de ação](../native-x1-pickup-actions/README.md)
  separam o subestado salvo do novo pedido de movimento. Verificar
  as coletas no ar e sobre plataformas móveis, com as frações antes
  e depois da pausa.
- **Contato e movimento.** No [apoio segmentado](../native-code/x1/x1-shared-82c648.md),
  dois segmentos podem carregar X no mesmo percurso da lista. No ensaio
  horizontal da visita 116, deslocar a entrada em um pixel elimina o
  primeiro contato. No [salto de Chill Penguin](../native-code/x1/x1-shared-81b942.md),
  a CPU aplica a velocidade ao deslocamento antes de limitá-la. No
  controle isolado de gravidade seca com normalização do resto, as
  velocidades voltam a coincidir na visita 94 e a distância acumulada
  ainda difere em 56/256 de pixel. Conferir o chamador da física na
  luta com terreno, inclusive no primeiro contato após o ápice.
- **Entrada na fase e movimento.** Foram traçadas a admissão pela câmera,
  as condições dos checkpoints, a queda, o embarque no veículo na fase 08,
  a passagem de portas e as poses de resgate. Nos [oito checkpoints](../native-spawn-delay/README.md)
  com células vazias representadas, `x1-strict` concorda até a entrada na
  animação de pouso. O perfil comum começa a consultar o terreno uma
  atualização tarde. Conferir primeiro 00/0 e 06/1, onde há um pixel
  adicional de queda. Nos outros seis o início da pose adianta uma visita.
- **Fase 01.** O [inimigo segmentado](../native-code/x1/x1-shared-82c7ce.md)
  distingue a cauda, o último segmento e a cabeça. Na amostra com X=6400,
  os cortes de Y são 746/747 e 751/752. Foram verificados a prioridade,
  o histórico da cauda e a derrota com o grupo de efeitos ocupado.
  Falta conferir a rota específica do evento `14` no carregador local.
- **A04 a A06.** Na [descida até Thunder Slimer](../native-code/x1/x1-shared-81f708.md)
  o scanner instala os limites de câmera antes do marcador 41.
  Os [quatro raios](../native-code/x1/x1-shared-81b500.md) incluem um
  golpe de quatro pontos. Em [Sky Claw](../native-code/x1/x1-shared-87c6d0.md)
  a direção do tiro troca o lado em que X termina a visita de captura.
  Em [Axe Max](../native-code/x1/x1-shared-81d09f.md) as três colunas
  usam o mesmo construtor. Conferir a reserva de três espaços, a
  [liberação da primeira tora](../native-code/x1/x1-shared-81d19c.md)
  e o [retorno à primeira coluna](../native-code/x1/x1-shared-81d2c8.md).
- **A07 e A08, caverna.** Na [aproximação inferior](../native-code/x1/x1-shared-83efd6.md)
  o produtor tenta alocar uma pedra a cada 30 visitas. Na rota superior
  a [sala de RT-55J](../native-code/x1/x1-shared-87fc19.md) ainda espera
  o fim da derrota se X já tiver a armadura. Nos [seis trechos de saída](../native-code/x1/x1-shared-87fcc8.md)
  o comando de primeiro plano precede os efeitos de cada linha. Na
  [morte e nova tentativa](../native-code/x1/x1-shared-80db65.md) o
  sinal sobrevive às 191 visitas de espera. A limpeza preserva a
  armadura e libera as pedras. READY limpa os marcadores depois.
- **A12, Launch Octopus.** Após o [último golpe em Anglerge](../native-code/x1/x1-shared-82b393.md)
  em 791, a visita 792 prepara a saída. As 120 seguintes tratam o mapa.
  Na visita 912 os limites voltam. Compare também o [Sky Claw do navio](../native-code/x1/x1-shared-87c5b0.md),
  que sobe seis vezes com a câmera em movimento, e os [dois disparos
  da bomba](../native-code/x1/x1-shared-87c95c.md). O primeiro contato
  por proximidade não desconta vida.
- **A16 e A17, Storm Eagle.** Na [plataforma](../native-code/x1/x1-shared-84ab9f.md)
  conferir o resto subpixel herdado no primeiro apoio. A
  [aproximação por baixo](../native-code/x1/x1-shared-82d86c.md)
  aceita Y=360 com X=6208 e muda a resolução em Y=361. No
  [reinício](../native-code/x1/x1-shared-87d884.md) a primeira
  chamada do chefe já consome uma unidade do atraso de 60 visitas.
- **Fase 09.** A [cápsula por evento](../native-code/x1/x1-actor-64.md)
  usa os marcadores 49 e 54, altera oito palavras do mapa e pode emitir
  até vinte fragmentos. Em [15 cruzamentos de câmera](../native-capsule-admission/README.md)
  houve seis divergências de admissão e oito de endereço reservado.
  As contagens se sobrepõem. O objeto `PrisionCapsule` pode receber
  uma solicitação sem reservar o espaço regular que o original exige.
  Inverter quatro linhas do carregador também troca o chefe selecionado.
  Falta confirmar o ciclo de vida dos objetos depois da criação em uma
  travessia comum, inclusive quando todas as vagas estiverem ocupadas.
- **Combate e fim de fase.** Os testes de [Flame Mammoth](../native-mammoth-stun/README.md)
  isolam 32 visitas antes do primeiro decréscimo. Os de [Spark Mandrill](../native-mandrill-ice/README.md)
  separam proteção, congelamento e descongelamento. A fila posterior
  inclui o último diálogo e o retorno após Sigma. Conferir o retorno
  completo sem fornecer a próxima modalidade ou a conclusão dos trabalhos.
- **Água e imagem.** Os testes de [superfície e sprites](linux-x1-pools.md)
  separam terreno, objetos e mistura de BG2. Respeitar a [correção de escopo](linux-x1-light.md#scope-correction)
  nas capturas antigas e o [novo ensaio em Snes9x](linux-x1-glow.md).
  As gravações de outra revisão não servem como referência desta ROM.

### Mega Man X2

- **B39, B45 e B51.** Comparar [a garra e os cinco elos](b39-mecha-phase.md)
  antes da passagem dos objetos pequenos. A configuração experimental
  5–9 dos contadores coincide nos 1.890 instantes medidos. A fase
  completa continua em aberto. Na [plataforma da Probe 8201-U](../native-code/x2/x2-shared-07dc95.md)
  verificar os cinco tempos de espera e o percurso horizontal de 96 pixels.
- **B52, B58, B60, B61 e B68.** Distinguir a mudança de paleta no
  [segundo efeito](b52-x2-flashes.md) da prioridade do [piloto do Rabbit](b68-rabbit-cockpit.md).
  Em Flame Stag, conferir a [câmera antes do deslocamento](b58-stag-pillar.md),
  a [admissão dos fragmentos](b60-beetron-pieces.md) e os
  [seis impactos de Morgun](b61-morgun-display.md).
- **B97 e B209–210.** No [Pararoid](b97-pararoid-competition.md), duas
  colunas continuam elegíveis após a defesa. Comparar a primeira
  atualização do Giga Crush no controlador e na fase. No [cabo de
  Wire Sponge](b209-b210-sponge-cable.md), distinguir a volta e a
  extensão antes de ajustar o desenho.

- **B160 e B107, início da partida.** No [primeiro trajeto](b160-x2-intro-first.md)
  comparar a câmera no momento da seleção e no envio. O primeiro
  brilho visível do segundo READY ocorre em 1781. Conferir o pivô
  do piloto e a armadura nos ensaios separados de inventário.
- **B162, B165 e B166, Morph Moth.** Separar a [caixa das peças que voltam](b162-moth-scraps-managed.md)
  dos [disparos próximos à porta](b162-moth-scrap-door.md). No
  [desenho do robô](b165-pararoid-draw.md), o braço 06 cruza o
  centro nas duas orientações. A [exceção de câmera](b166-moth-corridor.md)
  já ocorre em X=4976, antes da troca para o checkpoint 4.
- **B159 e B161.** O [primeiro disparo de Morgun](b159-morgun-precache.md)
  falha na primeira vaga disponível em `ca446c28`. Conferir a declaração
  da chama no carregamento do checkpoint 1. Na [esteira da fábrica](b161-factory-cues.md),
  identificar o comando antes de alterar o ganho. O pedido `$72` pode
  ocorrer a cada oito visitas, com deslocamento horizontal.
- **B167 e B168.** Na [blindagem do segundo Pararoid](b167-spin-assembly.md),
  a mesma roda atinge o centro em 2512 e 2523. Trocar o instante do
  disparo pode selecionar uma proteção que reflete. Em
  [Magna Quartz](b168-quartz-contact.md), testar o contato tangente
  nos quatro lados e o bloqueio do disparo por outro receptor. Os
  [pontos vermelhos](b168-quartz-alignment.md) não explicam sozinhos
  uma falha de contato no centro.
- **B37 e B38, fechamento das paredes.** A [ordem de aplicação dos campos](../native-x2-slidame-order/README.md)
  e a [segunda tentativa de salto](../native-x2-slidame-landing/README.md)
  separam o teto, o piso e o sinal de esmagamento. No [desenho dos cinco poços](../native-x2-slidame-draw/README.md)
  coincidem 3.635 frentes. Verificar o instante das juntas e dos
  acessórios. Nenhuma das 1.040 diferenças na ordem de envio inverte
  componentes sobrepostos no ensaio de geometria. As [duas revisões](../native-field-dec29/README.md)
  ainda precisam de comparação com os pixels finais e com as
  entradas alternativas pela escada.
- **B61 e P04, Flame Stag.** No [último trecho da subida](p04-stag-actors.md)
  as chamadas isoladas explicam os resultados dos espaços ocupados
  nas 3.488 amostras. Em 2055 a passagem da arma troca o descritor
  antes do contato com Morgun. Nos [quatro acendimentos](p04-stag-vents.md)
  o cano ainda mostra gás na passagem do pedido. Em 499 os dois
  canos próximos de X continuam sem fogo. Testar a ordem dos
  contatos simultâneos e o desenho após a revisão da caixa na engine.
- **B64 e B66, Magna Centipede.** Os [blocos móveis](b64-centipede-palettes.md)
  usam a paleta OBJ 5 quando podem ser destruídos. Entre os bancos
  4 e 5 mudam apenas os índices opacos 2 a 5. Já os dois inimigos
  suspensos na passagem usam a mesma paleta. Na [sala das miras](b66-scanner-admission.md)
  o marcador 59 controla os blocos em queda. A [rota pelo primeiro checkpoint](b66-scanner-blocks.md)
  tem 108 ativações. Na captura o controlador deixa de rodar uma
  visita depois dos blocos e volta uma visita depois deles. A
  [revisão de 02/01](prioridades-2027-01-02.md) confere 3.029 visitas
  até Raider Killer, com duas capturas, uma fuga e seis episódios de
  proteção na sala dos monitores. Ainda testar outras sementes e
  conferir a composição da cena na GPU.
- **B85 e B89, Overdrive Ostrich.** A [entrada pela subida e pelo retorno](../native-ostrich-transfer/README.md)
  carrega uma base comum antes do seletor 2. Os oito grupos precedem
  as duas substituições. Comparar o resultado composto da primeira
  entrada com o do reinício e a ativação do checkpoint na morte.
- **B202 e B205.** A [chuva na estufa](b205-storm-cost.md) ainda
  está ativa quando a nova região pede tempo limpo. Comparar as
  visitas 136 e 187 na mesma câmera. Medir no Windows a leitura e o
  envio das superfícies, além da aplicação das cores nas duas camadas.
  O ensaio de CPU com CF-0 também inclui o fundo preto.
- **B90, Wire Sponge.** O [teste de admissão](../native-weather/admission.md)
  em `999a448e` localiza os quatro pedidos do orbe. Conferir primeiro
  a criação e depois os comandos de disparo, o seletor de clima e os
  efeitos nos atores.
- **Introdução.** No [percurso de moto](../native-intro-effects/README.md)
  o inimigo lê zero na passagem 556. A moto publica quatro em `$1F53`
  com X em 4072 e anda mais doze pixels. Cannon Driver lê o sinal na
  passagem 557. Preservar essa ordem ao integrar os dois seguidores.
  A [partida a frio](p04-power-on.md) inclui as 7.601 observações das
  duas execuções nativas. Ainda falta a comparação contínua da engine.
- **P01, Neons.** Na [saída do dash](p01-neons-exit.md), mover
  antes da troca para 56/00 em 525, sem avançar a animação.
  Em 526, entrar em 08/00 sem mover. O suporte reaproveita $1858
  em 529. Em 530 o contato invisível em (934,814) chega à exceção
  de impacto na revisão 78be450ea. A resposta automática segue aberta.
- **P01, Neons.** Preservar o [meio pixel de Y](p01-neons-release.md)
  de $0D58 na criação em 527. Conferir as duas últimas velocidades
  de queda em 556 e 557 e a saída em 573. No [segundo salto do
  Disk Boy](p01-neons-second-hop.md), medir Y antes de mover. Em 605
  a distância inicial é 287. Em 606, corpo e escudo entram em
  retirada. Os dois slots ficam livres em 607.
- **P01, Neons.** Na [troca da vida pelo coração](p01-neons-life.md),
  conferir a coleta em 613 e a liberação em 614. Preservar em
  $1518 os campos de fração, velocidade e chão. Zerar apenas
  +$2B adia o apoio de 627 para 631 e custa 26.288 clocks.
- **P01, Neons.** Na [rampa](p01-neons-climb.md), comparar as
  duas classificações de piso a cada chamada de 617 a 620.
  O material $3B mantém as coordenadas, mas adiciona 260 clocks
  por chamada em relação ao $02. Conferir também o desvio em 686.
- **P01, Speed Burner.** O [bloqueio de câmera](p01-burner-aura.md)
  cobre 610–698. A aura mantém a animação em 611–699 e copia X
  antes do limite de câmera. Conferir a saída em 716 com cinco
  unidades restantes e a liberação durante o salto na parede.
- **P01, Neons.** A [entrada de dash em 509](p01-neons-air-dash.md)
  chega com as três partes do segundo tiro ativas. O planejador de
  `8a7af9301` para antes de ler o terreno. Com `0ce50211d`, a verificação
  chega a 524 e inclui a virada do Reploid, a saída de três partes
  do tiro e o fim do campo magnético. As duas rotas somam 1.840
  horários de chegada. Retomar em 525. A ROM executa 17
  movimentos até 525. Atualizar a câmera depois das armas para
  preservar a saída da primeira parte em 521. O ensaio termina em 529.
- **P01, Neons.** Em `654638a98`, a [aterrissagem de $0D98](p01-neons-reploid.md)
  em 515 custa 3.934 ciclos. O movimento coincide em 197 estados.
  O cálculo do custo parava na transição de 04 para 06. Em
  `78be450ea` a preparação do salto entra na visita seguinte. A
  [peça invisível do segundo tiro](p01-neons-invisible-satellite.md)
  atinge o suporte de $0D58 em 530. O rastro só termina em 562.
  No controle isolado, conferir também o último movimento do dash
  em 525 e a recuperação em 526.
- **P01, Neons.** Nas [três saídas da parede](p01-neons-wall.md),
  conferir o contato lateral da queda em 561. Em 539 e 589, X já
  deslizava. O teste isolado de terreno acertou 74 de 74 chamadas.
  Verificar o estado do segundo disparo antes de ajustar o movimento.
- **P01, Burner.** [Depois da largada](p01-burner-recovery.md),
  conservar a velocidade $0475 em 368. A carga em repouso com os braços
  equipados custa 968 ciclos em vez de 900. Conferir os 19 campos em
  separado. Usar o seletor nas trocas 377, 379 e 395. O primeiro
  disparo comum em 401 ainda esbarra na condição do segundo tiro.
- **P01, Crystal Hunter comum.** No [trecho de Burner](p01-burner-crystal.md),
  distinguir o escudo em 402 do corpo em 419. A chamada de posição
  custa 842 ciclos com índices de 16 bits. Em 506 o slot desativado
  guarda 39 na ROM e 40 na engine, sem efeito visual confirmado.
- **P01, Burner.** Os [disparos em 401 e 419](p01-burner-player.md)
  custam 5.920 ciclos cada. O segundo substitui a expiração do tiro
  e uma transferência de imagem. A diferença no custo total do jogador
  cai de 10.204 para 364. Em 440, manter o piso do inimigo cristalizado.
  Em 445, verificar o novo toque de salto antes do piso.
- **P01, Burner.** O [escudo do Disk Boy](p01-burner-guard.md)
  rejeita o dono em 420 e sai em 421. Cobrar 702 e 414 ciclos
  nessas visitas. O corpo deixa de aparecer em 503 e ainda usa a
  rotina 06 até 505. O cristal libera o corpo antes da varredura em
  506. Conferir o custo dos atores separadamente dos disparos.
- **P01, Burner.** No [Reploid](p01-burner-reploid.md), usar o X
  anterior à oscilação em 01:C2F6. Em 496 a entrada é 928 e o custo
  é 452. Em 497 a entrada é 927 e o custo cai para 286. A gravidade
  fica em 64 nas duas chamadas. A diferença acumulada com a arma
  retirada é de 5.478 ciclos do relógio mestre em 33 chamadas.
- **P01, Moth.** Reproduzir os [23 primeiros pedidos](p01-moth-boot.md),
  o [fim de READY](p01-moth-ready.md) e a [troca de arma em 189](p01-moth-switch.md).
  A [previsão até 495](p01-moth-gameplay.md) encontra as duas atualizações
  perdidas em Neons. A interrupção chega durante a câmera em 484 e na
  suspensão da tarefa em 491. As [duas gravações completas](p01-moth-workers.md)
  distinguem quatro retornos do carregador e a espera do Heart Tank.
  O jogador recebe 89 chamadas sem se mover em cada coleta. Na primeira
  visita livre de Neons, a rotina de piso corrige Y de 593 para 591.
  A [aproximação da rampa](p01-moth-slope.md) serve de controle para B94.
  A [execução até o fim](p01-moth-full.md) tem 727 chamadas em Neons
  e 609 em Burner. Para P04, comparar as [duas execuções do trajeto](p04-moth-replays.md)
  e as [duas da cápsula](p04-moth-capsule-replays.md). Em 637 a
  interrupção na leitura de uma palavra altera o ponto de retorno.
  Na [montagem do primeiro chefe intermediário](b95-moth-parts.md)
  verificar a fila antes de atribuir uma peça ausente à lógica de vida.
  O [fim do encontro](b96-moth-finish.md) separa a liberação dos braços,
  o último dano e as 90 submissões do corpo derrotado.
- **B72, Crystal Snail.** A [aproximação da direita](b72-snail-cliff.md)
  separa os pedidos da porta e das regiões. Em [duas travessias](b72-snail-passage.md)
  a omissão de `--native-camera-bounds` na revisão `999a448e`
  antecipa a subida da câmera. No ponto de maior diferença a ROM
  mostra Y=586 e o controle mostra 513. Com o controlador ativo,
  as 954 posições verticais conferem. A [verificação de 02/01](prioridades-2027-01-02.md)
  compara 980 visitas nos dois eixos, inclusive o [tremor horizontal](b72-snail-impact.md)
  e os limites da [primeira porta](b72-snail-door.md). Conferir o
  movimento livre no Windows e as outras regiões da trilogia.
- **B99, recuperação de vida.** Na [coleta comum](../native-x2-health/README.md)
  de n pontos, o primeiro movimento livre ocorre em 4n+2 após o
  contato. Na engine de referência ocorre em 5n. O caso de dois
  pontos esconde a diferença. Usar um e oito pontos e conferir
  também os comandos aceitos ao sair e a carga visível do canhão.
- **B73 e B74, Crystal Snail.** Na [captura](../native-snail-capture/README.md)
  a visita 36 ainda submete o jogador e o cristal. O pedido de ocultação
  em `999a448e` começa nessa idade. Conferir também a posição anterior
  do projétil e a vibração vertical. No [pouso](../native-snail-shell/README.md)
  a última rotação usa zero nas três partes. A gravação posterior de
  504 prepara a próxima rotação. Comparar o lote exibido antes de
  deslocar o pivô ou o piso. A sobreposição final ainda exige imagem.
- **Fases e cenário.** Foram levantados os despachos de eventos, os
  limites de câmera, o fluxo de portas, a [água de Bubble Crab](engine-replies.md#x2-stage-03-water-in-the-recorded-scene)
  e os [dois percursos de revanche](linux-x2-rematch.md). Na revanche,
  a primeira altura compartilhada é 1263 e a leitura ocorre uma visita
  depois. Conferir separadamente o registro de sala, a escrita do nível
  de água e a primeira imagem que o utiliza.
- **Croaker Hopper.** Há controles sobre clima, admissão, salto, arremesso,
  reutilização das frações dos projéteis, retirada e contato. A comparação
  de [chamadas de colisão](../native-croaker-callbacks/README.md) separa
  a primeira sobreposição da primeira oportunidade de dano. Uma leitura
  de `CanHit` ao final do passo não explica sozinha o resultado. Verificar
  ainda os espaços ocupados, a separação inclusiva de 12 pixels e a ordem
  dos sorteios quando o companheiro é liberado.
- **Sole Solar.** A [máquina de estados](../native-code/x2/x2-actor-sole-solar.md)
  foi testada com [luz anterior](../native-solar-light/README.md), [transporte do jogador](../native-solar-rider/README.md),
  [vagas compartilhadas](../native-solar-slots/README.md), descida e
  [voo dos projéteis](../native-solar-flight/README.md). Com três vagas de
  efeitos, a segunda planta pode esperar 43 visitas. Após atingir X, o
  feixe original continua e o perseguidor entra em retirada. Os dois
  resultados se invertem no controlador medido. Revalidar o encerramento,
  o vínculo com o efeito e a próxima alocação após cada impacto.
- **Strike Chain.** A [comparação entre revisões](../native-contact-revisions/README.md)
  preserva os 14 casos históricos. Depois de `4a500724`, cinco concordam
  nos campos medidos. Aos 24 passos, com dano unitário, perseguidor com
  um ponto e corpo com oito, a CPU ainda aplica dano ao segundo receptor.
  O XSharp deixa o corpo com oito e solicita o item. Verificar a ordem
  dos receptores e o dano inicial de quatro separadamente.
- **Trabalho ainda sem ensaio completo.** O efeito em `03:EB84` foi
  identificado para acompanhamento a partir de `08:AA1E`. A revisão
  seguinte de Beetron não foi iniciada. Examinar primeiro as fichas e
  os testes existentes antes de programar novas medições.

### Mega Man X3

- **B99.** Na [recuperação de vida durante a subida](b99-x3-rising-refill.md),
  manter B restaura a imagem 23 por três visitas. Soltar B na retomada
  grava as ações 6 e 8 na mesma passagem. A imagem final é 25.
  Na [comparação com o executável](b99-x3-rising-comparison.md)
  de ce0f310a6, a velocidade coincide. Com B mantido, a imagem
  24 conserva um ou dois ciclos, dependendo do tamanho do item.
- **B194–195.** Separar a [subida de Doppler](b194-doppler-ascent.md)
  da [página de BG2 do Kaiser](b195-kaiser-layers.md) e da
  [sobreposição das partes](b195-kaiser-occlusion.md). O controle
  em emulador para a primeira passagem não estabelece a segunda forma.
- **B195.** Na [medição em duas execuções](b195-kaiser-display.md),
  o mapa já está na VRAM em 5493. O registrador $2108 muda em 5597,
  os objetos aparecem na OAM em 6028 e as primeiras cores chegam
  em 6035. A contagem de movimento deve partir da nova lista em 6399.
  O controle reduziu a vida de Cap após confirmar o acerto e terminou
  com a derrota de X. A sequência abaixo usa outra entrada de movimento.
- **B52 e B195.** Na [derrota de Kaiser](b195-kaiser-tint.md), o
  casco segue as cores de OBJ 4. A paleta de BG2 diverge em 268
  atualizações com o casco visível, a partir de 248. A ocultação em
  643 coincide. Conferir a restauração de OBJ 2 em 673 e das demais
  cores em 674. A engine conserva a tonalidade anterior até 702 no
  controle compilado. Falta comparar a imagem da engine.
- **B195.** Para medir a [saída de Kaiser](b195-kaiser-exit.md)
  o ensaio reduziu a vida de cada forma de 32 para 1 depois de
  confirmar o primeiro dano. Em 6588 o mesmo tiro deixaria 30 HP.
  A rotina grava $11 em $C1 em 7331. A tela perde BG2 em 7332 e
  os quatro objetos saem da OAM em 7333. O clarão mascara a mudança
  até 7335. As duas esperas de 30 atualizações levam 60 e 78 telas.
  As cores de OBJ 2 voltam em 7439, as demais em 7441.
- **B52.** Nas [duas formas de Sigma](b52-sigma-colors.md), comparar
  os 43 pedidos de explosão por forma com a paleta azul. Separar o
  impacto imediato do projétil e a paleta vermelha comum. Ainda falta
  comparar a composição da engine no Windows.
- **B195.** No [controle de derrota](b195-kaiser-projection.md),
  conferir a prioridade do último elo em (55,96) na tela 6743.
  Em 6873, aplicar a cor do ator aos índices originais altera
  todos os 3.537 pontos visíveis do casco. As diferenças de câmera,
  prioridade e paleta podem coincidir no mesmo ponto.
- **B195.** O [míssil redirecionado](b195-kaiser-redirect.md)
  mira X no contato com o terreno em t134 e mata X em t149. A peça
  2 reflete o tiro do jogador em t137. A última transferência do
  míssil para a OAM ocorre em 6578. Nas [149 chamadas da engine](b195-kaiser-clock.md)
  os offsets locais coincidem. Com essa câmera, comparar H do BG2
  na transferência seguinte. A diferença é de 128 pixels módulo 256.
  A prioridade da peça $44/02 é 2 na ROM e 3 no controlador.
- **B195.** No [tiro após o salto na parede](b195-kaiser-wall.md),
  a soltura em 208 ainda tira dois pontos do corpo. Em 209 a peça
  final reflete o disparo. Conferir o primeiro contato na engine
  antes de investigar a prioridade visual.
- **B361.** Na [troca de fundo de Mac](b361-mac-transfer.md),
  conferir o sinal de uma chamada logo após a concessão final.
  O controle compilado emite o sinal em 4, 5, 9 ou 21 conforme
  a espera. O seletor da cena permanece em zero e o pacote recusa
  o banco 1 nas 56 combinações de objetos e paletas.
- **B362.** No [plano de fundo de Maoh](b362-maoh-plane.md), a
  condição de posição só deve iniciar a transição em t488. Manter o
  acompanhamento de BG2 durante as transferências. Uma interrupção
  do leitor adia a descida de t653 para t654 sem alterar t620.
- **B355–362.** Na [abertura](b355-aircraft.md), distinguir os rastros
  dos impactos dos tiros. Na troca para Zero, exportar o banco 1 com
  os índices da [sala de Mac](b361-mac-room.md). A [entrada de Maoh](b362-maoh-room.md)
  separa a porta, o carregamento do fundo e o primeiro dano.

- **P02, Frost Shield.** Em `12d90e3ea` a equipe já incorporou
  770 dos 8.824 ciclos da visita 733. Os 8.054 restantes se dividem
  entre ação e retorno. A [seleção de arma e as duas chamadas seguintes](p02-frost-shoulders.md)
  somam 770 entre `04:804B` e a entrada em `04:8054`. O contador +$35
  vale 2 e encerra a primeira chamada antes da leitura de L e R.
  Os [cinco intervalos restantes](p02-frost-residual.md) somam
  8.054 ciclos em 732, 733 e 735. Na corrida, somam 7.512 em 789
  e 7.576 em 828. Contabilizar uma só vez a paleta, o movimento,
  a animação, o pedido de pose e a transferência.
- **P02, carga armazenada.** A [troca para Tornado Fang](p02-frost-stock.md)
  em 996 aceita a arma sem energia, mas bloqueia a criação do projétil.
  A volta ao Buster em 997 conserva as duas cargas. Os oito campos
  coincidem no controle compilado dessas duas trocas. Os desvios do
  seletor e do segundo marcador só apareceram nos testes alterados.
- **P02, troca de arma.** Nas [5.482 entradas do jogador](p02-frost-switches.md),
  as três chamadas consomem 4.990.992 ciclos. Seis trocas passam.
  O contador +$35 bloqueia os toques em 1153, 1177 e 1198. Comparar
  os totais das 23 janelas. Em todas as 37 entradas com +$6E ativo
  também há projéteis. A rotina testa +$6E primeiro.
- **P02, Frost Shield.** No [retorno do jogador](p02-frost-tail.md),
  em 733, cobrar 2.074 antes da comparação e 470 após a transferência.
  O seletor e a transferência já contabilizam 230 e 3.126. As duas
  funções compiladas reproduziram 5.482 entradas reais. Em 1.295 delas
  o bit 7 de +$17 estava ativo sem haver pedido de transferência.
- **P02/P04, Frost Shield.** O [terceiro fragmento](p02-frost-piece-host.md)
  de 3166 vem de $1978. A [última escrita em $197F](p02-frost-reuse.md)
  ocorreu em 2985. A faísca de 3034 preserva $20. Na execução
  compilada a poeira deixou $A0. Conferir a explosão que ocupa
  o quinto slot em 2838 e 3019, o primeiro Y inteiro em 3168
  e a faísca de subtipo zero em $18F8 em 3187.
- **P02/P04.** A [faísca do recuo](p02-frost-spark.md) usa
  +$0F do jogador após atualizar a animação e +$0F da faísca
  antes de avançar seu contador. Em 3204 e 3582, copiar os
  inteiros de X pela última vez antes de liberar.
- **P02, relógio do jogador.** Em 733, os [5.510 clocks restantes](p02-frost-actions.md)
  se dividem em 3.242 na preparação, 2.096 na caminhada e 172
  na saída. As cobranças de paleta, movimento e animação já
  ficam fora dessas parcelas. Conferir a ação após ler +$A3.
- **P02/P04.** No [controle compilado](p02-frost-piece-reservations.md),
  medir as 13 reservas após as carapaças e as duas faíscas com
  contador de dano 5. Conferir o nascimento e a retirada de cada
  uma. As idades 4 e 6 também passam na comparação isolada dos
  fragmentos, mas erram o instante da reserva.
- **P02/P04.** Nas [20 explosões](p02-frost-explosions.md) de
  tipo $02/$05, contar 22 avanços após a inicialização. Testar o
  marcador novo no mesmo avanço. O slot $19B8 continua ocupado
  durante as nove passagens restritas de 4035 a 4043.
- **P02, Frost Shield.** Nos controles da versão `999a448e`,
  continuar a [atualização dos fragmentos durante a recuperação](../native-x3-frost-freeze/README.md)
  reduziu as diferenças de ocupação ou posição de 1.252 para 306.
  A primeira restante é em 787. Verificar em conjunto a [faísca,
  a poeira e o gelo](../native-x3-frost-spark/README.md). Medir apenas
  o gelo até 870 aceita duas alterações que ainda deixam diferenças
  nos outros efeitos. No [rotor em 2972](../native-x3-frost-rotor/README.md)
  observar primeiro o dano e depois a resposta da passagem tardia.
  Conferir a revisão usada na implementação antes de alterar essas
  regras.
- **B167, dano após o primeiro contato.** Acompanhar o dono de cada
  débito na [broca](b167-x3-fang-managed.md), na [lâmina](b167-x3-blade-managed.md),
  na [gota de ácido](b167-x3-acid-managed.md) e no [campo elétrico](b167-x3-triad.md).
  Verificar a reutilização antes de inicializar o próximo ocupante.
- **P02 e P04, Catfish.** Na saída do [arco de Earth Commander](../native-x3-catfish-earth/README.md),
  comparar as frações do registro liberado. O [retorno](../native-x3-frost-arc-return/README.md)
  exclui essas frações como causa da interrupção entre 733 e 734 no
  ensaio. Conferir também [a ordem dos quatro atores](b164-b165-x3-earth-draw.md).
- **Patrulha.** No [primeiro passo](../native-x3-crab-walk/README.md),
  X passa de 2128 para 2126 em 1120. Compare o [trecho inicial](../native-x3-frost-earth/README.md),
  as [12 mudanças de pose](../native-x3-frost-turn/README.md) e os
  [disparos comuns até 2759](../native-x3-frost-stride/README.md).
  Na [reutilização do registro](../native-x3-orb-timer/README.md),
  conferir a troca de significado de `+$39` e `+$3A`.
- **Escudo carregado.** Distinguir a [coluna do fragmento](../native-x3-detached-shield/README.md)
  da coluna do pai. No [impacto em 5032](../native-x3-detached-impact/README.md)
  a coluna `$21` retira 9 de 12. Retomar a [sequência até 5515](../native-x3-frost-charged/README.md)
  comparando [recuo](../native-x3-frost-recoil/README.md), [câmera da última peça](../native-x3-frost-fragment-camera/README.md)
  e [temporizador no disparo](../native-x3-frost-firing/README.md). Em
  2760 a divergência aparece na passagem do escudo após a atualização
  do jogador.
- **B52, camadas.** A [comparação de prioridade](../native-x3-defeat-managed/README.md)
  distingue a criação de uma explosão da atualização de uma já pendente.
  Os dados da engine são de `999a448e`. Conferir a transição de Sigma
  em execução normal e separar a fumaça das explosões na composição.
- **P02 e P04, armas e dano.** Na [saída do disparo armazenado](../native-x3-catfish-arm-exit/README.md)
  a última reserva só é liberada após a leitura de L em 1205.
  Um toque injetado já funciona em 1206. Na gravação, L permanece
  pressionado e a próxima troca ocorre em 1219. Em [Tornado Fang](../native-x3-catfish-drill-full/README.md)
  compare o [contador de tiro](../native-x3-catfish-drill-return/README.md)
  em 784 e 1820 antes da posição. O [teste de Crablaster](../native-x3-catfish-crablaster/README.md)
  adia o salto em uma visita e desloca o dano de 1422 para 1423.
  Falta comparar as ordens de todos os atores e o retorno das tarefas
  sem fornecer trabalho medido da cena.
- **Introdução e cenas.** A entrada controlada com Zero atravessa as
  colunas 5856 e 5888. Os dois trabalhos de carregamento antecedem Mac e
  [Hangerter](../native-code/x3/x3-actor-hangerter.md) na visita 327.
  A chamada `08:B9AF` → `04:D130` em 372 precede `$09DA=$0200` em 373.
  O [combate com Mac](../native-code/x3/x3-shared-08bc25.md) tem
  duas durações após o golpe letal. A decisão de ataque pode pular a
  inicialização em 180. O primeiro decréscimo parte de zero e o intervalo
  passa a 256 visitas. O [resgate](../native-code/x3/x3-shared-03ad9c.md)
  controlado chega à troca de coordenadas em 1409, à restauração da vida
  em 1788 e ao consumo do pedido em 1789. Falta encadear esses controles
  desde a entrada natural e verificar o primeiro movimento de X. Há também
  controles do REX-2000, dos efeitos dos transportadores e das poses da
  sequência final. Os [blocos semelhantes a X2](../native-code/x3/x3-shared-01ed81.md)
  foram chamados diretamente. O uso regular desses blocos por X3 segue em aberto.
- **Catfish.** No [início e na subida](p04-catfish-interrupts.md), três
  palavras de retorno já estavam fora da pilha ativa. O [ensaio das seis
  gravações](../native-x3-catfish-complete/README.md) compara a memória
  com interrupções fornecidas. Nos testes da engine, verificar o
  [deslocamento ao sair da parede](../native-x3-catfish-managed-kicks/README.md),
  a [fase do dash aéreo](../native-x3-catfish-managed-air/README.md) e
  o [estado do braço](../native-x3-catfish-managed-arm/README.md).
  A etiqueta de queda sozinha perde ações que o controlador já executa.
- **B72, Catfish.** O [seguimento da câmera](../native-x3-catfish-camera/README.md)
  depende das [regiões já admitidas](../native-x3-catfish-locks/README.md).
  Em Begin o marcador entra em 640 e só atua em 641. Compare
  [os dois arquivos do pacote](../native-x3-catfish-managed-locks/README.md)
  com a execução sem os dados nativos. Em Climb os limites podem
  coincidir apesar de 241 diferenças de endereço. Conservar [as
  lacunas da lista inicial](../native-x3-catfish-lock-residents/README.md)
  e testar a [restauração pelo holograma](../native-x3-catfish-restore/README.md)
  em 1313 antes da liberação em 1314.
- **P04, pouso e tiro.** Nos [onze pousos](../native-x3-catfish-landings/README.md)
  de Frost Shield e Tornado Fang com transição `0208` → `020A`,
  verificar [a seleção da imagem de queda](../native-x3-catfish-fall-row/README.md).
  O controle de referência usa a imagem 36 em dois trechos onde
  a CPU escolhe 27. Conferir também o [início de Catfish](p04-catfish-begin.md).
- **P02, Frost Shield.** O [cálculo contínuo](p02-frost-complete.md)
  prevê os retornos desde o estado salvo até a entrada 5.515.
  Conferir 12 avanços de tarefa sem jogador, 21 interrupções com o
  pedido antigo e 5.482 chamadas do jogador. Em 828 a escrita de zero
  termina antes da interrupção. Nas cinco coletas de vida, os sete
  sinais da amostra anterior identificam as 37 chamadas em ação `$18`.
  Conferir na engine a piscada em 764–768 e a primeira ação livre em 769.
  A [retomada do passo](../native-x3-catfish-managed-health/README.md)
  distingue a identificação da ação do avanço efetivo. Na visita
  2972 o [dano fatal no rotor](../native-x3-catfish-shield-contact/README.md)
  antecede a leitura pelo dono, que ainda lança dois arcos.
  As imagens comparadas pertencem às duas execuções do original.
- **Fases 01 e 04.** Os ensaios cobrem [checkpoint e câmera](linux-x3-checkpoint.md),
  [rolagem da água](linux-x3-water.md), [liberação por linha](linux-x3-drain.md),
  [primeiro plano](linux-x3-foreground.md), correnteza e efeitos secundários.
  Nos [motores de correnteza](../native-x3-current-motors/README.md),
  `02172ea5` passou a publicar `Broken` uma visita após a vida chegar
  a zero. O impacto segue uma ou duas visitas atrasado nos seis casos.
  Comparar as caixas e a elegibilidade antes do movimento, mantendo
  separado o instante do evento de destruição.
- **Seleção de fase.** O [teste das duas filas](../native-select-packets/README.md)
  distingue a fila de um byte em `$0600` da fila de dois bytes em `$7E:F000`.
  Com os mesmos 256 bytes preparados, a primeira publica zero e a segunda
  pede 26 transferências. O planejador de X2 concorda com a segunda.
  A sequência artificial de seis listas não foi observada em uma fase.
  Em X3, as 256 máscaras de armas passaram com uma drenagem fornecida por
  espera. A [medição no emulador](../native-x3-select-tasks/README.md)
  confirmou a drenagem e a restauração da página direta em 20 esperas
  de três configurações. Repetir com tarefas concorrentes ou com
  as transferências inibidas para investigar outros atrasos.
- **Volt Kurageil.** O [ensaio de encerramento](../native-kurageil-cleanup/README.md)
  separa acionamento, golpe e fechamento. Após abrir a porta inferior
  direita, o seletor 6 deixa 30 palavras que o fechamento normal 8
  removeria. O [controle da imagem](../native-kurageil-display/README.md)
  alterou 32 imagens alternadas em 677 posições por imagem. A máscara
  publicada pela interrupção antecede o espelho do fim da atualização.
  Falta comparar a saída renderizada pelo XSharp e determinar a origem
  da espera de 48 visitas observada nessa rota.

## Evidência comum e limites

- **ROM e RAM.** Os [programas de objetos](../native-object-programs/README.md),
  [tabelas de dano](../native-damage-rows/README.md), [mapas](../native-layouts/README.md),
  [portas](../native-door-maps/README.md), [paletas](../native-stage-palettes/README.md),
  [poses](../native-pose-programs/README.md) e [fluxos de recursos](../native-resource-streams/README.md)
  têm relatórios próprios. Bytes opacos permanecem identificados como tais.
  As [análises do CX4](../native-cx4-programs/README.md) distinguem os dados
  lidos dos efeitos confirmados no jogo.
- **BizHawk.** A verificação no Linux usou BizHawk 2.11, Lua, Xvfb,
  áudio mudo, velocidade normal e nenhum salto de quadro. Das 39 gravações
  particulares, as 22 de X1 eram USA Rev 1 e uma de X2 não tinha estado
  inicial. As dez compatíveis de X2 e seis de X3 chegaram ao último comando
  em BSNESv115+ com CX4. A [comparação de memória](linux-wram.json) indica
  quais regiões e campos foram observados. Nos [três ensaios de 60 quadros](linux-movies.json),
  duas execuções individuais e uma contínua por caso concordaram nos
  61 índices, incluindo o estado inicial. Novas medições de X1 usam Snes9x.
  Os avisos Waterbox e X11 constam dos relatórios correspondentes.
- **Ambiente e regressões.** Na verificação de integração, a suíte externa
  `tools/levels` dependia de manifestos musicais ausentes em 39 subcasos.
  Em `tools/tests` a recompressão do PNG de ícones de X1 mudou os bytes
  apesar da igualdade de todos os 3.960 pixels examinados nos três jogos.
  [Detalhes do ambiente](engine-replies.md#december-27--windows-history-and-the-two-research-branches).
  As duas pendências externas continuam separadas dos testes de paridade.
- **Histórico.** As medições guardam a revisão do código avaliado. As
  mudanças da tarefa local foram preservadas nas integrações de XSharp
  (`d3ea953b`) e HunterBaseStudio (`8492e8e`). Os números antigos na
  documentação descrevem seus próprios momentos. Para a revisão atual
  use as tabelas acima e verifique as identificações de cada ensaio.
  A pesquisa não requer alterações na engine, nas ROMs ou nas gravações.
"""


REPRODUCE = """## Como retomar e conferir

1. Atualize a branch de pesquisa e leia `engine-feedback.md`. A instância
   local escreve nesse arquivo. Registre as confirmações e medições da
   pesquisa em `engine-replies.md`. Em caso de divergência, preserve os
   dois históricos. Confira a revisão da engine em cada comparação.
2. No XSharp, consulte `AGENTS.md`. Comece pela ficha, pelos campos de
   entrada e pelas ressalvas. A busca `python -B tools/parity/native_lookup.py X1 --file 0B0018 --evidence`
   mostra as faixas registradas para um deslocamento. Os nomes dos testes
   por endereço estão em `status.json` e `frontier.json`.
3. Para a auditoria integral, forneça os três arquivos privados pelas
   variáveis `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` e `XSHARP_TEST_ROM_X3`.
   A configuração desta verificação usou Python 3.14 e .NET 9. Os ensaios
   opcionais em emulador indicam em seus próprios relatórios quais
   diretórios privados e versões de núcleo são necessários.
4. Execute na raiz do XSharp. A opção `--check-base` precisa do histórico
   da revisão `62966228`. Para regenerar índices, use `--write` nos quatro
   primeiros comandos, em ordem, e repita sem essa opção. Conclua a geração
   antes de verificar os documentos. Os testes da fila executam novamente
   as rotinas e podem demorar.

```sh
python -B tools/parity/annotated_routines.py
python -B tools/parity/native_dispatch.py
python -B tools/parity/native_review_queue.py --check-base
python -B tools/parity/native_research_handoff.py
python -B tools/parity/native_events.py
python -B tools/parity/native_placements.py
python -B tools/parity/native_camera_locks.py
python -B tools/parity/native_checkpoints.py
python -B tools/parity/native_managed_profiles.py
python -B tools/parity/native_contact_revisions.py
python -B tools/parity/native_select_packets.py
python -B tools/parity/linux_x3_select_tasks.py
python -B -m unittest discover -s tools/parity
```

5. Para a cópia do Studio, confira os arquivos de pesquisa rastreados
   pelo Git. Depois de preparar as alterações no XSharp, execute os
   comandos abaixo, ajustando o caminho do Studio se necessário.

```sh
python -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio --apply
python -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio
```

O índice usa somente os relatórios verificados e as fichas locais. Pode
ser conferido sem as ROMs com `python -B tools/parity/native_research_handoff.py`.
Para revalidar os bytes e executar os testes de CPU são necessárias as
imagens privadas corretas. ROMs, firmware, gravações, estados salvos,
imagens capturadas, músicas e recursos gráficos ficam fora dos commits.
"""


def documents():
    ledger, frontier, execution = ledgers()
    summary = verify(ledger, frontier, execution)
    assigned = Counter(r["review"] for r in ledger["assignments"]+frontier["followUps"])
    rows = {g: entries(g, asm.SOURCE, execution["games"][g], assigned) for g in GAMES}
    for g, group in rows.items():
        require(len(group) == summary[g]["documents"], "Regenerate the coverage ledger before this index")
    pages = {f"routine-index-{g.lower()}.md": routine_page(g, rows[g]) for g in GAMES}
    pages["studies.md"] = studies()
    pages["engine-checks.md"] = engine_checklist()
    pages["research-handoff.md"] = overview(ledger, frontier, execution, rows)+"\n"+PROGRESS+"\n"+REPRODUCE
    return pages


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    asm.verify(documents(), DEST, args.write)
    print("Verified the three routine indexes, study catalog and research handoff.")


if __name__ == "__main__":
    main()
