# Coleta de evidências no Windows

## B397 · Comando de batalha de X3

Faça a coleta **antes de atualizar a instalação afetada**. O comando
`$22` foi confirmado no [estudo de Godkarmachine](../x3-godkarmachine-introduction.md).
O objetivo é identificar o conteúdo que o executável encontra, incluindo
o banco `$51` que a extração anterior podia omitir.

Abra o PowerShell 7.2 ou mais recente na raiz do repositório atualizado.
Aponte `$instalacao` para a pasta que contém o executável com o problema.
O exemplo gera um arquivo novo na pasta temporária.

```powershell
$instalacao = 'C:\Jogos\XSharp'
$relatorio = Join-Path $env:TEMP ("XSharp-B397-" + [guid]::NewGuid().ToString('N') + ".json")
./tools/Get-X3BattleEvidence.ps1 -Installation $instalacao -OutputFile $relatorio
$relatorio
```

O [coletor](../../../tools/Get-X3BattleEvidence.ps1) lê apenas os recursos
necessários. Para um host padrão, `Sounds/Native/X3/Music` dentro de
`XSharp.Assets.X3.dll` tem precedência sobre os arquivos em
`Assets\Sounds\Native\X3\Music`. A seleção ocorre separadamente para o
manifesto e para a faixa. Se houver uma cópia externa ignorada, o relatório
indica `manifestShadowsFile` ou `trackShadowsFile`.

Envie o JSON junto com a identificação da versão do jogo. O relatório
omite o caminho de instalação e os dados sonoros. A entrada esperada é
34 em decimal. A sequência de bancos é `[81, 78, 79, 80, 82]`. A ausência
de `captureBanks` significa que o banco não pôde ser confirmado pelo
manifesto. Um `track-hash-mismatch` indica que o SHA-256 da faixa não bate
com o valor declarado. Guarde o diretório original enquanto o caso estiver
aberto. Uma lista vazia em `issues` indica consistência local. Para concluir
a análise ainda é necessário comparar a origem da extração e o conteúdo
instalado com a distribuição corrigida.

## B227 e B379 · Direct3D 9

Use a máquina, o monitor e a GPU em que a queda de desempenho ocorre.
Feche a cópia em execução e aponte `$pasta` para uma distribuição completa
do LevelSandbox com `Assets\Levels`, `Assets\Sounds\Native` e as DLLs de recursos de X1, X2 e X3.
O teste usa as regras de renderização **da revisão do repositório** com
os recursos do diretório indicado. Salve primeiro a evidência de B397.

Na raiz do repositório, em uma janela nova do PowerShell 7, com o SDK
.NET 9 instalado, execute o bloco. O comando prepara a saída em um
diretório exclusivo e executa apenas os seis casos gráficos.

```powershell
$pasta = 'C:\Jogos\XSharp'
$destino = Join-Path $env:TEMP ("XSharp-DX9-" + [guid]::NewGuid().ToString('N'))
$env:XSHARP_TEST_GRAPHICS_HOST = (Resolve-Path -LiteralPath $pasta).Path
$env:XSHARP_TEST_CENTIPEDE_TRACE = $destino
$env:XSHARP_TEST_CRAWFISH_TRACE = $destino
try {
    ./tools/Test-Regressions.ps1 -TestProject XSharp.Render.Tests -TestFilter 'FullyQualifiedName~Dx9CentipedeTraceTests|FullyQualifiedName~Dx9CrawfishTraceTests'
    $arquivos = @(Get-ChildItem -LiteralPath $destino -Filter '*.csv')
    if ($arquivos.Count -ne 6) { throw 'A coleta deveria gerar seis arquivos CSV.' }
    foreach ($arquivo in $arquivos) {
        $quadros = @(Import-Csv -LiteralPath $arquivo.FullName).Count
        $esperado = if ($arquivo.Name -like 'crawfish-*') { 470 } else { 96 }
        if ($quadros -ne $esperado) { throw "Contagem inesperada em $($arquivo.Name)" }
    }
    $destino
}
finally {
    Remove-Item Env:XSHARP_TEST_GRAPHICS_HOST, Env:XSHARP_TEST_CENTIPEDE_TRACE, Env:XSHARP_TEST_CRAWFISH_TRACE -ErrorAction SilentlyContinue
}
```

Espere o término das seis execuções. A janela usa 1024 × 896, som mudo
e sincronização vertical desligada. O modo `shader` mede o caminho
acelerado e `readback` força a leitura de volta no mesmo dispositivo.

| Caso | Nomes dos pares de arquivos | Quadros em cada CSV, sem o cabeçalho |
|---|---|---:|
| B227 | `centipede-shader`, `centipede-readback` | 96 |
| B227 | `final-shader`, `final-readback` | 96 |
| B379 | `crawfish-shader`, `crawfish-readback` | 470 |

Os seis nomes terminam com um identificador único. Envie a pasta indicada
pelo comando com os seis CSVs, o modelo da GPU, a versão do driver e a
revisão do código usada no teste. Se ocorrer falha, guarde os CSVs
parciais e a mensagem exibida. Uma execução omitida por falta de recursos
não mede desempenho.

Em B227, cada percurso inclui 60 quadros de referência, dois de varredura,
dois de contato, 31 níveis positivos e a volta a zero. Há 93 desenhos da
passagem acelerada ou 93 leituras no caminho de controle. Em B379, os
60 quadros de referência vêm antes de 410 da sequência do submarino.
Os CSVs permitem confrontar o tempo integral do quadro (`frame_ms`) com
o tempo gasto na apresentação (`present_ms`). A referência de 60 FPS
corresponde a 16,67 ms. Uma medição no Cloud não substitui a do PC afetado.
